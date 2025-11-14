# ⚡ Matrix Authority - Quick Start Guide

**Super cepat setup dan integrasi Matrix Authority dalam 5 menit!**

---

## 🚀 Quick Setup (Development)

### 1. Database Setup (1 menit)

```bash
# Create database
mysql -u root -p
CREATE DATABASE approval;
exit;

# Run migrations & seed
mysql -u root -p approval < db-migrations.sql
mysql -u root -p approval < db-seed.sql
mysql -u root -p approval < db-seed-templates.sql
```

### 2. Start Backend (1 menit)

```bash
cd backend/MatrixAuthority.API
dotnet restore
dotnet run
```

Backend running at: http://localhost:5000

### 3. Start Frontend (1 menit)

```bash
cd frontend
npm install
npm run serve
```

Frontend running at: http://localhost:8080

### 4. Login (30 detik)

**URL:** http://localhost:8080
**Username:** `admin`
**Password:** (check db-seed.sql atau reset)

---

## 📝 Quick Integration

### Step 1: Get JWT Token

```bash
curl -X POST http://localhost:5000/api/user/login \
  -H "Content-Type: application/json" \
  -d '{
    "username": "admin",
    "password": "your-password"
  }'

# Response:
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {...}
}
```

Save the token!

### Step 2: Register Your Application

```bash
curl -X POST http://localhost:5000/api/application \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "My App",
    "description": "My Application Description",
    "webhookUrl": "http://myapp.com/webhook",
    "isActive": true
  }'

# Response:
{
  "id": 5,
  "name": "My App",
  ...
}
```

Save the application ID!

### Step 3: Create Approval Request

```bash
curl -X POST http://localhost:5000/api/approval \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "applicationId": 5,
    "requestId": "MY-REQ-001",
    "title": "Test Approval",
    "description": "Testing approval workflow",
    "templateId": 1,
    "data": {
      "amount": 10000000,
      "notes": "Test data"
    }
  }'

# Response:
{
  "id": 100,
  "status": "pending",
  "currentStep": 1,
  "totalSteps": 2,
  ...
}
```

### Step 4: Check Status

```bash
curl http://localhost:5000/api/approval/100 \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

---

## 🎯 Template IDs Cheat Sheet

| Template ID | Name | Department | Approvers |
|-------------|------|------------|-----------|
| 1 | TOP Approval | CRM | Manager → Director |
| 2 | Margin Approval | CRM | Manager → Director |
| 3 | Quotation Value | CRM | Manager → Director |
| 4 | BPO Approval | CRM | Manager → Director |
| 5 | PO Approval | CRM | Manager → Finance |
| 6 | DJO Approval | CRM | Manager → Admin |
| 7 | Bank Transfer | Finance | Bu Dewi + Bu Melvin (parallel) |
| 8 | Buffer Journal | Finance | Bu Selly |
| 9 | Invoice Date | Finance | Bu Dewi → Bu Selly |
| 10 | Purchase Request | PPC | Manager → Finance |
| 11 | BOM List | Engineer | Manager → Director |
| 12 | BOQ Quotation | Engineer | Manager → CRM Manager |

---

## 🔗 Quick SDK Integration

### JavaScript / Node.js

**Install SDK:**
```bash
# Copy matrix-authority-sdk.js to your project
cp integration-sdk/matrix-authority-sdk.js ./lib/
```

**Use SDK:**
```javascript
const MatrixAuthorityClient = require('./lib/matrix-authority-sdk');

const client = new MatrixAuthorityClient(
    'http://localhost:5000',
    'your-api-key'
);

// Create approval
const approval = await client.createApprovalRequest({
    applicationId: 5,
    requestId: 'MY-REQ-001',
    title: 'Purchase Request',
    templateId: 10,
    data: { quantity: 100 }
});

console.log('Approval ID:', approval.id);

// Check status
const status = await client.getApprovalRequest(approval.id);
console.log('Status:', status.status);
```

### C# / .NET

**Add SDK:**
```bash
# Copy MatrixAuthoritySDK.cs to your project
cp integration-sdk/MatrixAuthoritySDK.cs ./Services/
```

**Use SDK:**
```csharp
using MatrixAuthority.SDK;

var client = new MatrixAuthorityClient(
    "http://localhost:5000",
    "your-api-key"
);

var approval = await client.CreateApprovalRequestAsync(new CreateApprovalRequest
{
    ApplicationId = 5,
    RequestId = "MY-REQ-001",
    Title = "Purchase Request",
    TemplateId = 10,
    Data = new { quantity = 100 }
});

Console.WriteLine($"Approval ID: {approval.Id}");
```

---

## 📡 Quick Webhook Setup

### Express.js Example

```javascript
app.post('/webhook/approval', (req, res) => {
    const webhook = req.body;

    console.log(`[Approval Update] ${webhook.data.requestId}: ${webhook.data.status}`);

    if (webhook.data.status === 'approved') {
        // ✅ Process approved request
        processApprovedRequest(webhook.data.requestId);
    } else if (webhook.data.status === 'rejected') {
        // ❌ Handle rejection
        handleRejection(webhook.data.requestId, webhook.data.steps);
    }

    res.status(200).send('OK');
});
```

### ASP.NET Core Example

```csharp
[HttpPost("webhook/approval")]
public IActionResult ReceiveWebhook([FromBody] ApprovalWebhookPayload webhook)
{
    _logger.LogInformation($"[Approval Update] {webhook.Data.RequestId}: {webhook.Data.Status}");

    switch (webhook.Data.Status)
    {
        case "approved":
            ProcessApprovedRequest(webhook.Data.RequestId);
            break;
        case "rejected":
            HandleRejection(webhook.Data.RequestId, webhook.Data.Steps);
            break;
    }

    return Ok();
}
```

---

## 🧪 Quick Testing

### Test Approval Flow

```bash
# 1. Login as admin
TOKEN=$(curl -X POST http://localhost:5000/api/user/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"your-password"}' \
  | jq -r '.token')

# 2. Create approval request
APPROVAL_ID=$(curl -X POST http://localhost:5000/api/approval \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "applicationId": 1,
    "requestId": "TEST-001",
    "title": "Test Approval",
    "templateId": 1
  }' | jq -r '.id')

echo "Approval ID: $APPROVAL_ID"

# 3. Get approval steps
curl http://localhost:5000/api/approval/$APPROVAL_ID/steps \
  -H "Authorization: Bearer $TOKEN"

# 4. Approve step (as manager)
curl -X POST http://localhost:5000/api/approval/$APPROVAL_ID/steps/1/approve \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"comment": "Approved for testing"}'

# 5. Check final status
curl http://localhost:5000/api/approval/$APPROVAL_ID \
  -H "Authorization: Bearer $TOKEN"
```

---

## 🔍 Quick Troubleshooting

### Problem: Can't connect to backend

```bash
# Check if backend is running
curl http://localhost:5000/api/user

# Check MySQL
systemctl status mysql
mysql -u root -p approval
```

### Problem: Login fails

```bash
# Check user exists
mysql -u root -p approval
SELECT * FROM Users WHERE Username = 'admin';

# Reset password (if needed)
UPDATE Users
SET PasswordHash = '$2a$11$newHashHere'
WHERE Username = 'admin';
```

### Problem: Webhook not received

```bash
# Check webhook logs
mysql -u root -p approval
SELECT * FROM WebhookLogs ORDER BY CreatedAt DESC LIMIT 5;

# Check application webhook URL
SELECT Id, Name, WebhookUrl FROM Applications;
```

### Problem: Can't approve

```bash
# Check step assignment
SELECT
    asi.Id,
    asi.StepNumber,
    asi.ApproverUserId,
    asi.ApproverRole,
    asi.Status,
    u.FullName
FROM ApprovalStepInstances asi
LEFT JOIN Users u ON asi.ApproverUserId = u.Id
WHERE asi.RequestId = 100;
```

---

## 📊 Quick Monitoring Queries

### Check Pending Approvals

```sql
SELECT
    ar.Id,
    ar.Title,
    ar.Status,
    ar.CurrentStep,
    ar.TotalSteps,
    a.Name as Application,
    ar.CreatedAt
FROM ApprovalRequests ar
JOIN Applications a ON ar.ApplicationId = a.Id
WHERE ar.Status = 'pending'
ORDER BY ar.CreatedAt DESC;
```

### Check Webhook Failures

```sql
SELECT
    wl.Id,
    wl.EndpointUrl,
    wl.ResponseStatus,
    wl.ResponseBody,
    wl.CreatedAt
FROM WebhookLogs wl
WHERE wl.ResponseStatus != 200
ORDER BY wl.CreatedAt DESC
LIMIT 10;
```

### Check User Pending Tasks

```sql
SELECT
    ar.Id,
    ar.Title,
    asi.StepNumber,
    ar.CurrentStep,
    ar.CreatedAt
FROM ApprovalRequests ar
JOIN ApprovalStepInstances asi ON ar.Id = asi.RequestId
WHERE asi.ApproverUserId = 5
  AND asi.Status = 'pending'
ORDER BY ar.CreatedAt;
```

---

## 🎯 API Endpoints Cheat Sheet

### Authentication
```bash
POST /api/user/login              # Login
POST /api/user                    # Create user
GET  /api/user/{id}               # Get user
```

### Approvals
```bash
POST /api/approval                          # Create approval request
GET  /api/approval                          # Get all approvals
GET  /api/approval/{id}                     # Get approval by ID
GET  /api/approval/my-approvals             # Get my pending approvals
POST /api/approval/{id}/steps/{stepId}/approve  # Approve step
POST /api/approval/{id}/steps/{stepId}/reject   # Reject step
PUT  /api/approval/{id}/cancel              # Cancel request
GET  /api/approval/{id}/steps               # Get approval steps
```

### Templates
```bash
GET  /api/template                # Get all templates
GET  /api/template/{id}           # Get template by ID
POST /api/template                # Create template (Admin)
POST /api/template/{id}/steps     # Add template step (Admin)
```

### Applications
```bash
GET  /api/application             # Get all applications
GET  /api/application/{id}        # Get application by ID
POST /api/application             # Register application (Admin)
```

---

## 🔐 Authorization Headers

**All authenticated requests:**
```bash
Authorization: Bearer YOUR_JWT_TOKEN
```

**Example:**
```bash
curl http://localhost:5000/api/approval \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

---

## 📱 Common Use Cases

### Use Case 1: Simple Sequential Approval

```javascript
// Create approval with 2 sequential steps
const approval = await client.createApprovalRequest({
    applicationId: 1,
    requestId: 'SEQ-001',
    title: 'Sequential Approval Test',
    templateId: 1,  // Manager → Director
    data: { amount: 5000000 }
});

// Manager approves → moves to Director
// Director approves → status becomes 'approved'
```

### Use Case 2: Parallel Approval

```javascript
// Create approval with parallel approvers
const approval = await client.createApprovalRequest({
    applicationId: 1,
    requestId: 'PAR-001',
    title: 'Bank Transfer Request',
    templateId: 7,  // Bu Dewi + Bu Melvin (parallel)
    data: { amount: 100000000, bankAccount: '12345' }
});

// Bu Dewi approves → still pending (waiting Bu Melvin)
// Bu Melvin approves → status becomes 'approved'
```

### Use Case 3: Cancel Request

```javascript
// Requester can cancel before approval completes
await client.cancelApprovalRequest(approvalId);

// Webhook sent with status: 'cancelled'
```

---

## 🎓 Best Practices

### 1. Always Handle Webhooks

```javascript
// Good - Handle all status
app.post('/webhook', (req, res) => {
    switch (req.body.data.status) {
        case 'approved':
            processApproved(req.body.data);
            break;
        case 'rejected':
            handleRejected(req.body.data);
            break;
        case 'cancelled':
            handleCancelled(req.body.data);
            break;
    }
    res.status(200).send('OK');
});
```

### 2. Store Approval Request ID

```javascript
// Save Matrix Authority approval ID in your database
await db.purchaseRequests.update({
    id: 'PR-001',
    matrixApprovalId: approval.id,
    matrixStatus: 'pending'
});
```

### 3. Add Custom Data

```javascript
// Use data field for your custom info
const approval = await client.createApprovalRequest({
    ...
    data: {
        // Your custom fields
        purchaseOrderNumber: 'PO-12345',
        department: 'IT',
        budgetCode: 'BDG-001',
        requestedBy: 'John Doe',
        items: [...]
    }
});

// Webhook will return your custom data
```

### 4. Monitor Webhook Failures

```javascript
// Setup monitoring
setInterval(async () => {
    const failedWebhooks = await db.query(`
        SELECT * FROM WebhookLogs
        WHERE ResponseStatus != 200
        AND CreatedAt > NOW() - INTERVAL 1 HOUR
    `);

    if (failedWebhooks.length > 0) {
        alertAdmin(failedWebhooks);
    }
}, 300000); // Check every 5 minutes
```

---

## 📖 Further Reading

- **Complete API Docs:** [API_DOCUMENTATION.md](API_DOCUMENTATION.md)
- **Integration Guide:** [integration-sdk/README.md](integration-sdk/README.md)
- **Implementation Summary:** [IMPLEMENTATION_SUMMARY.md](IMPLEMENTATION_SUMMARY.md)
- **Full README:** [README.md](README.md)

---

## 🆘 Need Help?

**Quick Checks:**
1. Backend running? → `curl http://localhost:5000/api/user`
2. Database accessible? → `mysql -u root -p approval`
3. JWT token valid? → Check expiration (24 hours)
4. User has permission? → Check authorization

**Still stuck?** Check [API_DOCUMENTATION.md](API_DOCUMENTATION.md) or [Troubleshooting section](README.md#-troubleshooting)

---

**Happy Approving! 🎉**

