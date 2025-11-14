# Matrix Authority BPM - Complete Implementation Guide

## 🎯 Overview

Sistem BPM (Business Process Management) Oracle Fusion-style yang lengkap dengan:
- **Backend**: ASP.NET Core 8.0 + MySQL/MariaDB
- **Frontend**: Vue 3 + JavaScript + Vuetify
- **Real-time**: SignalR WebSocket
- **Notifications**: Email + In-App + Real-time

## 📋 Table of Contents

1. [System Architecture](#system-architecture)
2. [Backend Setup](#backend-setup)
3. [Frontend Setup](#frontend-setup)
4. [API Documentation](#api-documentation)
5. [Frontend Implementation](#frontend-implementation)
6. [Testing](#testing)
7. [Production Deployment](#production-deployment)

---

## 🏗️ System Architecture

### Database Schema

```
Users (Hierarchical with ManagerId)
├── Roles (CEO, DIRECTOR, MANAGER, etc)
├── ApprovalGroups (EXEC_COMMITTEE, BUDGET_COMMITTEE, etc)
├── TransactionTypes (PURCHASE_REQUISITION, INVOICE_PAYMENT, etc)
└── Notifications

WorkflowRules (Dynamic Rules Engine)
├── Conditions (JSON: field, operator, value)
└── ActionDetails (JSON: type, roleCode, groupCode, userId, levels)

ApprovalRequests
└── ApprovalStepInstances (Audit Trail)
```

### Approval Flow Types

1. **SUPERVISORY**: Approval hierarki manager (N levels up)
2. **ROLE**: Approval by any user dengan role tertentu (parallel)
3. **GROUP**: Approval by any member dari group (parallel)
4. **USER**: Approval by specific user

---

## 🚀 Backend Setup

### Prerequisites

```bash
# Required
- .NET 8.0 SDK
- MySQL 8.0+ or MariaDB 10.5+
- Node.js 18+ (for frontend)
```

### 1. Database Configuration

Edit `backend/MatrixAuthority.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=approval;User Id=root;Password=your_password;"
  },
  "Jwt": {
    "Key": "YourSuperSecretKeyMinimum32CharactersLong!@#$%",
    "Issuer": "MatrixAuthorityBPM",
    "Audience": "MatrixAuthorityBPM"
  },
  "Email": {
    "SmtpHost": "",
    "SmtpPort": 587,
    "SmtpUsername": "",
    "SmtpPassword": "",
    "FromEmail": "noreply@matrix-authority.com",
    "FromName": "Matrix Authority BPM"
  }
}
```

**Note**: Jika `Email:SmtpHost` kosong, sistem akan log email ke console (mock mode).

### 2. Build & Run Backend

```bash
cd backend/MatrixAuthority.API

# Build
dotnet build

# Run (database akan auto-created dan seeded)
dotnet run
```

Output yang diharapkan:
```
🔧 Checking database...
✅ Database is ready!
🌱 Seeding initial data...
✅ Users seeded successfully (12 users)
✅ Roles seeded successfully (11 roles)
✅ Approval Groups seeded successfully (5 groups)
✅ Applications seeded successfully (5 applications)
✅ Transaction Types seeded successfully (9 transaction types)
✅ Approval Templates seeded successfully (3 templates)
✅ Workflow Rules seeded successfully (2 rules)
✅ Approval Requests seeded successfully (5 requests)
✅ Initial data seeded successfully!
🚀 Matrix Authority BPM is ready!
📝 Default login - Username: admin, Password: admin123
```

Backend akan running di: `http://localhost:5177`
Swagger UI: `http://localhost:5177/swagger`
SignalR Hub: `ws://localhost:5177/hubs/notifications`

### 3. Test Default Users

| Username | Password | Role | Department |
|----------|----------|------|------------|
| admin | admin123 | Admin | IT |
| ceo | password123 | CEO | Executive |
| fin_director | password123 | Finance Director | Finance |
| fin_manager | password123 | Finance Manager | Finance |
| it_director | password123 | IT Director | IT |
| ops_staff | password123 | Operations Staff | Operations |

---

## 💻 Frontend Setup

### 1. Initialize Vue 3 + Vuetify Project

```bash
# Create Vue 3 project
npm create vue@latest frontend-bpm

# Options:
# ✔ Project name: frontend-bpm
# ✔ Add TypeScript? No
# ✔ Add JSX Support? No
# ✔ Add Vue Router? Yes
# ✔ Add Pinia (state management)? Yes
# ✔ Add Vitest for Unit Testing? No
# ✔ Add an End-to-End Testing Solution? No
# ✔ Add ESLint for code quality? Yes

cd frontend-bpm
npm install

# Install Vuetify 3
npm install vuetify@^3.0.0
npm install @mdi/font

# Install additional dependencies
npm install axios @microsoft/signalr chart.js vue-chartjs date-fns
```

### 2. Project Structure

```
frontend-bpm/
├── src/
│   ├── assets/
│   ├── components/
│   │   ├── layout/
│   │   │   ├── AppBar.vue
│   │   │   ├── NavigationDrawer.vue
│   │   │   └── NotificationBell.vue
│   │   ├── dashboard/
│   │   │   ├── StatisticsCard.vue
│   │   │   └── ApprovalChart.vue
│   │   ├── tasks/
│   │   │   ├── TaskCard.vue
│   │   │   └── ApprovalDialog.vue
│   │   └── admin/
│   │       ├── UserManagement.vue
│   │       ├── RoleManagement.vue
│   │       └── RuleManagement.vue
│   ├── views/
│   │   ├── Login.vue
│   │   ├── Dashboard.vue
│   │   ├── MyTasks.vue
│   │   ├── MyRequests.vue
│   │   └── admin/
│   │       ├── Users.vue
│   │       ├── Roles.vue
│   │       ├── Groups.vue
│   │       └── WorkflowRules.vue
│   ├── stores/
│   │   ├── auth.js
│   │   ├── notification.js
│   │   └── tasks.js
│   ├── services/
│   │   ├── api.js
│   │   ├── authService.js
│   │   ├── taskService.js
│   │   ├── notificationService.js
│   │   └── websocketService.js
│   ├── router/
│   │   └── index.js
│   ├── plugins/
│   │   └── vuetify.js
│   ├── App.vue
│   └── main.js
├── .env
└── package.json
```

---

## 📡 API Documentation

### Authentication

#### POST /api/User/login
```javascript
// Request
{
  "username": "admin",
  "password": "admin123"
}

// Response
{
  "success": true,
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "user": {
      "id": 1,
      "username": "admin",
      "email": "admin@matrix-authority.com",
      "fullName": "System Administrator",
      "position": "System Administrator",
      "department": "IT"
    }
  }
}
```

### BPM Workflow

#### POST /api/Bpm/start-workflow
Start new approval workflow (dynamic rule-based).

```javascript
// Request
{
  "applicationId": 1,
  "transactionType": "PURCHASE_REQUISITION",
  "transactionId": "PO-2025-100",
  "requesterUserId": 10,
  "payload": {
    "amount": 15000,
    "department": "IT",
    "vendor": "Tech Supply Co",
    "items": "10 Laptops"
  }
}

// Response
{
  "id": 10,
  "applicationId": 1,
  "requestId": "PO-2025-100",
  "title": "PURCHASE_REQUISITION - PO-2025-100",
  "status": "pending",
  "currentStep": 1,
  "totalSteps": 2,
  "createdAt": "2025-01-15T10:00:00Z"
}
```

#### POST /api/Bpm/submit-decision/{stepId}
Submit approval decision.

```javascript
// Request
{
  "userId": 5,
  "action": "APPROVE",  // or "REJECT"
  "comment": "Approved. Budget allocated."
}

// Response
{
  "id": 15,
  "requestId": 10,
  "stepNumber": 1,
  "status": "approved",
  "approvedById": 5,
  "comment": "Approved. Budget allocated.",
  "approvedAt": "2025-01-15T11:00:00Z"
}
```

### Tasks

#### GET /api/Task/my-tasks?userId={userId}
Get all pending tasks for user (based on direct assignment, role, or group).

```javascript
// Response
{
  "success": true,
  "data": [
    {
      "id": 15,
      "requestId": 10,
      "stepNumber": 1,
      "approverRole": "FINANCE_DIRECTOR",
      "status": "pending",
      "request": {
        "title": "Office Equipment Purchase",
        "description": "Purchase of 10 laptops",
        "requester": {
          "fullName": "Kevin Taylor"
        }
      }
    }
  ]
}
```

### Notifications

#### GET /api/Notification/user/{userId}/unread
```javascript
// Response
{
  "success": true,
  "data": [
    {
      "id": 5,
      "userId": 3,
      "title": "New Approval Task",
      "message": "You have a new approval task for Office Equipment Purchase",
      "type": "task_assigned",
      "isRead": false,
      "createdAt": "2025-01-15T10:00:00Z"
    }
  ]
}
```

#### POST /api/Notification/user/{userId}/read-all
Mark all notifications as read.

### WebSocket (SignalR)

#### Connect
```javascript
const connection = new signalR.HubConnectionBuilder()
  .withUrl("http://localhost:5177/hubs/notifications?userId=5")
  .build();

await connection.start();
```

#### Subscribe to Events
```javascript
connection.on("ReceiveNotification", (notification) => {
  console.log("New notification:", notification);
  // Update UI
});
```

---

## 🎨 Frontend Implementation

Due to the comprehensive nature of this implementation, I'll provide complete working code for all major components.

### Setup Files

Continue with Part 2 for complete frontend implementation...

