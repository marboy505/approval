# Matrix Authority API Documentation

**Version:** 1.0
**Base URL:** `http://localhost:5000/api`
**Authentication:** JWT Bearer Token / API Key

---

## 📋 Table of Contents

1. [Authentication](#authentication)
2. [User Management](#user-management)
3. [Application Management](#application-management)
4. [Template Management](#template-management)
5. [Approval Management](#approval-management)
6. [Webhook Integration](#webhook-integration)
7. [Error Codes](#error-codes)

---

## 🔐 Authentication

Matrix Authority menggunakan **JWT Bearer Token** untuk autentikasi user dan **API Key** untuk aplikasi eksternal.

### Login

**Endpoint:** `POST /api/user/login`

**Request Body:**
```json
{
  "username": "admin",
  "password": "password123"
}
```

**Response:**
```json
{
  "user": {
    "id": 1,
    "username": "admin",
    "email": "admin@company.com",
    "fullName": "System Admin",
    "position": "Admin",
    "department": "IT",
    "isActive": true
  },
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

**Usage:**
```bash
# Subsequent requests
curl -H "Authorization: Bearer YOUR_JWT_TOKEN" \
     http://localhost:5000/api/approval
```

---

## 👥 User Management

### Create User

**Endpoint:** `POST /api/user`
**Auth:** Required

**Request Body:**
```json
{
  "username": "john.doe",
  "email": "john@company.com",
  "password": "securePassword123",
  "fullName": "John Doe",
  "position": "Manager",
  "department": "Finance"
}
```

**Response:** `201 Created`
```json
{
  "id": 5,
  "username": "john.doe",
  "email": "john@company.com",
  "fullName": "John Doe",
  "position": "Manager",
  "department": "Finance",
  "isActive": true,
  "createdAt": "2025-11-05T10:00:00Z"
}
```

### Get All Users

**Endpoint:** `GET /api/user`
**Auth:** Required

**Response:** `200 OK`
```json
[
  {
    "id": 1,
    "username": "admin",
    "email": "admin@company.com",
    "fullName": "System Admin",
    "position": "Admin",
    "department": "IT",
    "isActive": true
  },
  ...
]
```

### Get User by ID

**Endpoint:** `GET /api/user/{id}`
**Auth:** Required

**Response:** `200 OK`

### Update User

**Endpoint:** `PUT /api/user/{id}`
**Auth:** Required

**Request Body:**
```json
{
  "username": "john.doe",
  "email": "john.doe@company.com",
  "fullName": "John Doe",
  "position": "Senior Manager",
  "department": "Finance",
  "isActive": true
}
```

### Delete User (Soft Delete)

**Endpoint:** `DELETE /api/user/{id}`
**Auth:** Required

**Response:** `200 OK`

---

## 📱 Application Management

### Register Application

**Endpoint:** `POST /api/application`
**Auth:** Required (Admin)

**Request Body:**
```json
{
  "name": "Manufacturing System",
  "description": "Sistem Manufacturing untuk Purchase Request",
  "webhookUrl": "https://manufacturing.company.com/webhook/approval",
  "isActive": true
}
```

**Response:** `201 Created`
```json
{
  "id": 1,
  "name": "Manufacturing System",
  "description": "Sistem Manufacturing untuk Purchase Request",
  "webhookUrl": "https://manufacturing.company.com/webhook/approval",
  "isActive": true,
  "createdAt": "2025-11-05T10:00:00Z"
}
```

### Get All Applications

**Endpoint:** `GET /api/application`
**Auth:** Required

**Response:** `200 OK`

### Get Application by ID

**Endpoint:** `GET /api/application/{id}`
**Auth:** Required

### Update Application

**Endpoint:** `PUT /api/application/{id}`
**Auth:** Required (Admin)

### Delete Application

**Endpoint:** `DELETE /api/application/{id}`
**Auth:** Required (Admin)

---

## 📝 Template Management

### Create Template

**Endpoint:** `POST /api/template`
**Auth:** Required (Admin)

**Request Body:**
```json
{
  "name": "Purchase Request Approval",
  "description": "Template untuk approval Purchase Request",
  "isActive": true
}
```

**Response:** `201 Created`
```json
{
  "id": 1,
  "name": "Purchase Request Approval",
  "description": "Template untuk approval Purchase Request",
  "isActive": true,
  "createdById": 1,
  "createdAt": "2025-11-05T10:00:00Z"
}
```

### Add Template Step

**Endpoint:** `POST /api/template/{templateId}/steps`
**Auth:** Required (Admin)

**Request Body:**
```json
{
  "stepNumber": 1,
  "approverRole": "Manager",
  "approverUserId": 5,
  "required": true,
  "isParallel": false
}
```

**Notes:**
- `approverRole`: Role/position yang bisa approve (e.g., "Manager", "Director", "Finance Manager")
- `approverUserId`: (Optional) Specific user ID yang harus approve
- `required`: Apakah step ini wajib?
- `isParallel`: Untuk parallel approval, gunakan `stepNumber` yang sama dengan `isParallel: true`

**Example Parallel Approval:**
```json
// Step 1a - Bu Dewi (parallel dengan Bu Melvin)
{
  "stepNumber": 1,
  "approverRole": "Finance Manager",
  "approverUserId": 10,
  "required": true,
  "isParallel": true
}

// Step 1b - Bu Melvin (parallel dengan Bu Dewi)
{
  "stepNumber": 1,
  "approverRole": "Finance Director",
  "approverUserId": 11,
  "required": true,
  "isParallel": true
}

// Step 2 - Sequential (setelah step 1a dan 1b selesai)
{
  "stepNumber": 2,
  "approverRole": "Director",
  "approverUserId": 12,
  "required": true,
  "isParallel": false
}
```

### Get All Templates

**Endpoint:** `GET /api/template`
**Auth:** Required

**Response:** `200 OK`

### Get Template by ID

**Endpoint:** `GET /api/template/{id}`
**Auth:** Required

**Response:** `200 OK` (includes steps)

### Update Template

**Endpoint:** `PUT /api/template/{id}`
**Auth:** Required (Admin)

### Delete Template

**Endpoint:** `DELETE /api/template/{id}`
**Auth:** Required (Admin)

---

## ✅ Approval Management

### Create Approval Request

**Endpoint:** `POST /api/approval`
**Auth:** Required

**Request Body:**
```json
{
  "applicationId": 1,
  "requestId": "MFG-REQ-001",
  "title": "Purchase Request - Material A",
  "description": "Purchase Request untuk Material A sebanyak 100 units",
  "templateId": 10,
  "requesterUserId": 5,
  "data": {
    "materialName": "Material A",
    "quantity": 100,
    "estimatedPrice": 10000000,
    "urgency": "high"
  }
}
```

**Field Descriptions:**
- `applicationId`: ID aplikasi yang terdaftar
- `requestId`: ID request dari aplikasi eksternal (untuk tracking)
- `title`: Judul approval
- `description`: Deskripsi detail
- `templateId`: ID template approval yang akan digunakan
- `requesterUserId`: (Optional) ID user yang request
- `data`: Custom data dalam format JSON

**Response:** `201 Created`
```json
{
  "id": 123,
  "applicationId": 1,
  "requestId": "MFG-REQ-001",
  "title": "Purchase Request - Material A",
  "description": "Purchase Request untuk Material A sebanyak 100 units",
  "templateId": 10,
  "requesterUserId": 5,
  "status": "pending",
  "currentStep": 1,
  "totalSteps": 2,
  "data": {
    "materialName": "Material A",
    "quantity": 100,
    "estimatedPrice": 10000000,
    "urgency": "high"
  },
  "createdAt": "2025-11-05T10:00:00Z",
  "updatedAt": "2025-11-05T10:00:00Z"
}
```

**Status Values:**
- `pending`: Sedang dalam proses approval
- `approved`: Semua required steps sudah approved
- `rejected`: Ada step yang rejected
- `cancelled`: Request dibatalkan oleh requester

### Get All Approval Requests

**Endpoint:** `GET /api/approval`
**Auth:** Required

**Response:** `200 OK`

### Get Approval Request by ID

**Endpoint:** `GET /api/approval/{id}`
**Auth:** Required

**Response:** `200 OK` (includes application, requester, template, and steps)

### Get My Pending Approvals

**Endpoint:** `GET /api/approval/my-approvals`
**Auth:** Required

**Description:** Mendapatkan semua approval yang pending untuk user yang sedang login.

**Response:** `200 OK`
```json
[
  {
    "id": 123,
    "applicationId": 1,
    "requestId": "MFG-REQ-001",
    "title": "Purchase Request - Material A",
    "status": "pending",
    "currentStep": 1,
    "totalSteps": 2,
    "createdAt": "2025-11-05T10:00:00Z"
  },
  ...
]
```

### Get Approvals for Specific User

**Endpoint:** `GET /api/approval/user/{userId}`
**Auth:** Required (Admin)

**Description:** Admin bisa melihat approval untuk user tertentu.

### Approve Step

**Endpoint:** `POST /api/approval/{requestId}/steps/{stepId}/approve`
**Auth:** Required (Assigned Approver)

**Request Body (Optional):**
```json
{
  "comment": "Approved, budget tersedia"
}
```

**Authorization:**
- User harus assigned ke step tersebut (by `approverUserId` atau `approverRole`)
- Step harus dalam status `pending`

**Response:** `200 OK`
```json
{
  "id": 456,
  "requestId": 123,
  "stepNumber": 1,
  "approverRole": "Manager",
  "approverUserId": 5,
  "status": "approved",
  "approvedById": 5,
  "approvedAt": "2025-11-05T10:15:00Z",
  "comment": "Approved, budget tersedia"
}
```

**Side Effects:**
- Approval request status akan diupdate jika semua required steps sudah approved
- Webhook akan dikirim ke aplikasi eksternal

### Reject Step

**Endpoint:** `POST /api/approval/{requestId}/steps/{stepId}/reject`
**Auth:** Required (Assigned Approver)

**Request Body (Optional):**
```json
{
  "comment": "Budget tidak mencukupi, harap revisi"
}
```

**Response:** `200 OK`

**Side Effects:**
- Approval request status langsung menjadi `rejected`
- Webhook akan dikirim ke aplikasi eksternal

### Cancel Approval Request

**Endpoint:** `PUT /api/approval/{id}/cancel`
**Auth:** Required (Requester only)

**Description:** Hanya requester yang bisa cancel approval request.

**Response:** `200 OK`

**Constraints:**
- Cannot cancel if status is already `approved` or `rejected`

### Get Approval Steps

**Endpoint:** `GET /api/approval/{id}/steps`
**Auth:** Required

**Description:** Mendapatkan detail semua steps untuk approval request.

**Response:** `200 OK`
```json
[
  {
    "id": 456,
    "requestId": 123,
    "stepNumber": 1,
    "approverRole": "Manager",
    "approverUserId": 5,
    "assignedApprover": {
      "id": 5,
      "fullName": "PPC Manager",
      "position": "Manager",
      "department": "PPC"
    },
    "status": "approved",
    "approvedById": 5,
    "approvedAt": "2025-11-05T10:15:00Z",
    "comment": "Approved, budget tersedia",
    "required": true,
    "isParallel": false
  },
  {
    "id": 457,
    "requestId": 123,
    "stepNumber": 2,
    "approverRole": "Finance Manager",
    "approverUserId": 10,
    "assignedApprover": {
      "id": 10,
      "fullName": "Bu Dewi",
      "position": "Finance Manager",
      "department": "Finance"
    },
    "status": "pending",
    "required": true,
    "isParallel": false
  }
]
```

---

## 🔗 Webhook Integration

Matrix Authority akan mengirim webhook ke aplikasi eksternal setiap kali ada perubahan status approval.

### Webhook Payload

**HTTP Method:** `POST`
**Content-Type:** `application/json`

**Payload Structure:**
```json
{
  "eventType": "approval_status_update",
  "timestamp": "2025-11-05T10:30:00Z",
  "data": {
    "approvalRequestId": 123,
    "requestId": "MFG-REQ-001",
    "applicationId": 1,
    "status": "approved",
    "title": "Purchase Request - Material A",
    "description": "Purchase Request untuk Material A sebanyak 100 units",
    "currentStep": 2,
    "totalSteps": 2,
    "customData": {
      "materialName": "Material A",
      "quantity": 100,
      "estimatedPrice": 10000000,
      "urgency": "high"
    },
    "steps": [
      {
        "stepNumber": 1,
        "approverRole": "Manager",
        "approverName": "PPC Manager",
        "status": "approved",
        "approvedAt": "2025-11-05T10:15:00Z",
        "comment": "Approved, budget tersedia"
      },
      {
        "stepNumber": 2,
        "approverRole": "Finance Manager",
        "approverName": "Bu Dewi",
        "status": "approved",
        "approvedAt": "2025-11-05T10:30:00Z",
        "comment": "Approved"
      }
    ],
    "createdAt": "2025-11-05T10:00:00Z",
    "updatedAt": "2025-11-05T10:30:00Z"
  }
}
```

### Webhook Events

Webhook dikirim pada event berikut:
- Step approved
- Step rejected
- Request cancelled

### Webhook Response

Aplikasi eksternal harus merespon dengan:
- **Status Code:** `200 OK`
- **Body:** Any (ignored)

### Webhook Retry Logic

Jika webhook gagal (non-200 response atau timeout):
- Log disimpan di `WebhookLogs` table
- No automatic retry (v1.0)
- Admin bisa cek log untuk troubleshooting

---

## ❌ Error Codes

### HTTP Status Codes

| Code | Description |
|------|-------------|
| 200  | Success |
| 201  | Created |
| 400  | Bad Request (validation error) |
| 401  | Unauthorized (not authenticated) |
| 403  | Forbidden (not authorized) |
| 404  | Not Found |
| 500  | Internal Server Error |

### Error Response Format

```json
{
  "error": "User not found"
}
```

### Common Error Messages

**Authentication Errors:**
- `"User not authenticated"` - Missing or invalid JWT token
- `"User account is not active"` - User account disabled

**Authorization Errors:**
- `"Only the requester can cancel this request"` - Trying to cancel someone else's request
- `"This step has already been approved"` - Trying to approve/reject a processed step

**Validation Errors:**
- `"Invalid request ID"` - Missing or invalid requestId parameter
- `"Approval step not found"` - Step ID doesn't exist
- `"Username or email already exists"` - Duplicate user registration

**Business Logic Errors:**
- `"Cannot cancel an approval that is already processed"` - Cannot cancel approved/rejected requests

---

## 📊 Usage Example: Complete Flow

### 1. Register Application (One-time setup)

```bash
curl -X POST http://localhost:5000/api/application \
  -H "Authorization: Bearer ADMIN_JWT_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Manufacturing System",
    "description": "Purchase Request System",
    "webhookUrl": "https://manufacturing.company.com/webhook/approval",
    "isActive": true
  }'
```

### 2. Create Approval Request (from external app)

```bash
curl -X POST http://localhost:5000/api/approval \
  -H "Authorization: Bearer USER_JWT_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "applicationId": 1,
    "requestId": "MFG-REQ-001",
    "title": "Purchase Request - Material A",
    "description": "Need 100 units of Material A",
    "templateId": 10,
    "requesterUserId": 5,
    "data": {
      "materialName": "Material A",
      "quantity": 100,
      "estimatedPrice": 10000000
    }
  }'
```

### 3. Check Status (from external app)

```bash
curl http://localhost:5000/api/approval/123 \
  -H "Authorization: Bearer USER_JWT_TOKEN"
```

### 4. Approve Step (approver)

```bash
curl -X POST http://localhost:5000/api/approval/123/steps/456/approve \
  -H "Authorization: Bearer APPROVER_JWT_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "comment": "Approved, budget available"
  }'
```

### 5. Receive Webhook (external app endpoint)

```javascript
// Express.js
app.post('/webhook/approval', (req, res) => {
    const webhook = req.body;

    if (webhook.data.status === 'approved') {
        // Process approved request
        processRequest(webhook.data.requestId);
    }

    res.status(200).send('OK');
});
```

---

## 🔧 Development Tips

### Testing with Postman

1. Import collection dari `docs/MatrixAuthority.postman_collection.json`
2. Setup environment variables:
   - `base_url`: `http://localhost:5000`
   - `jwt_token`: (get from login endpoint)

### Database Seed

Jalankan seed scripts untuk testing:

```bash
# Base seed (users, apps, sample templates)
mysql -u gspe -p db_matrix < db-seed.sql

# Extended templates (CRM, Finance, PPC, Engineer)
mysql -u gspe -p db_matrix < db-seed-templates.sql
```

---

## 📞 Support

Untuk pertanyaan atau issue:
- Email: support@company.com
- Documentation: [Internal Wiki]
- Source Code: [Internal Git Repository]

---

**Last Updated:** 2025-11-05
**Version:** 1.0.0
