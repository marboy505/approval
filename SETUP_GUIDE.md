# 🚀 Matrix Authority - Setup Guide

Panduan lengkap untuk setup dan menjalankan Matrix Authority BPM System.

---

## 📋 Prerequisites

Pastikan sudah terinstall:

- ✅ **.NET 8.0 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- ✅ **Node.js 16+** - [Download](https://nodejs.org/)
- ✅ **MySQL 8.0+** - [Download](https://dev.mysql.com/downloads/mysql/)
- ✅ **Git** (optional) - [Download](https://git-scm.com/)

---

## 🔧 Setup Database

### 1. Buat Database MySQL

Jalankan MySQL dan buat database baru:

```sql
-- Login ke MySQL
mysql -u root -p

-- Buat database
CREATE DATABASE db_matrix;

-- Buat user (optional, jika tidak ingin pakai root)
CREATE USER 'gspe'@'localhost' IDENTIFIED BY 'gspe-intercon';
GRANT ALL PRIVILEGES ON db_matrix.* TO 'gspe'@'localhost';
FLUSH PRIVILEGES;

-- Keluar
EXIT;
```

### 2. Update Connection String (Optional)

Jika Anda menggunakan username/password berbeda, update file:

**File:** `backend/MatrixAuthority.API/appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=db_matrix;User Id=root;Password=yourpassword;"
  }
}
```

---

## 🚀 Running the Application

### Backend (.NET API)

```bash
# 1. Navigate ke folder backend
cd backend/MatrixAuthority.API

# 2. Restore dependencies
dotnet restore

# 3. Build project
dotnet build

# 4. Run application
dotnet run
```

**🎉 Backend akan otomatis:**
- ✅ Create database `db_matrix` (jika belum ada)
- ✅ Create semua tables (14 tables)
- ✅ Seed initial data (users, roles, groups, applications)

**Output yang akan muncul:**

```
🔧 Checking database...
✅ Database is ready!
🌱 Seeding initial data...
✅ Users seeded successfully
✅ Roles seeded successfully
✅ Approval Groups seeded successfully
✅ Applications seeded successfully
✅ Initial data seeded successfully!
🚀 Matrix Authority BPM is ready!
📝 Default login - Username: admin, Password: admin123

Now listening on: http://localhost:5000
Application started. Press Ctrl+C to shut down.
```

**Backend URL:** `http://localhost:5000` atau `http://localhost:8080`

---

### Frontend (Vue.js)

**Buka terminal baru**, jangan tutup backend:

```bash
# 1. Navigate ke folder frontend
cd frontend

# 2. Install dependencies (pertama kali saja)
npm install

# 3. Run development server
npm run serve
```

**Frontend URL:** `http://localhost:8081`

---

## 🔐 Login

Buka browser dan akses: `http://localhost:8081/login`

### Default Credentials:

```
Username: admin
Password: admin123
```

### Additional Test Users:

| Username | Password | Role | Department |
|----------|----------|------|------------|
| `admin` | `admin123` | Administrator | IT |
| `manager1` | `password123` | Manager | Operations |
| `staff1` | `password123` | Staff | Operations |
| `director1` | `password123` | Director, Finance Director | Finance |

---

## 📊 Initial Data yang Di-Seed

Saat aplikasi pertama kali running, system otomatis membuat:

### 1. **Users** (4 users)
- Admin (top level, no manager)
- Manager (top level, no manager)
- Staff (reports to Manager)
- Director (top level, has Finance Director role)

### 2. **Roles** (5 roles)
- MANAGER
- DIRECTOR
- FINANCE_DIRECTOR
- FINANCE_STAFF
- IT_MANAGER

### 3. **Approval Groups** (3 groups)
- IT_COMMITTEE (member: manager1)
- BUDGET_COMMITTEE (member: director1)
- FINANCE_TEAM (no members yet)

### 4. **Applications** (3 applications)
- Manufacturing System
- CRM System
- Finance System

---

## 🧪 Testing the BPM System

### 1. Create Workflow Rule

Gunakan Postman atau curl:

```bash
curl -X POST http://localhost:5000/api/workflowrule \
  -H "Content-Type: application/json" \
  -d '{
    "applicationId": 1,
    "transactionType": "PURCHASE_ORDER",
    "priority": 1,
    "conditions": "{\"field\": \"amount\", \"operator\": \">\", \"value\": 10000}",
    "actionType": "REQUIRE_APPROVAL_BY",
    "actionDetails": "{\"type\": \"SUPERVISORY\", \"levels\": 1}",
    "isActive": true
  }'
```

### 2. Start Workflow

```bash
curl -X POST http://localhost:5000/api/bpm/start \
  -H "Content-Type: application/json" \
  -d '{
    "applicationId": 1,
    "transactionType": "PURCHASE_ORDER",
    "transactionId": "PO-2025-001",
    "requesterUserId": 3,
    "payload": {
      "amount": 25000,
      "department": "IT",
      "vendor": "ABC Corp"
    }
  }'
```

**Response:**
```json
{
  "success": true,
  "data": {
    "id": 1,
    "status": "pending",
    "totalSteps": 1,
    "currentStep": 1
  }
}
```

### 3. Check My Tasks

Login sebagai **manager1** di frontend:
- Navigate ke **My Tasks** (`/my-tasks`)
- Lihat pending approval untuk PO-2025-001
- Click **Approve** atau **Reject**

Atau via API:

```bash
curl http://localhost:5000/api/bpm/tasks?userId=2
```

### 4. Approve/Reject

```bash
curl -X POST http://localhost:5000/api/bpm/steps/1/submit \
  -H "Content-Type: application/json" \
  -d '{
    "userId": 2,
    "action": "APPROVE",
    "comment": "Approved - Budget available"
  }'
```

---

## 🗂️ Database Structure

Setelah running, database akan memiliki **14 tables**:

### Core Tables:
1. **Users** - User accounts & hierarchy
2. **Roles** - Job roles for approval
3. **UserRoles** - User-Role mapping
4. **ApprovalGroups** - Approval groups/committees
5. **GroupMembers** - Group-User mapping
6. **WorkflowRules** - Dynamic approval rules
7. **ApprovalRequests** - Approval request headers
8. **ApprovalStepInstances** - Approval steps & audit trail
9. **Applications** - External applications
10. **ApprovalTemplates** - Approval templates
11. **ApprovalTemplateSteps** - Template steps
12. **WebhookLogs** - Webhook call logs
13. **UserApplicationPermissions** - User permissions
14. **__EFMigrationsHistory** - EF migrations tracking (jika pakai migrations)

---

## 🔍 Verify Database

Untuk check apakah tables sudah terbuat:

```sql
-- Login ke MySQL
mysql -u root -p

-- Switch ke database
USE db_matrix;

-- Show semua tables
SHOW TABLES;

-- Check data users
SELECT Id, Username, FullName, Department FROM Users;

-- Check data roles
SELECT Id, RoleCode, RoleName FROM Roles;

-- Check data groups
SELECT Id, GroupCode, GroupName FROM ApprovalGroups;
```

**Expected output:**

```
+--------------------------------+
| Tables_in_db_matrix            |
+--------------------------------+
| ApprovalGroups                 |
| ApprovalRequests               |
| ApprovalStepInstances          |
| ApprovalTemplates              |
| ApprovalTemplateSteps          |
| Applications                   |
| GroupMembers                   |
| Roles                          |
| UserApplicationPermissions     |
| UserRoles                      |
| Users                          |
| WebhookLogs                    |
| WorkflowRules                  |
+--------------------------------+
```

---

## 🐛 Troubleshooting

### Problem: Backend tidak bisa connect ke MySQL

**Solution:**
```bash
# Check MySQL service is running
sudo systemctl status mysql

# Start MySQL if not running
sudo systemctl start mysql

# Check connection
mysql -u root -p -e "SELECT 1"
```

### Problem: Tables tidak terbuat

**Solution:**
- Check apakah database `db_matrix` sudah ada
- Check connection string di `appsettings.json`
- Check error log di console backend
- Pastikan MySQL user punya privilege CREATE TABLE

### Problem: Seeder error "User already exists"

**Solution:**
Ini normal jika Anda restart aplikasi. Seeder menggunakan `AnyAsync()` check untuk skip jika data sudah ada.

Untuk reset database:
```sql
DROP DATABASE db_matrix;
CREATE DATABASE db_matrix;
-- Restart backend, akan re-create & re-seed
```

### Problem: Frontend tidak bisa connect ke backend

**Solution:**
- Pastikan backend sudah running
- Check backend URL di `frontend/src/services/api.js`
- Check CORS configuration di `Startup.cs`
- Clear browser cache

---

## 📚 Next Steps

Setelah setup berhasil:

1. ✅ **Explore the UI**
   - Login page (`/login`)
   - Dashboard (`/`)
   - My Tasks (`/my-tasks`)
   - Approval History (`/approval-history`)
   - Users Management (`/users`)
   - Applications (`/applications`)

2. ✅ **Read Documentation**
   - `BPM_ORACLE_FUSION_IMPLEMENTATION.md` - Complete BPM guide
   - `API_DOCUMENTATION.md` - API reference
   - `README.md` - Project overview

3. ✅ **Test Workflows**
   - Create workflow rules
   - Start approval requests
   - Approve/reject tasks
   - Check audit trail

4. ✅ **Customize**
   - Add more users
   - Create more roles & groups
   - Define workflow rules untuk use case Anda
   - Integrate dengan external applications

---

## 🎯 Quick Command Reference

```bash
# Backend
cd backend/MatrixAuthority.API
dotnet restore              # Install dependencies
dotnet build               # Build project
dotnet run                 # Run application
dotnet clean               # Clean build artifacts

# Frontend
cd frontend
npm install                # Install dependencies
npm run serve              # Run dev server
npm run build              # Build for production
npm run lint               # Lint code

# Database
mysql -u root -p           # Login to MySQL
USE db_matrix;             # Switch database
SHOW TABLES;               # List tables
DESC Users;                # Show table structure
SELECT * FROM Users;       # Query data
```

---

## 🎉 Success!

Jika semua langkah berhasil, Anda akan melihat:

✅ Backend running di `http://localhost:5000`
✅ Frontend running di `http://localhost:8081`
✅ Database `db_matrix` dengan 14 tables
✅ Initial data (4 users, 5 roles, 3 groups, 3 applications)
✅ Login berhasil dengan `admin/admin123`

**Sistem siap digunakan!** 🚀

---

## 💡 Tips

1. **Keep Backend Running**: Jangan tutup terminal backend saat development
2. **Use Postman**: Download [Postman](https://www.postman.com/) untuk test API
3. **Check Logs**: Selalu lihat console output untuk debug
4. **Hot Reload**: Frontend otomatis reload saat code berubah
5. **Swagger UI**: Akses `http://localhost:5000/swagger` untuk API documentation

---

**Need Help?**
- Check documentation di folder `docs/`
- Check error logs di console
- Verify database connection
- Ensure all services are running

**Happy Coding! 🎉**
