# 🚀 Matrix Authority BPM System - Complete Documentation

## Overview
Sistem BPM (Business Process Management) Approval yang mirip dengan **Oracle Fusion BPM**, dibangun dengan .NET 8.0 + Vue.js + Vuetify.

---

## 📋 Fitur Lengkap

### ✅ Yang Sudah Diimplementasikan:

1. **Dynamic Workflow Rules** (WorkflowRule)
   - Kondisi dinamis dalam JSON
   - Operator: >, <, >=, <=, ==, !=, IN, NOT_IN, CONTAINS
   - Priority-based rule evaluation

2. **4 Tipe Approval** (Sesuai artikel):
   - **SUPERVISORY**: Approval by manager hierarchy (1-N levels)
   - **ROLE**: Approval by anyone with specific role
   - **GROUP**: Approval by any member of approval group
   - **USER**: Approval by specific user

3. **Rule Engine Service**
   - Evaluasi kondisi dinamis dari payload
   - Generate approval steps based on matched rules
   - Support parallel dan sequential approval

4. **BPM Service**
   - Start workflow dengan rule evaluation
   - Submit decision (Approve/Reject)
   - Handle parallel approvals
   - Auto-complete workflow

5. **Task Service**
   - My Tasks untuk setiap user
   - Support direct, role-based, dan group-based assignment

6. **Frontend UI**
   - My Tasks View (daftar approval pending)
   - Approval History View (audit trail)
   - Real-time approve/reject actions

---

## 🗄️ Database Schema

### New Tables:

```sql
-- Workflow Rules (Dynamic conditions)
WorkflowRules
  - Id
  - ApplicationId
  - TransactionType (PURCHASE_REQUISITION, INVOICE_PAYMENT, etc)
  - Priority
  - Conditions (JSON)
  - ActionType
  - ActionDetails (JSON)
  - IsActive

-- Roles
Roles
  - Id
  - RoleCode
  - RoleName
  - IsActive

-- User-Role Mapping
UserRoles
  - Id
  - UserId
  - RoleId

-- Approval Groups
ApprovalGroups
  - Id
  - GroupCode
  - GroupName
  - IsActive

-- Group Members
GroupMembers
  - Id
  - GroupId
  - UserId

-- Users (Extended)
Users
  - ManagerId (for supervisory hierarchy)
```

---

## 🔧 API Endpoints

### BPM Controller (`/api/bpm`)

#### 1. Start Workflow
```http
POST /api/bpm/start
Content-Type: application/json

{
  "applicationId": 1,
  "transactionType": "PURCHASE_REQUISITION",
  "transactionId": "PO-2024-001",
  "requesterUserId": 1,
  "payload": {
    "amount": 25000,
    "department": "IT",
    "vendor": "ABC Corp"
  }
}
```

#### 2. Submit Decision (Approve/Reject)
```http
POST /api/bpm/steps/{stepId}/submit
Content-Type: application/json

{
  "userId": 1,
  "action": "APPROVE",
  "comment": "Approved according to budget"
}
```

#### 3. Get My Tasks
```http
GET /api/bpm/tasks?userId=1
```

#### 4. Get Approval History
```http
GET /api/bpm/requests/{requestId}/history
```

#### 5. Cancel Request
```http
POST /api/bpm/requests/{requestId}/cancel
Content-Type: application/json

{
  "userId": 1
}
```

### Workflow Rule Controller (`/api/workflowrule`)

```http
GET    /api/workflowrule                    # Get all rules
GET    /api/workflowrule/{id}               # Get rule by ID
POST   /api/workflowrule                    # Create rule
PUT    /api/workflowrule/{id}               # Update rule
DELETE /api/workflowrule/{id}               # Delete rule
```

---

## 📝 Example Use Case

### Scenario: Purchase Order Approval

**Rule Setup:**

```json
// Rule 1: Amount > 10000 requires manager approval
{
  "applicationId": 1,
  "transactionType": "PURCHASE_ORDER",
  "priority": 1,
  "conditions": "{\"field\": \"amount\", \"operator\": \">\", \"value\": 10000}",
  "actionDetails": "{\"type\": \"SUPERVISORY\", \"levels\": 1}"
}

// Rule 2: Amount > 50000 requires Finance Director
{
  "applicationId": 1,
  "transactionType": "PURCHASE_ORDER",
  "priority": 2,
  "conditions": "{\"field\": \"amount\", \"operator\": \">\", \"value\": 50000}",
  "actionDetails": "{\"type\": \"ROLE\", \"roleCode\": \"FINANCE_DIRECTOR\"}"
}
```

**Flow:**

1. User submit PO senilai $60,000
2. System evaluate rules:
   - Rule 1 matched → Assign to manager
   - Rule 2 matched → Assign to Finance Director
3. Generate 2 approval steps (sequential)
4. Manager approve → Next step activated
5. Finance Director approve → PO approved

---

## 🎨 Frontend Routes

Add ke `router/index.js`:

```javascript
{
  path: '/my-tasks',
  name: 'MyTasks',
  component: () => import('@/views/MyTasksView.vue')
},
{
  path: '/approval-history',
  name: 'ApprovalHistory',
  component: () => import('@/views/ApprovalHistoryView.vue')
}
```

---

## 🚦 How to Run

### 1. Backend

```bash
cd backend/MatrixAuthority.API
dotnet run
```

Backend running at: **http://localhost:8080**

### 2. Frontend

```bash
cd frontend
npm run serve  # development
# atau
npm run build  # production
npx serve -s dist -l 3000
```

Frontend running at: **http://localhost:3000** atau **http://localhost:8081**

---

## 📊 Testing the System

### 1. Setup Master Data

**Create Roles:**
```sql
INSERT INTO Roles (RoleCode, RoleName, IsActive) VALUES
('MANAGER', 'Manager', 1),
('DIRECTOR', 'Director', 1),
('FINANCE_DIRECTOR', 'Finance Director', 1);
```

**Create Groups:**
```sql
INSERT INTO ApprovalGroups (GroupCode, GroupName, IsActive) VALUES
('IT_COMMITTEE', 'IT Steering Committee', 1),
('BUDGET_COMMITTEE', 'Budget Committee', 1);
```

**Assign Users:**
```sql
-- User 1 is manager of User 2
UPDATE Users SET ManagerId = 1 WHERE Id = 2;

-- User 3 has role DIRECTOR
INSERT INTO UserRoles (UserId, RoleId) VALUES (3, 2);

-- User 4 is member of IT_COMMITTEE
INSERT INTO GroupMembers (GroupId, UserId) VALUES (1, 4);
```

### 2. Create Workflow Rules

Via API atau insert manual:

```sql
INSERT INTO WorkflowRules (ApplicationId, TransactionType, Priority, Conditions, ActionType, ActionDetails, IsActive) VALUES
(1, 'PURCHASE_ORDER', 1,
 '{"field": "amount", "operator": ">", "value": 10000}',
 'REQUIRE_APPROVAL_BY',
 '{"type": "SUPERVISORY", "levels": 1}',
 1);
```

### 3. Start Workflow

```javascript
// From frontend or Postman
axios.post('http://localhost:8080/api/bpm/start', {
  applicationId: 1,
  transactionType: 'PURCHASE_ORDER',
  transactionId: 'PO-2024-001',
  requesterUserId: 2,
  payload: {
    amount: 25000,
    department: 'IT'
  }
})
```

### 4. View My Tasks

Login sebagai manager (User 1), buka `/my-tasks`

### 5. Approve/Reject

Click tombol Approve/Reject di My Tasks

---

## 🔮 Future Enhancements (Not Yet Implemented)

1. **Frontend Admin UI** untuk manage:
   - Workflow Rules (CRUD)
   - Roles & Groups
   - User assignments

2. **Notifications**:
   - Email notification
   - In-app notification
   - WebSocket real-time updates

3. **Advanced Features**:
   - SLA (Service Level Agreement) tracking
   - Escalation rules
   - Delegation (delegate approval ke user lain)
   - Bulk approval

4. **Reporting**:
   - Dashboard statistics
   - Approval metrics
   - Performance reports

---

## 📚 Key Concepts

### 1. Rule Evaluation
Mirip dengan Oracle BPM Authority Matrix:
- Rules disimpan di database (bukan hardcoded)
- Evaluated by priority
- Dynamic conditions

### 2. Approval Types

| Type | Description | Use Case |
|------|-------------|----------|
| SUPERVISORY | Manager hierarchy | PO < $10k |
| ROLE | Any user with role | Finance approval |
| GROUP | Any group member | Committee decision |
| USER | Specific user | CEO approval |

### 3. Parallel vs Sequential

- **Sequential**: Step 1 → Step 2 → Step 3
- **Parallel**: Step 1a AND 1b dapat approve bersamaan (any one)

---

## 🐛 Troubleshooting

### Build Errors
```bash
dotnet clean
dotnet restore
dotnet build
```

### Database Not Created
```bash
# Manual create database
mysql -u gspe -p
CREATE DATABASE db_matrix;

# Or let EF create it
dotnet ef database update
```

### Frontend API Errors
Check CORS configuration di `Startup.cs`:
```csharp
app.UseCors("AllowAll");
```

---

## 👨‍💻 Code Structure

```
backend/
├── Models/
│   ├── WorkflowRule.cs
│   ├── Role.cs
│   ├── ApprovalGroup.cs
│   └── DTOs/
├── Services/
│   ├── RuleEngineService.cs
│   ├── BpmService.cs
│   └── TaskService.cs
├── Controllers/
│   ├── BpmController.cs
│   └── WorkflowRuleController.cs
└── Data/
    └── ApplicationDbContext.cs

frontend/
└── src/
    └── views/
        ├── MyTasksView.vue
        └── ApprovalHistoryView.vue
```

---

## ✅ Success Criteria

System berhasil jika:
1. ✅ User bisa submit workflow request
2. ✅ Rule engine evaluate conditions dengan benar
3. ✅ Approval steps ter-generate sesuai rules
4. ✅ User bisa lihat My Tasks
5. ✅ User bisa approve/reject
6. ✅ Workflow complete otomatis setelah semua step approved
7. ✅ Audit trail tersimpan di database

---

**Created by: Claude**
**Date: 2025-11-07**
**Stack: .NET 8.0 + Vue.js 3 + Vuetify 3 + MySQL**
