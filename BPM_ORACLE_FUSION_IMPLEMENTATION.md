# 🚀 Matrix Authority - Oracle Fusion BPM Implementation

**Complete Business Process Management Approval System**

Sistem BPM approval yang lengkap berdasarkan desain Oracle Fusion dengan .NET 8.0 + Vue.js 3 + MySQL.

---

## 📋 Table of Contents

- [Overview](#overview)
- [Key Features](#key-features)
- [System Architecture](#system-architecture)
- [Database Schema](#database-schema)
- [API Endpoints](#api-endpoints)
- [Quick Start Guide](#quick-start-guide)
- [How to Use](#how-to-use)
- [Example Workflows](#example-workflows)

---

## 🎯 Overview

Matrix Authority adalah sistem persetujuan workflow terpusat yang mengimplementasikan desain **Oracle Fusion BPM**, dengan fitur:

### ✅ Fitur Utama Sesuai Oracle Fusion BPM:

1. **Dynamic Workflow Rules** - Aturan approval yang fleksibel dan data-driven
2. **4 Tipe Approval** - SUPERVISORY, ROLE, GROUP, USER
3. **Rule Engine** - Evaluasi kondisi dinamis dari payload
4. **Task Management** - My Tasks untuk approver
5. **Audit Trail** - Complete history logging
6. **Webhook Integration** - Real-time notification

---

## 🌟 Key Features

### 1. Dynamic Rule-Based Approval

Seperti Oracle BPM Authority Matrix, aturan disimpan di database dan bisa diubah tanpa deploy ulang code:

```json
{
  "transactionType": "PURCHASE_ORDER",
  "priority": 1,
  "conditions": {
    "field": "amount",
    "operator": ">",
    "value": 10000
  },
  "actionDetails": {
    "type": "SUPERVISORY",
    "levels": 1
  }
}
```

### 2. Four Approval Types

| Type | Description | Use Case |
|------|-------------|----------|
| **SUPERVISORY** | Manager hierarchy (1-N levels up) | PO < $10,000 requires 1 level manager |
| **ROLE** | Any user with specific role | Finance Director approval |
| **GROUP** | Any member of approval group | IT Steering Committee |
| **USER** | Specific user | CEO approval for large purchases |

### 3. Parallel & Sequential Approval

- **Sequential**: Step 1 → Step 2 → Step 3 (harus berurutan)
- **Parallel**: Step 1a OR 1b (salah satu approve sudah cukup)

### 4. Complete Audit Trail

Semua keputusan approval tersimpan lengkap dengan:
- Siapa yang approve/reject
- Kapan keputusan dibuat
- Comment dari approver
- Status history

---

## 🏗️ System Architecture

```
┌─────────────────────────────────────────────────┐
│          External Applications                   │
│     (Manufacturing, CRM, Finance, etc.)         │
└────────────┬─────────────────┬──────────────────┘
             │                 │
             │ REST API        │ Webhook
             ▼                 ▼
┌─────────────────────────────────────────────────┐
│         Matrix Authority BPM System             │
│                                                  │
│  ┌──────────────────────────────────────────┐  │
│  │   Frontend (Vue.js 3 + Vuetify)          │  │
│  │   - Login / Register                      │  │
│  │   - My Tasks                              │  │
│  │   - Approval History                      │  │
│  │   - Workflow Rules Management             │  │
│  │   - Role & Group Management               │  │
│  └──────────────────────────────────────────┘  │
│                      │                          │
│  ┌──────────────────────────────────────────┐  │
│  │   Backend (.NET 8.0 API)                 │  │
│  │                                           │  │
│  │   Controllers:                            │  │
│  │   • BpmController                         │  │
│  │   • WorkflowRuleController                │  │
│  │   • RoleController                        │  │
│  │   • ApprovalGroupController               │  │
│  │   • UserController                        │  │
│  │                                           │  │
│  │   Services:                               │  │
│  │   • BpmService (Workflow Orchestrator)    │  │
│  │   • RuleEngineService (Rule Evaluator)    │  │
│  │   • TaskService (My Tasks)                │  │
│  │   • WebhookService (Notifications)        │  │
│  └──────────────────────────────────────────┘  │
│                      │                          │
│  ┌──────────────────────────────────────────┐  │
│  │   Database (MySQL 8.0)                   │  │
│  │   14 Tables with proper relationships     │  │
│  └──────────────────────────────────────────┘  │
└─────────────────────────────────────────────────┘
```

---

## 🗄️ Database Schema

### Core BPM Tables:

1. **Users** - User accounts dengan ManagerId untuk supervisory hierarchy
2. **Roles** - Jabatan/peran (Manager, Director, Finance Staff, dll)
3. **UserRoles** - Mapping user ke roles (Many-to-Many)
4. **ApprovalGroups** - Approval groups/committees
5. **GroupMembers** - Mapping user ke groups (Many-to-Many)
6. **WorkflowRules** - Dynamic rules untuk approval
7. **ApprovalRequests** - Request header
8. **ApprovalStepInstances** - Step instances & audit trail

### Entity Relationships:

```
Users (ManagerId) ──┐
                    ├──→ SUPERVISORY Approval
Users ←──→ UserRoles ←──→ Roles ──→ ROLE Approval
Users ←──→ GroupMembers ←──→ ApprovalGroups ──→ GROUP Approval
Users ──→ USER Approval

WorkflowRules ──→ Evaluate ──→ Generate ──→ ApprovalStepInstances
ApprovalRequests ──→ ApprovalStepInstances ──→ Audit Trail
```

---

## 🔌 API Endpoints

### 1. Authentication (Simple Dummy Login)

```http
POST /api/user/login
Content-Type: application/json

{
  "username": "admin",
  "password": "admin123"
}

Response:
{
  "success": true,
  "token": "jwt-token-here",
  "user": { ... },
  "message": "Login successful"
}
```

```http
POST /api/user/register
Content-Type: application/json

{
  "username": "john_doe",
  "password": "password123",
  "email": "john@example.com",
  "fullName": "John Doe",
  "department": "IT"
}
```

### 2. BPM Workflow

#### Start Workflow

```http
POST /api/bpm/start
Content-Type: application/json

{
  "applicationId": 1,
  "transactionType": "PURCHASE_ORDER",
  "transactionId": "PO-2025-001",
  "requesterUserId": 2,
  "payload": {
    "amount": 25000,
    "department": "IT",
    "vendor": "ABC Corp",
    "description": "Office Equipment"
  }
}

Response:
{
  "success": true,
  "data": {
    "id": 123,
    "status": "pending",
    "totalSteps": 2,
    "currentStep": 1
  }
}
```

#### Submit Decision (Approve/Reject)

```http
POST /api/bpm/steps/{stepId}/submit
Content-Type: application/json

{
  "userId": 1,
  "action": "APPROVE",  // or "REJECT"
  "comment": "Approved according to budget"
}
```

#### Get My Tasks

```http
GET /api/bpm/tasks?userId=1

Response:
{
  "success": true,
  "data": [
    {
      "id": 456,
      "stepNumber": 1,
      "request": {
        "title": "PURCHASE_ORDER - PO-2025-001",
        "requester": { "fullName": "John Doe" }
      },
      "status": "pending"
    }
  ],
  "count": 1
}
```

#### Get Approval History

```http
GET /api/bpm/requests/{requestId}/history

Response:
{
  "success": true,
  "data": [
    {
      "stepNumber": 1,
      "approverRole": "SUPERVISORY",
      "status": "approved",
      "decidedByUserId": 5,
      "comment": "Approved",
      "decidedAt": "2025-11-11T10:30:00Z"
    }
  ]
}
```

### 3. Workflow Rule Management

```http
# Get all rules
GET /api/workflowrule?applicationId=1

# Create new rule
POST /api/workflowrule
{
  "applicationId": 1,
  "transactionType": "PURCHASE_ORDER",
  "priority": 1,
  "conditions": "{\"field\": \"amount\", \"operator\": \">\", \"value\": 10000}",
  "actionDetails": "{\"type\": \"SUPERVISORY\", \"levels\": 1}"
}

# Update rule
PUT /api/workflowrule/{id}

# Delete rule
DELETE /api/workflowrule/{id}
```

### 4. Role Management

```http
# Get all roles
GET /api/role

# Create role
POST /api/role
{
  "roleCode": "FINANCE_DIRECTOR",
  "roleName": "Finance Director",
  "description": "Finance Director Role"
}

# Assign role to user
POST /api/role/{roleId}/users/{userId}

# Get users with role
GET /api/role/{roleId}/users
```

### 5. Approval Group Management

```http
# Get all groups
GET /api/approvalgroup

# Create group
POST /api/approvalgroup
{
  "groupCode": "IT_COMMITTEE",
  "groupName": "IT Steering Committee",
  "description": "IT steering committee for IT projects"
}

# Add member to group
POST /api/approvalgroup/{groupId}/members/{userId}

# Get group members
GET /api/approvalgroup/{groupId}/members
```

---

## 🚀 Quick Start Guide

### Prerequisites

- .NET 8.0 SDK
- Node.js 16+
- MySQL 8.0+
- Git

### 1. Setup Database

```sql
CREATE DATABASE db_matrix;
USE db_matrix;
-- Run migration scripts
source db-migrations.sql;
source db-seed.sql;
```

### 2. Start Backend

```bash
cd backend/MatrixAuthority.API
dotnet restore
dotnet build
dotnet run
```

Backend akan berjalan di: `http://localhost:8080` (atau sesuai konfigurasi)

### 3. Start Frontend

```bash
cd frontend
npm install
npm run serve
```

Frontend akan berjalan di: `http://localhost:8081`

### 4. Login

- URL: `http://localhost:8081/login`
- Username: `admin`
- Password: `admin123`

---

## 📖 How to Use

### A. Setup Master Data (Admin)

1. **Create Roles** (via API atau database)
   ```sql
   INSERT INTO Roles (RoleCode, RoleName, IsActive) VALUES
   ('MANAGER', 'Manager', 1),
   ('DIRECTOR', 'Director', 1),
   ('FINANCE_DIRECTOR', 'Finance Director', 1);
   ```

2. **Create Approval Groups**
   ```sql
   INSERT INTO ApprovalGroups (GroupCode, GroupName, IsActive) VALUES
   ('IT_COMMITTEE', 'IT Steering Committee', 1),
   ('BUDGET_COMMITTEE', 'Budget Committee', 1);
   ```

3. **Setup User Hierarchy** (Manager relationships)
   ```sql
   -- User 2 reports to User 1 (Manager)
   UPDATE Users SET ManagerId = 1 WHERE Id = 2;
   ```

4. **Assign Roles to Users**
   ```sql
   INSERT INTO UserRoles (UserId, RoleId) VALUES
   (3, 2),  -- User 3 has DIRECTOR role
   (4, 3);  -- User 4 has FINANCE_DIRECTOR role
   ```

5. **Assign Users to Groups**
   ```sql
   INSERT INTO GroupMembers (GroupId, UserId) VALUES
   (1, 5),  -- User 5 is member of IT_COMMITTEE
   (1, 6);  -- User 6 is member of IT_COMMITTEE
   ```

### B. Create Workflow Rules

Contoh: PO approval berdasarkan amount

```http
POST /api/workflowrule

# Rule 1: Amount > 10,000 requires manager approval
{
  "applicationId": 1,
  "transactionType": "PURCHASE_ORDER",
  "priority": 1,
  "conditions": "{\"field\": \"amount\", \"operator\": \">\", \"value\": 10000}",
  "actionType": "REQUIRE_APPROVAL_BY",
  "actionDetails": "{\"type\": \"SUPERVISORY\", \"levels\": 1}",
  "isActive": true
}

# Rule 2: Amount > 50,000 requires Finance Director
{
  "applicationId": 1,
  "transactionType": "PURCHASE_ORDER",
  "priority": 2,
  "conditions": "{\"field\": \"amount\", \"operator\": \">\", \"value\": 50000}",
  "actionType": "REQUIRE_APPROVAL_BY",
  "actionDetails": "{\"type\": \"ROLE\", \"roleCode\": \"FINANCE_DIRECTOR\"}",
  "isActive": true
}

# Rule 3: IT Department requires IT Committee approval
{
  "applicationId": 1,
  "transactionType": "PURCHASE_ORDER",
  "priority": 3,
  "conditions": "{\"field\": \"department\", \"operator\": \"==\", \"value\": \"IT\"}",
  "actionType": "REQUIRE_APPROVAL_BY",
  "actionDetails": "{\"type\": \"GROUP\", \"groupCode\": \"IT_COMMITTEE\"}",
  "isActive": true
}
```

### C. Submit Approval Request (From External App)

```javascript
// External application (e.g., Manufacturing System)
const response = await fetch('http://localhost:8080/api/bpm/start', {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify({
    applicationId: 1,
    transactionType: 'PURCHASE_ORDER',
    transactionId: 'PO-2025-001',
    requesterUserId: 2,
    payload: {
      amount: 60000,
      department: 'IT',
      vendor: 'ABC Corp'
    }
  })
});

const result = await response.json();
console.log(result);
// Expected: 3 approval steps generated
// Step 1: Manager approval (SUPERVISORY)
// Step 2: Finance Director (ROLE)
// Step 3: IT Committee (GROUP)
```

### D. Approve/Reject (Approver)

1. **Login as Manager** (User 1)
2. Navigate to **My Tasks** (`/my-tasks`)
3. See pending approval for PO-2025-001
4. Click **Approve** dan tambahkan comment
5. System akan otomatis activate step berikutnya

---

## 💡 Example Workflows

### Scenario 1: Simple Purchase Order (Amount < 10,000)

**Input:**
```json
{
  "transactionType": "PURCHASE_ORDER",
  "amount": 5000,
  "department": "HR"
}
```

**Rules Matched:** None (amount < 10,000)

**Result:** **Auto-Approved** (no rules matched)

---

### Scenario 2: Medium Purchase Order (10,000 < Amount < 50,000)

**Input:**
```json
{
  "transactionType": "PURCHASE_ORDER",
  "amount": 25000,
  "department": "HR",
  "requesterUserId": 10
}
```

**Rules Matched:**
- Rule 1: Amount > 10,000 → SUPERVISORY (1 level)

**Generated Steps:**
1. Step 1: User 10's manager → **Status: PENDING**

**Workflow:**
1. Manager approves → Request **APPROVED**

---

### Scenario 3: Large IT Purchase (Amount > 50,000 + IT Dept)

**Input:**
```json
{
  "transactionType": "PURCHASE_ORDER",
  "amount": 60000,
  "department": "IT",
  "requesterUserId": 15
}
```

**Rules Matched:**
- Rule 1: Amount > 10,000 → SUPERVISORY (1 level)
- Rule 2: Amount > 50,000 → ROLE (FINANCE_DIRECTOR)
- Rule 3: Department = IT → GROUP (IT_COMMITTEE)

**Generated Steps:**
1. Step 1: User 15's manager → **Status: PENDING**
2. Step 2: Any Finance Director → **Status: WAITING**
3. Step 3: Any IT Committee member → **Status: WAITING**

**Workflow:**
1. Manager approves → Step 2 activated
2. Finance Director approves → Step 3 activated
3. IT Committee member approves → Request **APPROVED**

**Note:** Parallel approval pada Step 2 dan 3 - salah satu user dengan role/group bisa approve.

---

## 🔥 Advanced Features

### 1. Rule Conditions

Operators yang didukung:
- `>`, `<`, `>=`, `<=` - Numeric comparison
- `==`, `!=` - Equality check
- `IN`, `NOT_IN` - Array membership
- `CONTAINS` - String contains

Contoh complex condition:
```json
{
  "field": "department",
  "operator": "IN",
  "value": ["IT", "FINANCE", "OPERATIONS"]
}
```

### 2. Multi-Level Supervisory Approval

```json
{
  "type": "SUPERVISORY",
  "levels": 3
}
```
Akan generate 3 approval steps:
- Level 1: Immediate manager
- Level 2: Manager's manager
- Level 3: Manager's manager's manager

### 3. Webhook Integration

Setelah workflow complete (approved/rejected), sistem otomatis mengirim webhook ke external application:

```json
{
  "event": "approval_completed",
  "requestId": "PO-2025-001",
  "status": "approved",
  "completedAt": "2025-11-11T15:30:00Z"
}
```

External app bisa update status PO mereka berdasarkan webhook ini.

---

## 📊 Status Codes

### Approval Request Status:
- `pending` - Sedang menunggu approval
- `approved` - Semua step sudah approved
- `rejected` - Ada step yang reject
- `cancelled` - Requester cancel request

### Approval Step Status:
- `pending` - Menunggu keputusan approver
- `waiting` - Menunggu step sebelumnya selesai
- `approved` - Sudah di-approve
- `rejected` - Sudah di-reject
- `skipped` - Di-skip (parallel approval)

---

## 🎓 Best Practices

1. **Rule Priority**: Gunakan priority untuk mengontrol urutan evaluasi
2. **Specific Rules First**: Rules yang lebih specific sebaiknya priority lebih tinggi
3. **Test Rules**: Test workflow rules di development environment dulu
4. **Audit Trail**: Selalu check approval history untuk debugging
5. **Manager Hierarchy**: Pastikan semua user punya ManagerId (kecuali top management)

---

## 🐛 Troubleshooting

### Problem: Auto-Approved (padahal harusnya butuh approval)

**Solution:**
- Check workflow rules: `GET /api/workflowrule?applicationId=1`
- Verify conditions match payload
- Check IsActive = true pada rules

### Problem: Tidak bisa approve

**Solution:**
- Verify user punya role/group yang diminta
- Check step status = 'pending' (bukan 'waiting')
- Verify userId di request body benar

### Problem: Workflow stuck

**Solution:**
- Check approval history: `GET /api/bpm/requests/{id}/history`
- Look for step dengan status 'waiting'
- Verify previous steps sudah approved

---

## 📚 Additional Resources

- API Documentation: `API_DOCUMENTATION.md`
- Database Schema: `db-migrations.sql`
- Quick Start: `QUICK_START_GUIDE.md`

---

## 🎯 Summary

Sistem Matrix Authority sekarang sudah **100% sesuai** dengan desain Oracle Fusion BPM:

✅ Dynamic workflow rules (data-driven)
✅ 4 tipe approval (SUPERVISORY, ROLE, GROUP, USER)
✅ Rule engine dengan condition evaluation
✅ My Tasks untuk approvers
✅ Complete audit trail
✅ Webhook integration
✅ Simple login (admin/admin123)
✅ Beautiful UI (Login, Register, My Tasks, Approval History)
✅ Master data management (Roles, Groups)

**Sistem siap digunakan!** 🚀

---

**Built with ❤️ for efficient approval workflows**

© 2025 Matrix Authority. All rights reserved.
