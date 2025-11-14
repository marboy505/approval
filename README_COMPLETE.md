# 🔐 Matrix Authority System - Complete Documentation

**Centralized Approval Workflow Management System**

Matrix Authority adalah sistem approval workflow terpusat yang memungkinkan multiple aplikasi (CRM, Finance, Manufacturing, dll) menggunakan sistem approval yang unified dan terstandarisasi.

---

## 📋 Table of Contents

- [Features](#-features)
- [Architecture](#-architecture)
- [Quick Start](#-quick-start)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [Configuration](#-configuration)
- [Usage](#-usage)
- [Integration](#-integration)
- [API Documentation](#-api-documentation)
- [Deployment](#-deployment)
- [Troubleshooting](#-troubleshooting)

---

## ✨ Features

### Core Features
- ✅ **Multi-step Approval Workflows** - Sequential dan parallel approval
- ✅ **Reusable Templates** - Template-based workflow configuration
- ✅ **Webhook Integration** - Real-time notification ke aplikasi eksternal
- ✅ **JWT Authentication** - Secure authentication dengan JWT tokens
- ✅ **Role-based Authorization** - Permission checking untuk approve/reject
- ✅ **Audit Trail** - Complete logging untuk semua approval actions
- ✅ **RESTful API** - Clean API design untuk easy integration

### BPM Advanced Features
- ✅ **Dynamic Rule Engine** - Workflow rules untuk approval logic otomatis
- ✅ **Four Approval Types** - SUPERVISORY, ROLE, GROUP, USER approval
- ✅ **Parallel Approval** - Multiple approvers pada step yang sama
- ✅ **Flexible Data Storage** - JSON field untuk custom approval data
- ✅ **Dynamic Step Assignment** - Assign by role atau specific user
- ✅ **Real-time Status Updates** - Webhook callback untuk status changes
- ✅ **Multi-Application Support** - Single system untuk multiple apps

### Built-in Templates

Template approval yang sudah tersedia:

**CRM & Estimator:**
- TOP (Terms of Payment) Approval
- Margin Approval
- Quotation Value Approval
- BPO (Blanket Purchase Order)
- PO (Purchase Order)
- DJO (Delivery Job Order)

**Finance:**
- Bank Transfer Approval (Parallel: Bu Dewi & Bu Melvin)
- Buffer Journal/HPP Approval
- Invoice Date Change Approval

**PPC:**
- Purchase Request (PR) Approval

**Engineer:**
- BOM List Approval
- BOQ (Bill of Quantity) Quotation Approval

---

## 🏗️ Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    External Applications                     │
│  (Manufacturing, CRM, Finance, PPC, Engineer, etc.)         │
└────────────────────┬─────────────────────┬──────────────────┘
                     │                     │
                     │ REST API            │ Webhook
                     │ (Create Request)    │ (Status Update)
                     ▼                     ▼
┌─────────────────────────────────────────────────────────────┐
│                   Matrix Authority System                    │
│                                                              │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐     │
│  │   Frontend   │  │   Backend    │  │   Database   │     │
│  │   Vue.js 3   │◄─┤  .NET 8 API  │◄─┤    MySQL     │     │
│  │  Tailwind    │  │   EF Core    │  │              │     │
│  └──────────────┘  └──────────────┘  └──────────────┘     │
│                                                              │
│  Features:                                                   │
│  • Template Management                                       │
│  • BPM Approval Workflow Engine                              │
│  • Rule Engine Service                                       │
│  • Webhook Service                                           │
│  • JWT Authentication                                        │
│  • Authorization Service                                     │
└─────────────────────────────────────────────────────────────┘
```

### Technology Stack

**Backend:**
- .NET 8 Web API
- Entity Framework Core 8
- MySQL (Pomelo Provider)
- JWT Bearer Authentication
- BCrypt (Password Hashing)
- Swagger/OpenAPI

**Frontend:**
- Vue.js 3 (Composition API)
- Vue Router 4
- Axios (HTTP Client)
- Tailwind CSS

**Database:**
- MySQL 8.0
- 13 tables with proper relationships (including BPM tables)
- Indexed for performance

---

## 🚀 Quick Start

### Prerequisites

- **Docker & Docker Compose** (recommended)
- **MySQL 8.0+**
- **.NET 8 SDK** (for local development)
- **Node.js 18+** (for local development)

### Installation

#### Option 1: Docker Compose (Recommended)

```bash
# Clone repository
git clone <repository-url>
cd Matrix_Authority

# Setup environment
cp .env.example .env
# Edit .env sesuai kebutuhan

# Start services
docker-compose up -d

# Run database migrations
docker-compose exec backend dotnet ef database update

# Seed database with complete data
mysql -h localhost -u gspe -p db_matrix < db-migrations.sql
mysql -h localhost -u gspe -p db_matrix < db-complete-seed.sql
```

#### Option 2: Manual Setup

**Backend:**
```bash
cd backend/MatrixAuthority.API
dotnet restore
dotnet ef database update
dotnet run
```

**Frontend:**
```bash
cd frontend
npm install
npm run serve
```

**Database:**
```bash
mysql -u root -p
CREATE DATABASE db_matrix;
USE db_matrix;
source db-migrations.sql;
source db-complete-seed.sql;
```

### Access the Application

- **Frontend UI:** http://localhost:8080
- **Backend API:** http://localhost:5000/api
- **Swagger Docs:** http://localhost:5000/swagger

---

## ⚙️ Configuration

### Environment Variables

**Backend** (`backend/MatrixAuthority.API/appsettings.json`):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=db_matrix;User Id=gspe;Password=gspe-intercon;"
  },
  "Jwt": {
    "Key": "your-secret-key-minimum-32-characters",
    "Issuer": "MatrixAuthority",
    "Audience": "MatrixAuthorityClients"
  }
}
```

**Frontend** (`.env`):
```
VUE_APP_API_URL=http://localhost:5000
```

### Configuration Variables

The system supports multiple environments via `config.json`:
- `dev` - Development
- `prod` - Production
- `server-lokal` - Local server

Use the management script:
```bash
# Run in production mode
./manage.py run backend prod
./manage.py run frontend prod

# Build for production
./manage.py build backend prod
./manage.py build frontend prod
```

---

## 📖 Usage

### For End Users (Approvers)

1. **Login** ke Matrix Authority
2. Navigate ke **My Approvals**
3. Lihat pending approvals
4. Klik approval untuk melihat detail
5. **Approve** atau **Reject** dengan comment (optional)

### For Administrators

1. **Register Applications** yang akan menggunakan approval system
2. **Create Templates** untuk berbagai jenis approval
3. **Define Steps** pada setiap template:
   - Sequential steps (step 1 → step 2 → step 3)
   - Parallel steps (multiple approvers pada step yang sama)
4. **Assign Approvers** by role atau specific user
5. **Monitor** approval requests dan webhook logs

### For Application Developers

Integrate dengan Matrix Authority menggunakan SDK:

**JavaScript Example:**
```javascript
const MatrixAuthorityClient = require('./matrix-authority-sdk');

const client = new MatrixAuthorityClient(
    'http://localhost:5000',
    'your-api-key'
);

// Create approval request
const approval = await client.createApprovalRequest({
    applicationId: 1,
    requestId: 'MFG-REQ-001',
    title: 'Purchase Request - Material A',
    description: 'Need 100 units',
    templateId: 10,  // PR Approval Template
    requesterUserId: 5,
    data: {
        materialName: 'Material A',
        quantity: 100,
        price: 10000000
    }
});

// Check status
const status = await client.getApprovalRequest(approval.id);
console.log(status.status);  // pending, approved, rejected
```

**C# Example:**
```csharp
using MatrixAuthority.SDK;

var client = new MatrixAuthorityClient(
    "http://localhost:5000",
    "your-api-key"
);

var request = new CreateApprovalRequest
{
    ApplicationId = 1,
    RequestId = "MFG-REQ-001",
    Title = "Purchase Request - Material A",
    TemplateId = 10,
    Data = new { materialName = "Material A", quantity = 100 }
};

var approval = await client.CreateApprovalRequestAsync(request);
```

---

## 🔗 Integration

### 1. Register Your Application

```bash
curl -X POST http://localhost:5000/api/application \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Manufacturing System",
    "description": "Purchase Request System",
    "webhookUrl": "https://your-app.com/webhook/approval",
    "isActive": true
  }'
```

### 2. Setup Webhook Endpoint

Matrix Authority akan mengirim webhook ke aplikasi Anda:

```javascript
// Express.js example
app.post('/webhook/approval', (req, res) => {
    const webhook = req.body;

    console.log('Approval Update:', {
        requestId: webhook.data.requestId,
        status: webhook.data.status
    });

    if (webhook.data.status === 'approved') {
        // Process approved request
        processRequest(webhook.data.requestId);
    } else if (webhook.data.status === 'rejected') {
        // Handle rejection
        notifyRequester(webhook.data.requestId);
    }

    res.status(200).send('OK');
});
```

---

## 📚 API Documentation

Complete API documentation tersedia di:
- **File:** [API_DOCUMENTATION.md](API_DOCUMENTATION.md)
- **Swagger UI:** http://localhost:5000/swagger

### Quick API Reference

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/user/login` | POST | User login |
| `/api/approval` | POST | Create approval request |
| `/api/approval/{id}` | GET | Get approval details |
| `/api/approval/my-approvals` | GET | Get my pending approvals |
| `/api/approval/{requestId}/steps/{stepId}/approve` | POST | Approve step |
| `/api/approval/{requestId}/steps/{stepId}/reject` | POST | Reject step |
| `/api/template` | GET | Get all templates |
| `/api/application` | GET | Get all applications |
| `/api/bpm/start` | POST | Start BPM workflow |
| `/api/bpm/tasks` | GET | Get BPM tasks for user |

---

## 🚢 Deployment

### Production Deployment with Docker

```bash
# Build production images
docker-compose -f docker-compose.prod.yml build

# Start services
docker-compose -f docker-compose.prod.yml up -d

# Check logs
docker-compose -f docker-compose.prod.yml logs -f
```

### Manual Deployment

**Backend:**
```bash
cd backend/MatrixAuthority.API
dotnet publish -c Release -o ./publish
cd publish
dotnet MatrixAuthority.API.dll
```

**Frontend:**
```bash
cd frontend
npm run build
# Deploy dist/ folder to nginx/apache
```

### Database Setup

```sql
CREATE DATABASE db_matrix;

-- Run migrations
mysql -u gspe -p db_matrix < db-migrations.sql

-- Seed data
mysql -u gspe -p db_matrix < db-complete-seed.sql
```

### Production Considerations

**Security:**
- ✅ Change JWT secret key
- ✅ Use HTTPS
- ✅ Enable CORS only for trusted origins
- ✅ Change default passwords
- ✅ Use environment variables for secrets

**Performance:**
- ✅ Enable database connection pooling
- ✅ Add caching layer (Redis) if needed
- ✅ Configure reverse proxy (nginx)
- ✅ Monitor database indexes

**Backup:**
- ✅ Regular database backups
- ✅ Test recovery procedures
- ✅ Monitor disk space
- ✅ Log retention policy

---

## 🐛 Troubleshooting

### Backend Issues

**Problem:** Backend can't connect to database
```bash
# Check MySQL is running
systemctl status mysql

# Verify connection string in appsettings.json
# Test connection
mysql -h localhost -u gspe -p db_matrix
```

**Problem:** JWT authentication fails
```bash
# Check JWT configuration in appsettings.json
# Ensure Key is at least 32 characters
# Verify token format: Bearer <token>
```

### Frontend Issues

**Problem:** Frontend can't reach backend
```bash
# Check API URL in .env or store/index.js
# Verify backend is running
curl http://localhost:5000/api/user

# Check CORS settings in Startup.cs
```

**Problem:** Login fails
```bash
# Check default credentials in db-complete-seed.sql
# Verify user exists and is active
SELECT * FROM Users WHERE Username = 'admin';
```

### Database Issues

**Problem:** Migration fails
```bash
# Reset database
mysql -u root -p
DROP DATABASE db_matrix;
CREATE DATABASE db_matrix;

# Re-run migrations
mysql -u root -p db_matrix < db-migrations.sql;
mysql -u root -p db_matrix < db-complete-seed.sql;
```

**Problem:** Webhook logs not showing
```bash
# Check WebhookLogs table
SELECT * FROM WebhookLogs ORDER BY CreatedAt DESC LIMIT 10;

# Verify application has WebhookUrl configured
SELECT * FROM Applications;
```

---

## 📊 Database Schema

### Core Tables

**Users:** User accounts dan credentials
**Applications:** Registered external applications
**ApprovalTemplates:** Reusable approval templates
**ApprovalTemplateSteps:** Steps definition dalam template
**ApprovalRequests:** Active approval requests
**ApprovalStepInstances:** Runtime step instances
**WebhookLogs:** Audit trail untuk webhook calls
**UserApplicationPermissions:** User permissions per application

### BPM Tables

**WorkflowRules:** Dynamic workflow rules untuk approval automation
**Roles:** Job roles untuk approval
**UserRole:** Many-to-many mapping user-roles
**ApprovalGroups:** Approval groups/committees
**GroupMember:** Many-to-many mapping group-user

### Relationships

```
Users ──┬─→ ApprovalTemplates (Creator)
        ├─→ ApprovalRequests (Requester)
        ├─→ ApprovalStepInstances (Approver)
        ├─→ UserRole (User roles)
        ├─→ GroupMember (User groups)
        └─→ UserApplicationPermissions

Applications ──┬─→ ApprovalRequests
               ├─→ WebhookLogs
               └─→ UserApplicationPermissions

ApprovalTemplates ──┬─→ ApprovalTemplateSteps
                    └─→ ApprovalRequests

ApprovalRequests ──┬─→ ApprovalStepInstances
                   └─→ WebhookLogs

Roles ──┬─→ UserRole
        └─→ WorkflowRules (ActionDetails)

ApprovalGroups ──┬─→ GroupMember
                 └─→ WorkflowRules (ActionDetails)

WorkflowRules ──→ ApprovalRequests (BPM)
```

---

## 📝 Default Credentials

After running complete seed script:

| Username | Password | Role | Department |
|----------|----------|------|------------|
| admin | (reset required) | System Admin | IT |
| ceo | (reset required) | CEO | Executive |
| bu.dewi | (reset required) | Finance Manager | Finance |
| bu.melvin | (reset required) | Finance Director | Finance |
| bu.selly | (reset required) | Accountant | Finance |
| sales.manager | (reset required) | Manager | Sales |
| sales.director | (reset required) | Director | Sales |
| ppc.manager | (reset required) | Manager | PPC |
| eng.manager | (reset required) | Manager | Engineering |
| it.manager | (reset required) | Manager | IT |
| it.director | (reset required) | Director | IT |

**⚠️ Important:** Change all passwords before production deployment!

---

## 🤝 Contributing

Internal project. For contributions:
1. Create feature branch
2. Make changes
3. Test thoroughly
4. Submit pull request

---

## 📞 Support

**Documentation:**
- API Docs: [API_DOCUMENTATION.md](API_DOCUMENTATION.md)
- Integration SDK: [integration-sdk/README.md](integration-sdk/README.md)

**Contact:**
- Email: support@company.com
- Internal Wiki: [link]
- Git Repository: [link]

---

## 📄 License

Internal Use Only - Company Proprietary Software

---

## 🎯 Roadmap

**Version 1.1 (Planned):**
- [ ] Email notifications untuk approvers
- [ ] Auto-escalation (timeout handling)
- [ ] Conditional workflows
- [ ] Approval delegation
- [ ] Bulk approval

**Version 1.2 (Planned):**
- [ ] Real-time updates (SignalR)
- [ ] Advanced reporting
- [ ] Approval analytics dashboard
- [ ] Multi-tenancy support

---

## 📈 Version History

**v1.0.0** (2025-11-11)
- ✅ Initial release with complete functionality
- ✅ Core approval workflow engine
- ✅ BPM Rule Engine with dynamic approval logic
- ✅ JWT authentication
- ✅ Webhook integration
- ✅ Parallel approval logic
- ✅ 12 built-in templates
- ✅ Integration SDKs (C#, JavaScript)
- ✅ Complete documentation with 11 users and 11 roles
- ✅ Frontend with documentation page in header
- ✅ Comprehensive seed data for production-ready system

---

## 🎉 Success Criteria

System berhasil jika:
1. ✅ User bisa submit workflow request via template atau BPM
2. ✅ Rule engine evaluate conditions dengan benar
3. ✅ Approval steps ter-generate sesuai rules atau templates
4. ✅ User bisa lihat My Tasks
5. ✅ User bisa approve/reject
6. ✅ Workflow complete otomatis setelah semua step approved
7. ✅ Audit trail tersimpan di database
8. ✅ Frontend memiliki dokumentasi terintegrasi
9. ✅ Data sample tersedia untuk penggunaan langsung
10. ✅ Semua departemen (CRM, Finance, PPC, Engineering) didukung
11. ✅ 4 tipe approval (SUPERVISORY, ROLE, GROUP, USER) berfungsi
12. ✅ Sequential dan parallel approval logic berfungsi

---

**Built with ❤️ for streamlined approval workflows**
