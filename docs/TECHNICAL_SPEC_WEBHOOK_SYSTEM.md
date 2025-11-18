# Technical Specification: Webhook System

**Document Information**
- **Title**: Webhook System Technical Specification
- **Version**: 1.0
- **Date**: 2025-11-18
- **Author**: System Architect
- **Status**: Final

---

## 1. Overview

### Purpose
The Webhook System delivers real-time approval status updates to external applications when approval requests change state (approved, rejected, cancelled).

### Scope
- Send HTTP POST webhooks to registered applications
- Retry failed webhook deliveries
- Log all webhook attempts for audit
- Verify webhook signatures for security
- Handle webhook timeouts and errors

---

## 2. Architecture

```
┌─────────────────────────────────────────┐
│  Approval Status Changed                │
│  (Step completed, All steps done)       │
└──────────────────┬──────────────────────┘
                   │
                   ▼
┌─────────────────────────────────────────┐
│  BPM Service                            │
│  - Detect status change                 │
│  - Trigger webhook                      │
└──────────────────┬──────────────────────┘
                   │
                   ▼
┌─────────────────────────────────────────┐
│  Webhook Service                        │
│  ┌───────────────────────────────────┐  │
│  │ 1. Build webhook payload          │  │
│  └────────────┬──────────────────────┘  │
│               ▼                          │
│  ┌───────────────────────────────────┐  │
│  │ 2. Sign payload (HMAC-SHA256)     │  │
│  └────────────┬──────────────────────┘  │
│               ▼                          │
│  ┌───────────────────────────────────┐  │
│  │ 3. Send HTTP POST                 │  │
│  └────────────┬──────────────────────┘  │
│               ▼                          │
│  ┌───────────────────────────────────┐  │
│  │ 4. Handle response/retry          │  │
│  └────────────┬──────────────────────┘  │
│               ▼                          │
│  ┌───────────────────────────────────┐  │
│  │ 5. Log webhook attempt            │  │
│  └───────────────────────────────────┘  │
└─────────────────────────────────────────┘
                   │
                   ▼
┌─────────────────────────────────────────┐
│  External Application                   │
│  - Receive webhook                      │
│  - Verify signature                     │
│  - Process status update                │
│  - Return 200 OK                        │
└─────────────────────────────────────────┘
```

---

## 3. Data Model

### WebhookLogs Table

```sql
CREATE TABLE WebhookLogs (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    RequestId INT NULL,
    ApplicationId INT NULL,
    EndpointUrl VARCHAR(255) NULL,
    HttpMethod VARCHAR(10) DEFAULT 'POST',
    RequestHeaders TEXT NULL,
    RequestBody TEXT NULL,
    ResponseStatus INT NULL,
    ResponseBody TEXT NULL,
    ResponseTime INT NULL, -- milliseconds
    AttemptNumber INT DEFAULT 1,
    IsSuccess BOOLEAN DEFAULT FALSE,
    ErrorMessage TEXT NULL,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (RequestId) REFERENCES ApprovalRequests(Id),
    FOREIGN KEY (ApplicationId) REFERENCES Applications(Id),
    INDEX idx_webhook_logs_request (RequestId),
    INDEX idx_webhook_logs_app (ApplicationId),
    INDEX idx_webhook_logs_created (CreatedAt)
);
```

### Applications Table (Enhanced)

```sql
ALTER TABLE Applications
ADD COLUMN WebhookSecret VARCHAR(255) NULL COMMENT 'Secret for HMAC signature',
ADD COLUMN WebhookTimeout INT DEFAULT 30 COMMENT 'Timeout in seconds',
ADD COLUMN MaxRetries INT DEFAULT 3 COMMENT 'Max retry attempts',
ADD COLUMN RetryDelay INT DEFAULT 60 COMMENT 'Delay between retries in seconds';
```

---

## 4. Webhook Payload Format

### Standard Payload Structure

```json
{
  "event": "approval.status_changed",
  "timestamp": "2025-12-20T10:30:00Z",
  "requestId": "123",
  "applicationId": 1,
  "data": {
    "requestId": "PR-2025-001",
    "matrixRequestId": 123,
    "status": "approved",
    "title": "Purchase Request - Office Supplies",
    "requester": {
      "id": 5,
      "name": "John Doe",
      "email": "john@iotech.my.id"
    },
    "approvalSteps": [
      {
        "stepNumber": 1,
        "approver": {
          "id": 10,
          "name": "Manager A",
          "email": "manager@iotech.my.id"
        },
        "status": "approved",
        "comment": "Approved",
        "approvedAt": "2025-12-20T09:00:00Z"
      },
      {
        "stepNumber": 2,
        "approver": {
          "id": 11,
          "name": "Director B",
          "email": "director@iotech.my.id"
        },
        "status": "approved",
        "comment": "Looks good",
        "approvedAt": "2025-12-20T10:30:00Z"
      }
    ],
    "metadata": {
      "pr_number": "PR-2025-001",
      "department": "IT",
      "amount": 5000000,
      "items": [...]
    },
    "completedAt": "2025-12-20T10:30:00Z"
  }
}
```

### Payload for Different Events

**Approved**:
```json
{
  "event": "approval.approved",
  "data": {
    "status": "approved",
    "completedAt": "2025-12-20T10:30:00Z",
    "approvalSteps": [...]
  }
}
```

**Rejected**:
```json
{
  "event": "approval.rejected",
  "data": {
    "status": "rejected",
    "rejectedBy": {
      "id": 10,
      "name": "Manager A",
      "email": "manager@iotech.my.id"
    },
    "rejectionReason": "Budget not approved for this quarter",
    "rejectedAt": "2025-12-20T10:30:00Z"
  }
}
```

**Cancelled**:
```json
{
  "event": "approval.cancelled",
  "data": {
    "status": "cancelled",
    "cancelledBy": {
      "id": 5,
      "name": "John Doe"
    },
    "cancelledAt": "2025-12-20T10:30:00Z"
  }
}
```

---

## 5. Signature Verification

### HMAC-SHA256 Signature

**Generating Signature (Server Side)**:

```csharp
// File: backend/MatrixAuthority.API/Services/WebhookService.cs

private string GenerateSignature(string payload, string secret)
{
    using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret)))
    {
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
        return Convert.ToBase64String(hash);
    }
}

// Usage
var payload = JsonSerializer.Serialize(webhookData);
var signature = GenerateSignature(payload, application.WebhookSecret);

// Add to request headers
request.Headers.Add("X-Matrix-Signature", signature);
request.Headers.Add("X-Matrix-Timestamp", DateTime.UtcNow.ToString("o"));
```

**Verifying Signature (Client Side)**:

```javascript
// File: client-app/services/webhookHandler.js

const crypto = require('crypto');

function verifyWebhookSignature(payload, signature, secret) {
  const expectedSignature = crypto
    .createHmac('sha256', secret)
    .update(JSON.stringify(payload))
    .digest('base64');

  return signature === expectedSignature;
}

// Usage
app.post('/api/webhook/approval-callback', (req, res) => {
  const signature = req.headers['x-matrix-signature'];
  const timestamp = req.headers['x-matrix-timestamp'];

  // Verify signature
  if (!verifyWebhookSignature(req.body, signature, process.env.WEBHOOK_SECRET)) {
    return res.status(401).json({ error: 'Invalid signature' });
  }

  // Verify timestamp (prevent replay attacks)
  const webhookTime = new Date(timestamp);
  const now = new Date();
  const diff = (now - webhookTime) / 1000; // seconds

  if (diff > 300) { // 5 minutes
    return res.status(401).json({ error: 'Webhook too old' });
  }

  // Process webhook
  processWebhook(req.body);

  res.status(200).json({ success: true });
});
```

---

## 6. Implementation

### WebhookService.cs

```csharp
// File: backend/MatrixAuthority.API/Services/WebhookService.cs

using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace MatrixAuthority.API.Services
{
    public interface IWebhookService
    {
        Task SendApprovalStatusWebhookAsync(ApprovalRequest request);
        Task<bool> SendWebhookAsync(string url, object payload, string secret, int maxRetries = 3);
    }

    public class WebhookService : IWebhookService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<WebhookService> _logger;

        public WebhookService(
            ApplicationDbContext context,
            IHttpClientFactory httpClientFactory,
            ILogger<WebhookService> logger)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task SendApprovalStatusWebhookAsync(ApprovalRequest request)
        {
            try
            {
                // Load related data
                await _context.Entry(request)
                    .Reference(r => r.Application)
                    .LoadAsync();

                await _context.Entry(request)
                    .Reference(r => r.RequesterUser)
                    .LoadAsync();

                await _context.Entry(request)
                    .Collection(r => r.ApprovalSteps)
                    .LoadAsync();

                // Check if application has webhook URL
                if (string.IsNullOrEmpty(request.Application?.WebhookUrl))
                {
                    _logger.LogWarning($"Application {request.ApplicationId} has no webhook URL configured");
                    return;
                }

                // Build webhook payload
                var payload = new
                {
                    @event = $"approval.{request.Status}",
                    timestamp = DateTime.UtcNow.ToString("o"),
                    requestId = request.Id.ToString(),
                    applicationId = request.ApplicationId,
                    data = new
                    {
                        requestId = request.RequestId,
                        matrixRequestId = request.Id,
                        status = request.Status,
                        title = request.Title,
                        description = request.Description,
                        requester = request.RequesterUser != null ? new
                        {
                            id = request.RequesterUser.Id,
                            name = request.RequesterUser.FullName,
                            email = request.RequesterUser.Email
                        } : null,
                        approvalSteps = request.ApprovalSteps?.Select(step => new
                        {
                            stepNumber = step.StepNumber,
                            approver = step.ApprovedById.HasValue ? new
                            {
                                id = step.ApprovedById.Value,
                                // Load approver details
                            } : null,
                            status = step.Status,
                            comment = step.Comment,
                            approvedAt = step.ApprovedAt?.ToString("o")
                        }).ToList(),
                        metadata = !string.IsNullOrEmpty(request.Data)
                            ? JsonSerializer.Deserialize<Dictionary<string, object>>(request.Data)
                            : null,
                        completedAt = request.Status == "approved" || request.Status == "rejected"
                            ? DateTime.UtcNow.ToString("o")
                            : null
                    }
                };

                // Send webhook
                var success = await SendWebhookAsync(
                    request.Application.WebhookUrl,
                    payload,
                    request.Application.WebhookSecret ?? "",
                    request.Application.MaxRetries ?? 3
                );

                if (success)
                {
                    _logger.LogInformation($"Webhook sent successfully for request {request.Id}");
                }
                else
                {
                    _logger.LogError($"Failed to send webhook for request {request.Id} after all retries");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error sending webhook for request {request.Id}");
            }
        }

        public async Task<bool> SendWebhookAsync(
            string url,
            object payload,
            string secret,
            int maxRetries = 3)
        {
            var httpClient = _httpClientFactory.CreateClient();
            var payloadJson = JsonSerializer.Serialize(payload);

            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                var webhookLog = new WebhookLog
                {
                    EndpointUrl = url,
                    HttpMethod = "POST",
                    RequestBody = payloadJson,
                    AttemptNumber = attempt,
                    CreatedAt = DateTime.UtcNow
                };

                try
                {
                    // Create request
                    var request = new HttpRequestMessage(HttpMethod.Post, url);
                    request.Content = new StringContent(
                        payloadJson,
                        Encoding.UTF8,
                        "application/json"
                    );

                    // Add signature
                    var signature = GenerateSignature(payloadJson, secret);
                    request.Headers.Add("X-Matrix-Signature", signature);
                    request.Headers.Add("X-Matrix-Timestamp", DateTime.UtcNow.ToString("o"));
                    request.Headers.Add("User-Agent", "MatrixAuthority-Webhook/1.0");

                    // Store headers
                    webhookLog.RequestHeaders = JsonSerializer.Serialize(
                        request.Headers.ToDictionary(h => h.Key, h => string.Join(",", h.Value))
                    );

                    // Send request
                    var startTime = DateTime.UtcNow;
                    var response = await httpClient.SendAsync(request);
                    var responseTime = (int)(DateTime.UtcNow - startTime).TotalMilliseconds;

                    // Store response
                    webhookLog.ResponseStatus = (int)response.StatusCode;
                    webhookLog.ResponseBody = await response.Content.ReadAsStringAsync();
                    webhookLog.ResponseTime = responseTime;
                    webhookLog.IsSuccess = response.IsSuccessStatusCode;

                    // Log
                    _context.WebhookLogs.Add(webhookLog);
                    await _context.SaveChangesAsync();

                    // Return if successful
                    if (response.IsSuccessStatusCode)
                    {
                        _logger.LogInformation(
                            $"Webhook sent successfully to {url} in {responseTime}ms (Attempt {attempt}/{maxRetries})"
                        );
                        return true;
                    }

                    // Log non-success
                    _logger.LogWarning(
                        $"Webhook failed with status {response.StatusCode} (Attempt {attempt}/{maxRetries})"
                    );

                    // Retry delay (exponential backoff)
                    if (attempt < maxRetries)
                    {
                        var delay = (int)Math.Pow(2, attempt) * 1000; // 2s, 4s, 8s...
                        _logger.LogInformation($"Retrying in {delay}ms...");
                        await Task.Delay(delay);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Webhook exception (Attempt {attempt}/{maxRetries})");

                    webhookLog.IsSuccess = false;
                    webhookLog.ErrorMessage = ex.Message;

                    _context.WebhookLogs.Add(webhookLog);
                    await _context.SaveChangesAsync();

                    // Retry delay
                    if (attempt < maxRetries)
                    {
                        var delay = (int)Math.Pow(2, attempt) * 1000;
                        await Task.Delay(delay);
                    }
                }
            }

            // All retries failed
            return false;
        }

        private string GenerateSignature(string payload, string secret)
        {
            if (string.IsNullOrEmpty(secret))
            {
                return "";
            }

            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret)))
            {
                var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
                return Convert.ToBase64String(hash);
            }
        }
    }
}
```

---

## 7. Retry Strategy

### Exponential Backoff

```
Attempt 1: Immediate
Attempt 2: Wait 2 seconds
Attempt 3: Wait 4 seconds
Attempt 4: Wait 8 seconds (if maxRetries = 4)
```

### Dead Letter Queue (Future Enhancement)

For failed webhooks after all retries, store in a dead letter queue for manual review:

```sql
CREATE TABLE WebhookDeadLetterQueue (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    WebhookLogId INT NOT NULL,
    FailureReason TEXT,
    RetryCount INT DEFAULT 0,
    LastRetryAt DATETIME NULL,
    Status ENUM('pending', 'resolved', 'abandoned') DEFAULT 'pending',
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (WebhookLogId) REFERENCES WebhookLogs(Id)
);
```

---

## 8. Monitoring & Alerts

### Key Metrics to Monitor

1. **Webhook Success Rate**
   - Target: > 99%
   - Alert if < 95% in last hour

2. **Webhook Response Time**
   - Target: < 1 second (P95)
   - Alert if > 5 seconds

3. **Retry Rate**
   - Target: < 5%
   - Alert if > 10%

4. **Dead Letter Queue Size**
   - Target: 0
   - Alert if > 10

### Grafana Dashboard Query

```sql
-- Webhook success rate (last 24 hours)
SELECT
    DATE_FORMAT(CreatedAt, '%Y-%m-%d %H:00:00') AS Hour,
    COUNT(*) AS Total,
    SUM(CASE WHEN IsSuccess = 1 THEN 1 ELSE 0 END) AS Success,
    ROUND(SUM(CASE WHEN IsSuccess = 1 THEN 1 ELSE 0 END) * 100.0 / COUNT(*), 2) AS SuccessRate
FROM WebhookLogs
WHERE CreatedAt >= DATE_SUB(NOW(), INTERVAL 24 HOUR)
GROUP BY Hour
ORDER BY Hour DESC;

-- Average response time by application
SELECT
    a.Name AS Application,
    COUNT(wl.Id) AS TotalWebhooks,
    AVG(wl.ResponseTime) AS AvgResponseTime,
    MAX(wl.ResponseTime) AS MaxResponseTime
FROM WebhookLogs wl
INNER JOIN Applications a ON wl.ApplicationId = a.Id
WHERE wl.CreatedAt >= DATE_SUB(NOW(), INTERVAL 7 DAY)
GROUP BY a.Id, a.Name
ORDER BY AvgResponseTime DESC;
```

---

## 9. Security Best Practices

### 1. Use HTTPS Only
```csharp
// Validate webhook URL uses HTTPS
if (!url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
{
    throw new SecurityException("Webhook URL must use HTTPS");
}
```

### 2. Rotate Webhook Secrets
```csharp
// API endpoint to rotate webhook secret
[HttpPost("applications/{id}/rotate-webhook-secret")]
public async Task<IActionResult> RotateWebhookSecret(int id)
{
    var app = await _context.Applications.FindAsync(id);

    // Generate new secret
    app.WebhookSecret = GenerateSecureSecret();
    await _context.SaveChangesAsync();

    // Notify application owner
    await _emailService.SendAsync(
        app.OwnerEmail,
        "Webhook Secret Rotated",
        $"New secret: {app.WebhookSecret}"
    );

    return Ok(new { secret = app.WebhookSecret });
}

private string GenerateSecureSecret()
{
    var bytes = new byte[32];
    using (var rng = RandomNumberGenerator.Create())
    {
        rng.GetBytes(bytes);
    }
    return Convert.ToBase64String(bytes);
}
```

### 3. Rate Limiting
```csharp
// Limit webhook delivery rate per application
private SemaphoreSlim _webhookSemaphore = new SemaphoreSlim(10); // Max 10 concurrent

public async Task SendWebhookAsync(...)
{
    await _webhookSemaphore.WaitAsync();
    try
    {
        // Send webhook
    }
    finally
    {
        _webhookSemaphore.Release();
    }
}
```

---

## 10. Testing

### Unit Tests

```csharp
[Fact]
public void GenerateSignature_ValidPayload_ReturnsCorrectHash()
{
    // Arrange
    var service = new WebhookService(...);
    var payload = "{\"test\":\"data\"}";
    var secret = "my-secret-key";

    // Act
    var signature = service.GenerateSignature(payload, secret);

    // Assert
    Assert.NotEmpty(signature);
    Assert.Equal(44, signature.Length); // Base64 of 256-bit hash
}

[Fact]
public async Task SendWebhook_ValidUrl_ReturnsTrue()
{
    // Arrange
    var mockHttp = new MockHttpMessageHandler();
    mockHttp
        .When("https://example.com/webhook")
        .Respond(HttpStatusCode.OK);

    var factory = mockHttp.ToHttpClientFactory();
    var service = new WebhookService(..., factory, ...);

    // Act
    var result = await service.SendWebhookAsync(
        "https://example.com/webhook",
        new { test = "data" },
        "secret",
        1
    );

    // Assert
    Assert.True(result);
}

[Fact]
public async Task SendWebhook_FailsFirstTry_RetriesAndSucceeds()
{
    // Arrange
    var mockHttp = new MockHttpMessageHandler();
    mockHttp
        .When("https://example.com/webhook")
        .Respond(req =>
        {
            // Fail first, succeed second
            return req.RequestUri.ToString().Contains("attempt=2")
                ? new HttpResponseMessage(HttpStatusCode.OK)
                : new HttpResponseMessage(HttpStatusCode.InternalServerError);
        });

    // Act & Assert
    var result = await service.SendWebhookAsync(..., maxRetries: 3);
    Assert.True(result);
}
```

### Integration Tests

```csharp
[Fact]
public async Task EndToEnd_ApprovalCompleted_WebhookSent()
{
    // Arrange: Create approval request
    // Act: Complete all approval steps
    // Assert: Verify webhook logged in database
    // Assert: Verify external app received webhook
}
```

---

## 11. Error Codes

| Code | Description | Action |
|------|-------------|--------|
| 2xx | Success | No action needed |
| 4xx | Client error (bad URL, auth) | Alert admin, fix configuration |
| 5xx | Server error (app down) | Retry, then alert if persistent |
| Timeout | No response | Retry with longer timeout |
| Network | Connection failed | Retry, check network |

---

## 12. Webhook Endpoints Reference

### Recommended Client Implementation

```javascript
// Express.js example
const express = require('express');
const crypto = require('crypto');

const app = express();
app.use(express.json());

// Webhook endpoint
app.post('/api/webhook/matrix-approval', async (req, res) => {
  try {
    // 1. Verify signature
    const signature = req.headers['x-matrix-signature'];
    const timestamp = req.headers['x-matrix-timestamp'];

    if (!verifySignature(req.body, signature)) {
      return res.status(401).json({ error: 'Invalid signature' });
    }

    // 2. Check timestamp (prevent replay)
    if (!isTimestampValid(timestamp, 300)) { // 5 min tolerance
      return res.status(401).json({ error: 'Request too old' });
    }

    // 3. Process webhook
    const { event, data } = req.body;

    switch (event) {
      case 'approval.approved':
        await handleApproved(data);
        break;
      case 'approval.rejected':
        await handleRejected(data);
        break;
      case 'approval.cancelled':
        await handleCancelled(data);
        break;
      default:
        console.warn(`Unknown event: ${event}`);
    }

    // 4. Return success quickly
    res.status(200).json({
      success: true,
      message: 'Webhook processed'
    });

    // Process async tasks after response
    setImmediate(() => {
      sendNotifications(data);
      updateDashboard(data);
    });

  } catch (error) {
    console.error('Webhook processing error:', error);
    res.status(500).json({
      error: 'Internal server error',
      message: error.message
    });
  }
});

function verifySignature(payload, signature) {
  const secret = process.env.MATRIX_WEBHOOK_SECRET;
  const expectedSignature = crypto
    .createHmac('sha256', secret)
    .update(JSON.stringify(payload))
    .digest('base64');
  return signature === expectedSignature;
}

function isTimestampValid(timestamp, toleranceSeconds) {
  const webhookTime = new Date(timestamp);
  const now = new Date();
  const diff = Math.abs((now - webhookTime) / 1000);
  return diff <= toleranceSeconds;
}

async function handleApproved(data) {
  // Update record in database
  await db.query(
    'UPDATE requests SET status = ?, approved_at = NOW() WHERE id = ?',
    ['approved', data.requestId]
  );

  // Continue business process
  await processApprovedRequest(data.requestId);

  // Notify requester
  await notifyUser(data.requester.email, 'Your request was approved!');
}

async function handleRejected(data) {
  await db.query(
    'UPDATE requests SET status = ?, rejection_reason = ? WHERE id = ?',
    ['rejected', data.rejectionReason, data.requestId]
  );

  await notifyUser(
    data.requester.email,
    `Your request was rejected: ${data.rejectionReason}`
  );
}
```

---

## 13. Performance Optimization

### Async Processing
```csharp
// Don't block approval completion waiting for webhook
public async Task CompleteApprovalAsync(int requestId)
{
    // 1. Update status in database
    var request = await _context.ApprovalRequests.FindAsync(requestId);
    request.Status = "approved";
    await _context.SaveChangesAsync();

    // 2. Queue webhook for background processing
    _ = Task.Run(async () =>
    {
        await _webhookService.SendApprovalStatusWebhookAsync(request);
    });

    // 3. Return immediately
    return;
}
```

### Batch Processing (Future)
```csharp
// Process multiple webhooks in batch
public async Task ProcessWebhookBatchAsync(List<int> requestIds)
{
    var tasks = requestIds.Select(id =>
        SendApprovalStatusWebhookAsync(id)
    );

    await Task.WhenAll(tasks);
}
```

---

## Document Version History

| Version | Date | Author | Changes |
|---------|------|--------|---------|
| 1.0 | 2025-11-18 | System Architect | Initial version |

---

**Status**: Ready for Implementation
