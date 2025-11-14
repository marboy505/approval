# Matrix Authority Integration SDK

SDK untuk integrasi aplikasi eksternal dengan Matrix Authority Approval System.

## 📦 Available SDKs

- **C# (.NET)**: `MatrixAuthoritySDK.cs`
- **JavaScript/Node.js**: `matrix-authority-sdk.js`
- **PHP**: `matrix-authority-sdk.php` _(coming soon)_
- **Python**: `matrix_authority_sdk.py` _(coming soon)_

---

## 🚀 Quick Start

### C# / .NET

```csharp
using MatrixAuthority.SDK;

// Initialize client
var client = new MatrixAuthorityClient(
    "http://localhost:5000",
    "your-api-key"
);

// Create approval request
var request = new CreateApprovalRequest
{
    ApplicationId = 1,
    RequestId = "MFG-REQ-001",
    Title = "Approval Purchase Request - Material A",
    Description = "Purchase Request untuk Material A sebanyak 100 units",
    TemplateId = 1,
    RequesterUserId = 5,
    Data = new {
        materialName = "Material A",
        quantity = 100,
        estimatedPrice = 10000000
    }
};

var approval = await client.CreateApprovalRequestAsync(request);
Console.WriteLine($"Approval created with ID: {approval.Id}");

// Check status
var status = await client.GetApprovalRequestAsync(approval.Id);
Console.WriteLine($"Status: {status.Status}");
```

### JavaScript / Node.js

```javascript
const MatrixAuthorityClient = require('./matrix-authority-sdk');

// Initialize client
const client = new MatrixAuthorityClient(
    'http://localhost:5000',
    'your-api-key'
);

// Create approval request
const approval = await client.createApprovalRequest({
    applicationId: 1,
    requestId: 'MFG-REQ-001',
    title: 'Approval Purchase Request - Material A',
    description: 'Purchase Request untuk Material A sebanyak 100 units',
    templateId: 1,
    requesterUserId: 5,
    data: {
        materialName: 'Material A',
        quantity: 100,
        estimatedPrice: 10000000
    }
});

console.log('Approval created:', approval.id);

// Check status
const status = await client.getApprovalRequest(approval.id);
console.log('Status:', status.status);
```

---

## 🔄 Integration Flow

```
┌─────────────────────┐
│  Your Application   │
│  (Manufacturing,    │
│   CRM, Finance)     │
└──────────┬──────────┘
           │
           │ 1. Create Approval Request
           │    SDK: createApprovalRequest()
           ▼
┌─────────────────────┐
│ Matrix Authority    │
│  Approval System    │
└──────────┬──────────┘
           │
           │ 2. Process Approval
           │    (Approvers approve/reject)
           ▼
┌─────────────────────┐
│   Webhook Callback  │
│   Your Endpoint     │
└──────────┬──────────┘
           │
           │ 3. Handle Result
           ▼
┌─────────────────────┐
│   Your Application  │
│   Process Result    │
└─────────────────────┘
```

---

## 📝 Template IDs

Berdasarkan seed data, berikut adalah Template IDs yang tersedia:

### CRM & Estimator
- **TOP Approval**: Template ID `1`
- **Margin Approval**: Template ID `2`
- **Quotation Value Approval**: Template ID `3`
- **BPO Approval**: Template ID `4`
- **PO Approval**: Template ID `5`
- **DJO Approval**: Template ID `6`

### Finance
- **Bank Transfer Approval**: Template ID `7` (Parallel: Bu Dewi & Bu Melvin)
- **Buffer Journal HPP Approval**: Template ID `8`
- **Invoice Date Change Approval**: Template ID `9`

### PPC
- **Purchase Request (PR) Approval**: Template ID `10`

### Engineer
- **BOM List Approval**: Template ID `11`
- **BOQ Quotation Approval**: Template ID `12`

---

## 🔗 Webhook Handler

Aplikasi eksternal harus menyediakan endpoint untuk menerima webhook callback.

### Express.js Example

```javascript
app.post('/webhook/approval', (req, res) => {
    const webhook = client.parseWebhookPayload(req.body);

    console.log('Approval Status Update:', {
        requestId: webhook.requestId,
        status: webhook.status,
        currentStep: webhook.currentStep,
        totalSteps: webhook.totalSteps
    });

    // Handle based on status
    if (webhook.status === 'approved') {
        // All steps approved - process the request
        processApprovedRequest(webhook.requestId, webhook.customData);
    } else if (webhook.status === 'rejected') {
        // Request rejected - handle rejection
        handleRejectedRequest(webhook.requestId, webhook.steps);
    } else if (webhook.status === 'pending') {
        // Still in progress - update UI
        updateApprovalProgress(webhook.requestId, webhook.currentStep);
    }

    res.status(200).send('OK');
});
```

### ASP.NET Core Example

```csharp
[HttpPost("webhook/approval")]
public IActionResult ReceiveApprovalWebhook([FromBody] ApprovalWebhookPayload webhook)
{
    _logger.LogInformation($"Approval Status Update: {webhook.Data.RequestId} - {webhook.Data.Status}");

    // Handle based on status
    switch (webhook.Data.Status)
    {
        case "approved":
            ProcessApprovedRequest(webhook.Data.RequestId, webhook.Data.CustomData);
            break;
        case "rejected":
            HandleRejectedRequest(webhook.Data.RequestId, webhook.Data.Steps);
            break;
        case "pending":
            UpdateApprovalProgress(webhook.Data.RequestId, webhook.Data.CurrentStep);
            break;
    }

    return Ok();
}
```

---

## 📊 Webhook Payload Structure

```json
{
  "eventType": "approval_status_update",
  "timestamp": "2025-11-05T10:30:00Z",
  "data": {
    "approvalRequestId": 123,
    "requestId": "MFG-REQ-001",
    "applicationId": 1,
    "status": "approved",
    "title": "Approval Purchase Request - Material A",
    "description": "Purchase Request untuk Material A sebanyak 100 units",
    "currentStep": 2,
    "totalSteps": 2,
    "customData": {
      "materialName": "Material A",
      "quantity": 100,
      "estimatedPrice": 10000000
    },
    "steps": [
      {
        "stepNumber": 1,
        "approverRole": "Manager",
        "approverName": "PPC Manager",
        "status": "approved",
        "approvedAt": "2025-11-05T10:15:00Z",
        "comment": "Approved"
      },
      {
        "stepNumber": 2,
        "approverRole": "Finance Manager",
        "approverName": "Bu Dewi",
        "status": "approved",
        "approvedAt": "2025-11-05T10:30:00Z",
        "comment": "Budget tersedia, approved"
      }
    ],
    "createdAt": "2025-11-05T10:00:00Z",
    "updatedAt": "2025-11-05T10:30:00Z"
  }
}
```

---

## 🔐 Authentication

Matrix Authority menggunakan API Key authentication untuk aplikasi eksternal.

1. Register aplikasi Anda di Matrix Authority
2. Dapatkan API Key
3. Include API Key di header setiap request:
   ```
   X-API-Key: your-api-key-here
   ```

---

## ⚙️ Configuration

### Register Your Application

Sebelum menggunakan SDK, aplikasi harus didaftarkan terlebih dahulu:

```sql
INSERT INTO Applications (Name, Description, WebhookUrl, IsActive, CreatedAt)
VALUES (
    'Manufacturing System',
    'Sistem Manufacturing untuk Purchase Request',
    'https://manufacturing.company.com/webhook/approval',
    TRUE,
    NOW()
);
```

### Get Application ID

Query untuk mendapatkan Application ID:

```sql
SELECT Id FROM Applications WHERE Name = 'Manufacturing System';
```

---

## 📖 API Reference

### Methods

#### `createApprovalRequest(request)`
Membuat approval request baru.

**Parameters:**
- `applicationId` (int): ID aplikasi yang terdaftar
- `requestId` (string): ID request dari aplikasi eksternal
- `title` (string): Judul approval
- `description` (string): Deskripsi approval
- `templateId` (int): ID template approval
- `requesterUserId` (int, optional): ID user yang request
- `data` (object): Data custom dalam format JSON

**Returns:** `ApprovalRequestResponse`

---

#### `getApprovalRequest(approvalRequestId)`
Mendapatkan detail approval request.

**Parameters:**
- `approvalRequestId` (int): ID approval request

**Returns:** `ApprovalRequestResponse`

---

#### `getAllApprovalRequests()`
Mendapatkan semua approval requests.

**Returns:** `ApprovalRequestResponse[]`

---

#### `cancelApprovalRequest(approvalRequestId)`
Cancel approval request.

**Parameters:**
- `approvalRequestId` (int): ID approval request

**Returns:** `ApprovalRequestResponse`

---

#### `getApprovalSteps(approvalRequestId)`
Mendapatkan semua steps dari approval request.

**Parameters:**
- `approvalRequestId` (int): ID approval request

**Returns:** `ApprovalStepData[]`

---

## 🐛 Error Handling

### C#

```csharp
try
{
    var approval = await client.CreateApprovalRequestAsync(request);
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"HTTP Error: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
```

### JavaScript

```javascript
try {
    const approval = await client.createApprovalRequest(request);
} catch (error) {
    console.error('Error:', error.message);
}
```

---

## 📞 Support

Untuk pertanyaan atau issue, silakan buka ticket di repository Matrix Authority atau hubungi tim development.

---

## 📄 License

Matrix Authority Integration SDK - Internal Use Only
