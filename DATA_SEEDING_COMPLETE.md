# Matrix Authority - Complete Data Seeding Guide

**Date**: 2025-11-18
**Version**: 3.0
**Status**: ✅ **SEMUA DATA LENGKAP & SIAP DIGUNAKAN**

---

## 🎯 Yang Telah Dibuat

### ✅ Database Seed Files (7 Files)

| File | Records | Description |
|------|---------|-------------|
| `db-seed.sql` | 10 users, 6 apps | ✅ Updated dengan data lengkap |
| `db-seed-templates.sql` | 12 templates | ✅ Already exists |
| `db-seed-roles.sql` | 23 roles | ✅ Updated dengan RoleCode |
| `db-seed-groups.sql` | 21 groups | ✅ Updated dengan GroupCode |
| `db-seed-workflow-rules.sql` | 18 rules | ✅ **NEW!** Dynamic workflow rules |
| `db-seed-approvals-sample.sql` | 15 requests | ✅ **NEW!** Sample data untuk My Tasks & History |
| `db-migrations.sql` | Tables | ✅ Already exists |

### ✅ Automation Scripts

| Script | Purpose |
|--------|---------|
| `db-seed-all.sh` | Linux/Mac auto-seeding script |
| `db-seed-all.bat` | Windows auto-seeding script |

---

## 📊 Data Yang Akan Di-Seed

### 1. **Users** (10 users)
```
✅ admin - System Administrator (IT)
✅ dewi.finance - Bu Dewi - Finance Manager
✅ melvin.finance - Bu Melvin - Finance Director
✅ selly.finance - Bu Selly - Accountant
✅ john.sales - John Doe - Sales Manager
✅ jane.sales - Jane Smith - Sales Representative
✅ mike.purchasing - Mike Johnson - Purchasing Manager
✅ david.engineer - David Lee - Engineering Manager
✅ sarah.warehouse - Sarah Chen - Warehouse Manager
✅ lisa.marketing - Lisa Wong - Marketing Manager
```
**Password semua user**: `admin123`

### 2. **Applications** (6 apps)
```
✅ Finance System (fin_sk_a1b2c3d4e5f6g7h8i9j0)
✅ CRM System (crm_sk_k1l2m3n4o5p6q7r8s9t0)
✅ PPC Lite (ppc_sk_u1v2w3x4y5z6a7b8c9d0)
✅ Engineer App (eng_sk_e1f2g3h4i5j6k7l8m9n0)
✅ Warehouse System (whs_sk_o1p2q3r4s5t6u7v8w9x0)
✅ Social Media Manager (soc_sk_y1z2a3b4c5d6e7f8g9h0)
```

### 3. **Roles** (23 roles dengan RoleCode)
```
✅ SUPER_ADMIN - Super Admin
✅ SYS_ADMIN - System Administrator
✅ FIN_DIRECTOR - Finance Director
✅ FIN_MANAGER - Finance Manager
✅ ACCOUNTANT - Accountant
✅ FIN_STAFF - Finance Staff
✅ SALES_DIRECTOR - Sales Director
✅ SALES_MANAGER - Sales Manager
✅ SALES_REP - Sales Representative
✅ PUR_DIRECTOR - Purchasing Director
✅ PUR_MANAGER - Purchasing Manager
✅ PUR_STAFF - Purchasing Staff
✅ ENG_MANAGER - Engineering Manager
✅ PROD_MANAGER - Production Manager
✅ ENGINEER - Engineer
✅ WHS_MANAGER - Warehouse Manager
✅ LOG_COORD - Logistics Coordinator
✅ MKT_MANAGER - Marketing Manager
✅ SOC_MANAGER - Social Media Manager
✅ CONTENT_CREATOR - Content Creator
✅ DEPT_MANAGER - Department Manager
✅ TEAM_LEAD - Team Lead
✅ EMPLOYEE - Employee
```

### 4. **Groups** (21 groups dengan GroupCode)
```
Department Groups:
✅ DEPT_FINANCE - Finance Department
✅ DEPT_SALES - Sales Department
✅ DEPT_PURCHASING - Purchasing Department
✅ DEPT_ENGINEERING - Engineering Department
✅ DEPT_PRODUCTION - Production Department
✅ DEPT_WAREHOUSE - Warehouse Department
✅ DEPT_MARKETING - Marketing Department
✅ DEPT_IT - IT Department
✅ DEPT_HR - HR Department

Hierarchical Groups:
✅ HIER_DIRECTORS - Directors
✅ HIER_MANAGERS - Managers
✅ HIER_TEAMLEADS - Team Leads

Functional Groups:
✅ FUNC_FIN_APPROVE - Finance Approvers
✅ FUNC_CRM_APPROVE - CRM Approvers
✅ FUNC_PUR_APPROVE - Purchasing Approvers
✅ FUNC_ENG_APPROVE - Engineering Approvers

Special Groups:
✅ SPEC_SYSADMIN - System Administrators
✅ SPEC_AUDIT - Audit Team
✅ SPEC_EXECUTIVE - Executive Team

Project Groups:
✅ PROJ_ALPHA - Project Alpha Team
✅ PROJ_BETA - Project Beta Team
```

### 5. **Approval Templates** (12 templates)
```
Finance:
✅ Transfer Bank Approval (Parallel: Bu Dewi + Bu Melvin)
✅ Buffer Journal Approval (Single: Bu Selly)

CRM:
✅ TOP Approval (Conditional based on days)
✅ PO Approval (Conditional based on amount)
✅ Margin Approval (Conditional based on percentage)
✅ Value/Quotation Approval

PPC:
✅ Purchase Request (PR) Approval
✅ BPO Approval

Engineer:
✅ BOM Approval

General:
✅ Invoice Date Change Approval
✅ Warehouse Stock Request
✅ Social Media Post Approval
```

### 6. **Workflow Rules** (18 rules) - **NEW!**
```
CRM - TOP Rules:
✅ TOP ≤ 30 days → Auto Approve
✅ TOP 31-60 days → Sales Manager + Finance Manager
✅ TOP > 60 days → Sales Manager + Finance Manager + Finance Director

CRM - PO Rules:
✅ PO ≤ 50M → Sales Manager
✅ PO 50M-100M → Sales Manager + Finance Manager
✅ PO > 100M → Sales Manager + Finance Manager + Directors (Parallel)

CRM - Margin Rules:
✅ Margin ≥ 20% → Auto Approve
✅ Margin 10-19% → Sales Manager
✅ Margin < 10% → Sales Manager + Finance Manager + Sales Director

PPC - Purchase Request Rules:
✅ PR ≤ 10M → Purchasing Manager
✅ PR 10M-50M → Purchasing Manager + Finance Manager
✅ PR > 50M → Purchasing Manager + Finance Manager + Purchasing Director

Engineer - BOM Rules:
✅ BOM ≤ 5M → Engineering Manager
✅ BOM > 5M → Engineering Manager + Production Manager (Parallel)

Warehouse - Stock Request Rules:
✅ Stock < 1M → Auto Approve
✅ Stock ≥ 1M → Warehouse Manager

Social Media - Content Rules:
✅ Regular Content → Social Media Manager
✅ Campaign Content → Social Media Manager + Marketing Manager
```

### 7. **Sample Approval Requests** (15 requests) - **NEW!**

**Pending (9 requests) - untuk My Tasks**:
```
Finance:
✅ TRF-2025-001 - Transfer Rp 50M (Pending - both approvers)
✅ TRF-2025-002 - Transfer Rp 75M (Pending - Bu Dewi approved, Bu Melvin pending)
✅ TRF-2025-003 - Transfer Rp 25M (Pending - both approvers)
✅ BUF-2025-001 - Buffer Journal Rp 15M (Pending - Bu Selly)

CRM:
✅ TOP-2025-001 - TOP 45 days Rp 150M (Pending - Sales Manager)
✅ TOP-2025-002 - TOP 60 days Rp 80M (Pending - Finance Manager, Sales approved)
✅ PO-2025-001 - PO Rp 250M (Pending - Sales Manager)

PPC:
✅ PR-2025-001 - Purchase Request Rp 12.5M (Pending - Purchasing Manager)

Engineer:
✅ BOM-2025-001 - BOM Rp 5M (Pending - Engineering Manager)
```

**Completed (4 requests) - untuk History**:
```
✅ TRF-2024-099 - Transfer Rp 30M (Approved - 3 days ago)
✅ TRF-2024-098 - Transfer Rp 45M (Approved - 5 days ago)
✅ TOP-2024-099 - TOP 30 days Rp 100M (Approved - 7 days ago)
✅ PO-2024-098 - PO Rp 50M (Approved - 10 days ago)
```

**Rejected (2 requests) - untuk History**:
```
✅ BUF-2024-099 - Buffer Journal Rp 20M (Rejected - 8 days ago)
✅ PR-2024-099 - Purchase Request Rp 50M (Rejected - 12 days ago)
```

---

## 🚀 Cara Menjalankan

### Opsi 1: Auto Seeding Script (Recommended)

**Linux/Mac**:
```bash
cd /home/gspe-boy/Desktop/Project/Matrix_Authority
./db-seed-all.sh
# Enter password when prompted
```

**Windows**:
```cmd
cd C:\path\to\Matrix_Authority
db-seed-all.bat
# Enter password when prompted
```

### Opsi 2: Manual Seeding (Step by Step)

```bash
# 1. Create database
mysql -u root -p
CREATE DATABASE IF NOT EXISTS db_matrix_authority;
USE db_matrix_authority;
EXIT;

# 2. Run migrations
mysql -u root -p db_matrix_authority < db-migrations.sql

# 3. Seed basic data
mysql -u root -p db_matrix_authority < db-seed.sql

# 4. Seed templates
mysql -u root -p db_matrix_authority < db-seed-templates.sql

# 5. Seed roles
mysql -u root -p db_matrix_authority < db-seed-roles.sql

# 6. Seed groups
mysql -u root -p db_matrix_authority < db-seed-groups.sql

# 7. Seed workflow rules
mysql -u root -p db_matrix_authority < db-seed-workflow-rules.sql

# 8. Seed sample approvals
mysql -u root -p db_matrix_authority < db-seed-approvals-sample.sql
```

---

## ✅ Verification - Cek Data

Setelah seeding, verifikasi dengan SQL:

```sql
USE db_matrix_authority;

-- Check Users
SELECT COUNT(*) as TotalUsers FROM Users;
SELECT Username, FullName, Position, Department FROM Users;

-- Check Applications
SELECT COUNT(*) as TotalApps FROM Applications;
SELECT ApplicationName, ApiKey, IsActive FROM Applications;

-- Check Roles (with RoleCode)
SELECT COUNT(*) as TotalRoles FROM Roles;
SELECT RoleCode, RoleName, Description FROM Roles;

-- Check Groups (with GroupCode)
SELECT COUNT(*) as TotalGroups FROM `Groups`;
SELECT GroupCode, GroupName, Description FROM `Groups`;

-- Check Approval Templates
SELECT COUNT(*) as TotalTemplates FROM ApprovalTemplates;
SELECT TemplateName, TransactionType FROM ApprovalTemplates;

-- Check Workflow Rules
SELECT COUNT(*) as TotalRules FROM WorkflowRules;
SELECT RuleName, TransactionType, ConditionField FROM WorkflowRules;

-- Check Approval Requests
SELECT COUNT(*) as TotalRequests FROM ApprovalRequests;
SELECT Status, COUNT(*) as Count FROM ApprovalRequests GROUP BY Status;

-- Check Pending Tasks (My Tasks)
SELECT
  ar.ExternalRequestId,
  ar.TransactionType,
  ar.Status,
  u.FullName as Requestor,
  ar.CreatedAt
FROM ApprovalRequests ar
JOIN Users u ON ar.RequestorUserId = u.Id
WHERE ar.Status = 'pending'
ORDER BY ar.CreatedAt DESC;
```

**Expected Results**:
- ✅ 10 Users
- ✅ 6 Applications
- ✅ 23 Roles
- ✅ 21 Groups
- ✅ 12 Templates
- ✅ 18 Workflow Rules
- ✅ 15 Approval Requests (9 pending, 4 approved, 2 rejected)

---

## 🧪 Testing Aplikasi

### 1. Start Backend
```bash
cd backend/MatrixAuthority.API
dotnet restore
dotnet run
# Running on http://localhost:8080
```

### 2. Start Frontend
```bash
cd frontend
npm install
npm run serve
# Running on http://localhost:8081
```

### 3. Login & Test Pages

**Login**:
- URL: http://localhost:8081/login
- Username: `admin`
- Password: `admin123`

**Test Halaman**:

✅ **Dashboard**:
- Harus tampil statistics
- Total approvals, pending, completed

✅ **My Tasks**:
- Harus tampil 9 pending tasks
- Filter by status
- Approve/Reject buttons working

✅ **Approval History**:
- Harus tampil 15 total requests
- 9 pending + 4 approved + 2 rejected
- Filter by date, status

✅ **Users**:
- Harus tampil 10 users
- Username, email, full name, position, department
- Edit, Delete, Toggle status working

✅ **Roles**:
- Harus tampil 23 roles
- **RoleCode** dan **RoleName** tampil
- Description visible

✅ **Groups**:
- Harus tampil 21 groups
- **GroupCode** dan **GroupName** tampil
- Description visible

✅ **Applications**:
- Harus tampil 6 applications
- ApplicationName, ApiKey, WebhookUrl
- Status (Active/Inactive)

✅ **Templates**:
- Harus tampil 12 templates
- TemplateName, TransactionType
- View steps detail

✅ **Workflow Rules**:
- Harus tampil 18 workflow rules
- RuleName, TransactionType, Conditions
- Priority, IsActive status

---

## 🎯 Test Scenarios

### Scenario 1: Test My Tasks (Bu Dewi Login)

```
1. Login as: dewi.finance / admin123
2. Go to "My Tasks"
3. Should see 3 pending tasks:
   - TRF-2025-001 (Transfer Rp 50M)
   - TRF-2025-002 (Transfer Rp 75M) - already approved by her
   - TRF-2025-003 (Transfer Rp 25M)
4. Click "Approve" on TRF-2025-001
5. Add comment: "Approved - Verified vendor payment"
6. Submit
7. Task count badge should decrease by 1
```

### Scenario 2: Test My Tasks (Bu Selly Login)

```
1. Login as: selly.finance / admin123
2. Go to "My Tasks"
3. Should see 1 pending task:
   - BUF-2025-001 (Buffer Journal Rp 15M)
4. Click "View Details"
5. Review journal details
6. Click "Approve" or "Reject"
7. Add comment
8. Submit
```

### Scenario 3: Test Approval History

```
1. Login as: admin / admin123
2. Go to "Approval History"
3. Should see 15 total requests
4. Filter by Status: "Approved" → 4 results
5. Filter by Status: "Rejected" → 2 results
6. Filter by Status: "Pending" → 9 results
7. Filter by Date: Last 7 days
8. Export to Excel/PDF (if available)
```

### Scenario 4: Test Roles Page

```
1. Go to "Roles"
2. Should see table with columns:
   - RoleCode (SUPER_ADMIN, FIN_MANAGER, etc.)
   - RoleName (Super Admin, Finance Manager, etc.)
   - Description
   - Active status
3. Search for "FINANCE"
4. Should show 4 finance-related roles
5. Click "New Role" button
6. Create new role with RoleCode and RoleName
```

### Scenario 5: Test Groups Page

```
1. Go to "Groups"
2. Should see table with columns:
   - GroupCode (DEPT_FINANCE, HIER_MANAGERS, etc.)
   - GroupName (Finance Department, Managers, etc.)
   - Description
   - Active status
3. Search for "DEPT_"
4. Should show 9 department groups
5. Click "New Group" button
6. Create new group with GroupCode and GroupName
```

### Scenario 6: Test Applications Page

```
1. Go to "Applications"
2. Should see 6 applications:
   - Finance System
   - CRM System
   - PPC Lite
   - Engineer App
   - Warehouse System
   - Social Media Manager
3. Each should have:
   - ApplicationName ✅
   - ApiKey ✅
   - WebhookUrl ✅
   - IsActive status ✅
4. Click "Edit" on any application
5. Update webhook URL
6. Save changes
```

### Scenario 7: Test Workflow Rules Page

```
1. Go to "Workflow Rules"
2. Should see 18 rules organized by application:
   - CRM (9 rules)
   - PPC (3 rules)
   - Engineer (2 rules)
   - Warehouse (2 rules)
   - Social Media (2 rules)
3. Each rule shows:
   - RuleName ✅
   - TransactionType ✅
   - Conditions ✅
   - Priority ✅
   - IsActive ✅
4. Click "View Details" to see full rule logic
5. Test rule evaluation (if API available)
```

---

## 🐛 Troubleshooting

### Problem: "Applications page is empty"
**Solution**:
```bash
mysql -u root -p db_matrix_authority < db-seed.sql
# Check hasil: SELECT * FROM Applications;
```

### Problem: "Roles doesn't show RoleCode"
**Solution**:
- File `db-seed-roles.sql` sudah updated dengan RoleCode
- Re-run: `mysql -u root -p db_matrix_authority < db-seed-roles.sql`

### Problem: "Groups doesn't show GroupCode"
**Solution**:
- File `db-seed-groups.sql` sudah updated dengan GroupCode
- Re-run: `mysql -u root -p db_matrix_authority < db-seed-groups.sql`

### Problem: "My Tasks is empty"
**Solution**:
```bash
mysql -u root -p db_matrix_authority < db-seed-approvals-sample.sql
# This creates 9 pending tasks
```

### Problem: "Approval History is empty"
**Solution**:
```bash
mysql -u root -p db_matrix_authority < db-seed-approvals-sample.sql
# This creates 15 total requests (9 pending + 4 approved + 2 rejected)
```

### Problem: "Workflow Rules page shows no data"
**Solution**:
```bash
mysql -u root -p db_matrix_authority < db-seed-workflow-rules.sql
# This creates 18 workflow rules
```

---

## 📋 Summary Checklist

### Before Starting
- [ ] MySQL installed and running
- [ ] Database `db_matrix_authority` created
- [ ] All seed files downloaded
- [ ] Scripts have execute permission (Linux/Mac)

### Seeding Process
- [ ] db-migrations.sql executed ✅
- [ ] db-seed.sql executed ✅
- [ ] db-seed-templates.sql executed ✅
- [ ] db-seed-roles.sql executed ✅
- [ ] db-seed-groups.sql executed ✅
- [ ] db-seed-workflow-rules.sql executed ✅
- [ ] db-seed-approvals-sample.sql executed ✅

### Verification
- [ ] 10 Users in database
- [ ] 6 Applications in database
- [ ] 23 Roles with RoleCode
- [ ] 21 Groups with GroupCode
- [ ] 12 Approval Templates
- [ ] 18 Workflow Rules
- [ ] 15 Sample Approval Requests

### Application Testing
- [ ] Backend running on port 8080
- [ ] Frontend running on port 8081
- [ ] Login successful (admin/admin123)
- [ ] Dashboard shows statistics
- [ ] My Tasks shows 9 pending items
- [ ] Approval History shows 15 items
- [ ] Users page shows 10 users
- [ ] Roles page shows RoleCode & RoleName
- [ ] Groups page shows GroupCode & GroupName
- [ ] Applications page shows 6 apps
- [ ] Templates page shows 12 templates
- [ ] Workflow Rules page shows 18 rules

---

## 🎉 Status: COMPLETE!

**Semua data sudah lengkap dan siap digunakan**:

✅ **Applications** - 6 applications with ApiKey
✅ **Users** - 10 users with real names
✅ **Roles** - 23 roles with RoleCode & RoleName
✅ **Groups** - 21 groups with GroupCode & GroupName
✅ **Templates** - 12 approval templates
✅ **Workflow Rules** - 18 dynamic rules
✅ **My Tasks** - 9 pending approval requests
✅ **Approval History** - 15 total requests (pending + approved + rejected)

**Aplikasi siap 100% untuk digunakan!** 🚀

---

**Document Version**: 3.0
**Last Updated**: 2025-11-18
**Status**: ✅ **COMPLETE - ALL DATA READY!**
