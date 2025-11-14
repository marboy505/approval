# Matrix Authority BPM - Integration Guide

**For**: Application Developers
**Purpose**: How to integrate your application with Matrix Authority BPM

---

## Table of Contents

1. [Quick Start](#quick-start)
2. [Authentication](#authentication)
3. [Create Approval Request](#create-approval-request)
4. [Webhook Integration](#webhook-integration)
5. [Check Request Status](#check-request-status)
6. [Code Examples](#code-examples)
7. [Testing](#testing)

---

## Quick Start

### Step 1: Register Your Application

Contact Matrix Authority admin to register your application and get:
- **Application ID**
- **API Key**
- **Webhook URL** (your application's endpoint)

### Step 2: Install Dependencies

**JavaScript/Node.js**
```bash
npm install axios
```

**Python**
```bash
pip install requests
```

**PHP**
```bash
composer require guzzlehttp/guzzle
```

### Step 3: Configure API Client

```javascript
// config.js
const MATRIX_AUTHORITY_CONFIG = {
  baseUrl: 'http://localhost:8080/api',
  apiKey: 'your-api-key-here',
  applicationId: 1
};
```

---

## Authentication

Matrix Authority uses **JWT Bearer Token** authentication.

### Login

**Endpoint**: `POST /api/User/login`

**Request**:
```http
POST http://localhost:8080/api/User/login
Content-Type: application/json

{
  "username": "your-app-user",
  "password": "your-password"
}
```

**Response**:
```json
{
  "success": true,
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "id": 1,
    "username": "your-app-user",
    "fullName": "Application Service Account",
    "email": "app@iotech.my.id"
  },
  "message": "Login successful"
}
```

### Using Token

Include token in all subsequent requests:

```http
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

---

## Create Approval Request

### Endpoint

**POST** `/api/Bpm/start-workflow`

### Request Parameters

| Field | Type | Required | Description |
|-------|------|----------|-------------|
| applicationId | int | Yes | Your application ID |
| transactionTypeId | int | Yes | Type of approval (PR, BOM, etc) |
| requesterId | int | Yes | User ID who requested |
| title | string | Yes | Short description |
| description | string | No | Detailed description |
| amount | decimal | No | Amount (if applicable) |
| metadata | object | No | Custom data (JSON) |

### Example Request

```http
POST http://localhost:8080/api/Bpm/start-workflow
Authorization: Bearer {your-token}
Content-Type: application/json

{
  "applicationId": 1,
  "transactionTypeId": 1,
  "requesterId": 5,
  "title": "PR-2025-001: Office Supplies Purchase",
  "description": "Monthly office supplies purchase request",
  "amount": 5000000,
  "metadata": {
    "pr_number": "PR-2025-001",
    "department": "IT",
    "requested_by": "John Doe",
    "items": [
      {
        "name": "Laptop Dell XPS 15",
        "quantity": 2,
        "unit_price": 25000000,
        "total": 50000000
      },
      {
        "name": "Mouse Logitech MX Master",
        "quantity": 2,
        "unit_price": 1500000,
        "total": 3000000
      }
    ],
    "total_items": 2,
    "total_amount": 53000000,
    "notes": "Urgent: Required for new employees"
  }
}
```

### Example Response

```json
{
  "success": true,
  "data": {
    "requestId": 123,
    "status": "pending",
    "currentStep": 1,
    "totalSteps": 3,
    "request": {
      "id": 123,
      "requestId": "REQ-2025-00123",
      "title": "PR-2025-001: Office Supplies Purchase",
      "status": "pending",
      "createdAt": "2025-11-14T10:00:00Z"
    },
    "steps": [
      {
        "stepNumber": 1,
        "approverRole": "DEPARTMENT_MANAGER",
        "approverUser": "Manager IT",
        "status": "pending",
        "required": true
      },
      {
        "stepNumber": 2,
        "approverRole": "FINANCE_DIRECTOR",
        "status": "waiting",
        "required": true
      },
      {
        "stepNumber": 3,
        "approverRole": "CEO",
        "status": "waiting",
        "required": true
      }
    ]
  },
  "message": "Workflow started successfully"
}
```

**Important**: Save the `requestId` (123) for status checking!

---

## Webhook Integration

Matrix Authority will call your webhook URL when approval status changes.

### Setup Webhook Endpoint

Create an endpoint in your application:

**Your Application**: `POST https://your-app.iotech.my.id/api/webhook/approval`

### Webhook Payload

```json
{
  "requestId": "PR-2025-001",
  "matrixRequestId": 123,
  "status": "approved",
  "finalStatus": true,
  "approvedBy": {
    "userId": 10,
    "username": "ceo",
    "fullName": "John Smith",
    "email": "ceo@iotech.my.id"
  },
  "approvedAt": "2025-11-14T14:30:00Z",
  "totalSteps": 3,
  "completedSteps": 3,
  "steps": [
    {
      "stepNumber": 1,
      "approverRole": "DEPARTMENT_MANAGER",
      "approverName": "Manager IT",
      "status": "approved",
      "approvedAt": "2025-11-14T10:30:00Z",
      "comment": "Budget available, approved"
    },
    {
      "stepNumber": 2,
      "approverRole": "FINANCE_DIRECTOR",
      "approverName": "Finance Director",
      "status": "approved",
      "approvedAt": "2025-11-14T12:00:00Z",
      "comment": "Approved"
    },
    {
      "stepNumber": 3,
      "approverRole": "CEO",
      "approverName": "John Smith",
      "status": "approved",
      "approvedAt": "2025-11-14T14:30:00Z",
      "comment": "Final approval granted"
    }
  ],
  "metadata": {
    "pr_number": "PR-2025-001",
    "department": "IT",
    "total_amount": 53000000
  }
}
```

### Status Values

| Status | Description |
|--------|-------------|
| `pending` | Waiting for approval |
| `approved` | All approvals completed |
| `rejected` | Rejected by an approver |
| `cancelled` | Cancelled by requester |

### Webhook Security

Verify webhook authenticity using signature:

```javascript
const crypto = require('crypto');

function verifyWebhookSignature(payload, signature, secret) {
  const hmac = crypto.createHmac('sha256', secret);
  hmac.update(JSON.stringify(payload));
  const calculatedSignature = hmac.digest('hex');

  return signature === calculatedSignature;
}

// In your webhook handler
app.post('/api/webhook/approval', (req, res) => {
  const signature = req.headers['x-matrix-signature'];
  const payload = req.body;

  if (!verifyWebhookSignature(payload, signature, 'your-webhook-secret')) {
    return res.status(401).json({ error: 'Invalid signature' });
  }

  // Process webhook...
});
```

---

## Check Request Status

### Get Request Status

**Endpoint**: `GET /api/Bpm/requests/{requestId}`

**Request**:
```http
GET http://localhost:8080/api/Bpm/requests/123
Authorization: Bearer {your-token}
```

**Response**:
```json
{
  "success": true,
  "data": {
    "id": 123,
    "requestId": "REQ-2025-00123",
    "title": "PR-2025-001: Office Supplies Purchase",
    "status": "approved",
    "currentStep": 3,
    "totalSteps": 3,
    "amount": 53000000,
    "createdAt": "2025-11-14T10:00:00Z",
    "completedAt": "2025-11-14T14:30:00Z",
    "requester": {
      "id": 5,
      "fullName": "Kevin Taylor",
      "email": "kevin.taylor@iotech.my.id"
    },
    "steps": [...]
  }
}
```

### Get Request History

**Endpoint**: `GET /api/Bpm/requests/{requestId}/history`

**Response**:
```json
{
  "success": true,
  "data": [
    {
      "stepNumber": 1,
      "action": "APPROVE",
      "approverName": "Manager IT",
      "approvedAt": "2025-11-14T10:30:00Z",
      "comment": "Budget available"
    },
    {
      "stepNumber": 2,
      "action": "APPROVE",
      "approverName": "Finance Director",
      "approvedAt": "2025-11-14T12:00:00Z",
      "comment": "Approved"
    },
    {
      "stepNumber": 3,
      "action": "APPROVE",
      "approverName": "John Smith",
      "approvedAt": "2025-11-14T14:30:00Z",
      "comment": "Final approval"
    }
  ]
}
```

---

## Code Examples

### Example 1: Lite PPC - PR Approval Integration

**File**: `lite-ppc/services/approvalService.js`

```javascript
const axios = require('axios');

class MatrixApprovalService {
  constructor() {
    this.baseUrl = 'http://localhost:8080/api';
    this.token = null;
  }

  async login() {
    const response = await axios.post(`${this.baseUrl}/User/login`, {
      username: 'lite_ppc_service',
      password: 'secure-password'
    });
    this.token = response.data.token;
  }

  async createPRApproval(prData) {
    if (!this.token) await this.login();

    const response = await axios.post(
      `${this.baseUrl}/Bpm/start-workflow`,
      {
        applicationId: 1, // Lite PPC
        transactionTypeId: 1, // PR Approval
        requesterId: prData.requested_by_id,
        title: `${prData.pr_number}: ${prData.description}`,
        description: prData.notes,
        amount: prData.total_amount,
        metadata: {
          pr_number: prData.pr_number,
          department: prData.department,
          items: prData.items,
          vendor: prData.vendor
        }
      },
      {
        headers: { Authorization: `Bearer ${this.token}` }
      }
    );

    return response.data;
  }

  async checkStatus(matrixRequestId) {
    if (!this.token) await this.login();

    const response = await axios.get(
      `${this.baseUrl}/Bpm/requests/${matrixRequestId}`,
      {
        headers: { Authorization: `Bearer ${this.token}` }
      }
    );

    return response.data;
  }
}

module.exports = new MatrixApprovalService();
```

**Usage in PR Creation**:

```javascript
// lite-ppc/controllers/prController.js
const approvalService = require('../services/approvalService');

async function createPurchaseRequest(req, res) {
  const prData = req.body;

  // 1. Save PR to database
  const pr = await db.PurchaseRequest.create({
    pr_number: prData.pr_number,
    department: prData.department,
    total_amount: prData.total_amount,
    status: 'pending_approval',
    requested_by: req.user.id
  });

  // 2. Create approval request in Matrix Authority
  try {
    const approval = await approvalService.createPRApproval({
      ...prData,
      requested_by_id: req.user.id
    });

    // 3. Save Matrix request ID
    await pr.update({
      matrix_request_id: approval.data.requestId
    });

    res.json({
      success: true,
      message: 'PR created and sent for approval',
      pr_number: pr.pr_number,
      approval_status: 'pending'
    });
  } catch (error) {
    // Rollback if approval creation fails
    await pr.update({ status: 'draft' });
    throw error;
  }
}
```

**Webhook Handler**:

```javascript
// lite-ppc/controllers/webhookController.js

async function handleApprovalWebhook(req, res) {
  const { matrixRequestId, status, metadata } = req.body;

  // Find PR by Matrix request ID
  const pr = await db.PurchaseRequest.findOne({
    where: { matrix_request_id: matrixRequestId }
  });

  if (!pr) {
    return res.status(404).json({ error: 'PR not found' });
  }

  // Update PR status
  await pr.update({
    approval_status: status,
    approved_at: status === 'approved' ? new Date() : null,
    rejected_at: status === 'rejected' ? new Date() : null
  });

  // If approved, continue to PO creation
  if (status === 'approved') {
    await convertPRtoPO(pr);
  }

  // Send notification to requester
  await sendNotification(pr.requested_by, {
    title: `PR ${pr.pr_number} ${status}`,
    message: `Your purchase request has been ${status}`
  });

  res.json({ success: true });
}

async function convertPRtoPO(pr) {
  // Create PO from approved PR
  const po = await db.PurchaseOrder.create({
    po_number: generatePONumber(),
    pr_id: pr.id,
    vendor_id: pr.vendor_id,
    total_amount: pr.total_amount,
    status: 'pending'
  });

  await pr.update({ po_id: po.id });
}
```

### Example 2: Engineer App - BOM Approval

**File**: `engineer-app/services/bomApprovalService.js`

```javascript
const axios = require('axios');

async function submitBOMForApproval(bomId) {
  // Get BOM data
  const bom = await db.BOM.findByPk(bomId, {
    include: ['items', 'project']
  });

  // Login to Matrix Authority
  const auth = await axios.post('http://localhost:8080/api/User/login', {
    username: 'engineer_app_service',
    password: 'secure-password'
  });

  const token = auth.data.token;

  // Create approval request
  const response = await axios.post(
    'http://localhost:8080/api/Bpm/start-workflow',
    {
      applicationId: 2, // Engineer App
      transactionTypeId: 2, // BOM Approval
      requesterId: bom.created_by_id,
      title: `BOM-${bom.bom_number}: ${bom.project.name}`,
      description: `BOM approval for project ${bom.project.code}`,
      metadata: {
        bom_id: bom.id,
        bom_number: bom.bom_number,
        project_code: bom.project.code,
        project_name: bom.project.name,
        total_items: bom.items.length,
        estimated_cost: bom.estimated_cost
      }
    },
    {
      headers: { Authorization: `Bearer ${token}` }
    }
  );

  // Update BOM with Matrix request ID
  await bom.update({
    approval_status: 'pending',
    matrix_request_id: response.data.data.requestId
  });

  return response.data;
}

// Webhook handler
app.post('/api/webhook/approval', async (req, res) => {
  const { matrixRequestId, status, metadata } = req.body;

  const bom = await db.BOM.findOne({
    where: { matrix_request_id: matrixRequestId }
  });

  await bom.update({
    approval_status: status,
    approved_at: status === 'approved' ? new Date() : null
  });

  // If approved, mark BOM as ready for production
  if (status === 'approved') {
    await bom.update({ is_locked: true, production_ready: true });
  }

  res.json({ success: true });
});
```

### Example 3: Finance - Bank Transfer Approval

**File**: `finance-app/services/transferApprovalService.js`

```javascript
async function createTransferApproval(transferData) {
  const auth = await login();

  const response = await axios.post(
    `${MATRIX_API}/Bpm/start-workflow`,
    {
      applicationId: 3, // Finance App
      transactionTypeId: 3, // Bank Transfer
      requesterId: transferData.created_by_id,
      title: `Transfer: Rp ${transferData.amount.toLocaleString()} to ${transferData.recipient_name}`,
      description: transferData.description,
      amount: transferData.amount,
      metadata: {
        transfer_id: transferData.id,
        transfer_number: transferData.transfer_number,
        recipient_account: transferData.recipient_account,
        recipient_bank: transferData.recipient_bank,
        recipient_name: transferData.recipient_name,
        purpose: transferData.purpose
      }
    },
    {
      headers: { Authorization: `Bearer ${auth.token}` }
    }
  );

  return response.data;
}

// Webhook - Only Bu Dewi and Bu Melvin can approve
app.post('/api/webhook/approval', async (req, res) => {
  const { matrixRequestId, status, steps } = req.body;

  const transfer = await db.BankTransfer.findOne({
    where: { matrix_request_id: matrixRequestId }
  });

  // Check if both approvers approved
  const buDewiApproved = steps.find(s => s.approverName === 'Bu Dewi' && s.status === 'approved');
  const buMelvinApproved = steps.find(s => s.approverName === 'Bu Melvin' && s.status === 'approved');

  await transfer.update({
    approval_status: status,
    bu_dewi_approved: !!buDewiApproved,
    bu_melvin_approved: !!buMelvinApproved,
    approved_at: status === 'approved' ? new Date() : null
  });

  // If fully approved, process transfer
  if (status === 'approved') {
    await processTransfer(transfer);
  }

  res.json({ success: true });
});
```

### Example 4: PHP Integration (CRM/Estimator)

**File**: `crm/services/MarginApprovalService.php`

```php
<?php

namespace App\Services;

use GuzzleHttp\Client;

class MarginApprovalService
{
    private $client;
    private $baseUrl;
    private $token;

    public function __construct()
    {
        $this->baseUrl = 'http://localhost:8080/api';
        $this->client = new Client();
    }

    public function login()
    {
        $response = $this->client->post("{$this->baseUrl}/User/login", [
            'json' => [
                'username' => env('MATRIX_USERNAME'),
                'password' => env('MATRIX_PASSWORD')
            ]
        ]);

        $data = json_decode($response->getBody(), true);
        $this->token = $data['token'];
    }

    public function createMarginApproval($quotation)
    {
        if (!$this->token) {
            $this->login();
        }

        $response = $this->client->post("{$this->baseUrl}/Bpm/start-workflow", [
            'headers' => [
                'Authorization' => "Bearer {$this->token}",
                'Content-Type' => 'application/json'
            ],
            'json' => [
                'applicationId' => 4, // CRM
                'transactionTypeId' => 6, // Margin Approval
                'requesterId' => $quotation->sales_person_id,
                'title' => "Margin Approval: {$quotation->quotation_number}",
                'description' => "Margin: {$quotation->margin_percentage}%",
                'amount' => $quotation->total_value,
                'metadata' => [
                    'quotation_id' => $quotation->id,
                    'quotation_number' => $quotation->quotation_number,
                    'customer' => $quotation->customer->name,
                    'margin_percentage' => $quotation->margin_percentage,
                    'total_value' => $quotation->total_value,
                    'total_cost' => $quotation->total_cost,
                    'profit' => $quotation->profit
                ]
            ]
        ]);

        return json_decode($response->getBody(), true);
    }
}
```

**Webhook Handler**:

```php
<?php

// routes/api.php
Route::post('/webhook/approval', 'WebhookController@handleApproval');

// app/Http/Controllers/WebhookController.php
class WebhookController extends Controller
{
    public function handleApproval(Request $request)
    {
        $matrixRequestId = $request->input('matrixRequestId');
        $status = $request->input('status');
        $metadata = $request->input('metadata');

        $quotation = Quotation::where('matrix_request_id', $matrixRequestId)->first();

        if (!$quotation) {
            return response()->json(['error' => 'Quotation not found'], 404);
        }

        $quotation->update([
            'approval_status' => $status,
            'approved_at' => $status === 'approved' ? now() : null
        ]);

        // If approved, convert to Sales Order
        if ($status === 'approved') {
            $this->convertToSalesOrder($quotation);
        }

        return response()->json(['success' => true]);
    }

    private function convertToSalesOrder($quotation)
    {
        $salesOrder = SalesOrder::create([
            'so_number' => $this->generateSONumber(),
            'quotation_id' => $quotation->id,
            'customer_id' => $quotation->customer_id,
            'total_value' => $quotation->total_value,
            'status' => 'confirmed'
        ]);

        $quotation->update(['sales_order_id' => $salesOrder->id]);
    }
}
```

---

## Testing

### Test with Postman

1. **Import Collection**

Download: [Matrix Authority Postman Collection](./postman/Matrix-Authority-Collection.json)

2. **Set Variables**

```
base_url: http://localhost:8080/api
username: admin
password: admin123
```

3. **Test Flow**

- Login → Get Token
- Create Approval Request
- Check Status
- (Manual) Approve in UI
- Check Status Again
- Verify Webhook Called

### Test Webhook Locally

Use **ngrok** to expose local webhook:

```bash
ngrok http 3000
```

Update your application webhook URL to ngrok URL:
```
https://abc123.ngrok.io/api/webhook/approval
```

### Unit Test Example

```javascript
// tests/approval.test.js
const approvalService = require('../services/approvalService');

describe('Matrix Approval Integration', () => {
  test('should create PR approval request', async () => {
    const prData = {
      pr_number: 'PR-TEST-001',
      department: 'IT',
      total_amount: 5000000,
      requested_by_id: 1
    };

    const result = await approvalService.createPRApproval(prData);

    expect(result.success).toBe(true);
    expect(result.data.status).toBe('pending');
    expect(result.data.requestId).toBeDefined();
  });

  test('should receive webhook callback', async () => {
    const webhookPayload = {
      matrixRequestId: 123,
      status: 'approved',
      metadata: { pr_number: 'PR-TEST-001' }
    };

    const response = await request(app)
      .post('/api/webhook/approval')
      .send(webhookPayload);

    expect(response.status).toBe(200);
    expect(response.body.success).toBe(true);
  });
});
```

---

## Troubleshooting

### Issue 1: 401 Unauthorized

**Cause**: Token expired or invalid

**Solution**:
```javascript
// Implement token refresh
if (error.response.status === 401) {
  await this.login(); // Refresh token
  return this.retry(originalRequest);
}
```

### Issue 2: Webhook not received

**Cause**: Network issue, firewall, or wrong URL

**Solution**:
1. Check webhook URL is accessible
2. Test with curl:
   ```bash
   curl -X POST https://your-app/api/webhook/approval \
     -H "Content-Type: application/json" \
     -d '{"test": true}'
   ```
3. Check Matrix Authority webhook logs

### Issue 3: Template not found

**Cause**: No template configured for this transaction type + amount

**Solution**:
Contact Matrix Authority admin to create template for your use case

---

## Support

**Documentation**: https://docs.matrix-authority.iotech.my.id
**API Reference**: http://localhost:8080/swagger
**Support Email**: support@iotech.my.id
**Slack Channel**: #matrix-authority-support

---

**Last Updated**: 2025-11-14
**Version**: 1.0
