# Matrix Authority BPM - IOTech Implementation Requirements

**Date**: 2025-11-14
**Company**: IOTech
**Purpose**: Centralized Approval System for All Applications

---

## Business Context

Matrix Authority akan menjadi **centralized approval system** untuk semua aplikasi IOTech yang saat ini sistem approvalnya terpisah-pisah.

### Current State (Existing Systems)
- **PPC Approval**: https://lite.iotech.my.id/#/approval-pr/
- **Engineer BOM Approval**: https://eng-app.iotech.my.id/#/bomapproval (currently bypassed)
- **DJO Approval**: Manual process, belum digital
- **Other approvals**: Tersebar di berbagai aplikasi

### Target State (Matrix Authority)
- **Single centralized approval system** untuk semua aplikasi
- **Template-based workflow** untuk setiap jenis approval
- **Webhook integration** untuk callback ke aplikasi asal
- **Unified audit trail** untuk semua approval

---

## Applications to Integrate

### 1. CRM
**Approvals Needed**:
- ❌ TOP (Terms of Payment) - **BELUM ADA**
- ✅ Margin
- ✅ Value/Quotation
- ✅ BPO

### 2. Estimator
**Approvals Needed**:
- ✅ Margin
- ✅ Value/Quotation
- ✅ BOQ (Bill of Quantities) - Pre-PO stage

### 3. Finance/Akunting
**Approvals Needed**:
- ✅ Transfer Bank (Bu Dewi & Bu Melvin only)
- ✅ Approval Buffer Journal HPP (Bu Selly)
- ✅ Perubahan Tanggal Invoice

### 4. Manufacturing
**Approvals Needed**:
- ❌ PO (Purchase Order) - **BELUM ADA APPROVAL**

### 5. PPC (Production Planning & Control)
**Approvals Needed**:
- ✅ PR (Purchase Request)

### 6. Engineer
**Approvals Needed**:
- ✅ BOM List (Bill of Materials)
- ✅ BOQ (Bill of Quantities) - Pre-PO stage

### 7. Warehouse
**Approvals Needed**:
- TBD (To Be Determined)

### 8. Social Media
**Approvals Needed**:
- TBD (To Be Determined)

---

## Approval Types Required

### Priority 1: Critical (Sudah Ada Sistem)
1. **PR Approval** (PPC)
   - Current: https://lite.iotech.my.id/#/approval-pr/
   - Replace with: Matrix Authority

2. **BOM Approval** (Engineer)
   - Current: https://eng-app.iotech.my.id/#/bomapproval
   - Replace with: Matrix Authority

3. **Transfer Bank** (Finance)
   - Approvers: Bu Dewi & Bu Melvin only
   - Critical: Financial security

### Priority 2: Currently Manual
4. **DJO Approval**
   - Current: Manual, belum digital
   - Question: Apakah DJO sama dengan PO?

5. **Buffer Journal HPP** (Finance)
   - Approver: Bu Selly
   - Type: Accounting journal entry

### Priority 3: CRM/Estimator
6. **Margin Approval**
7. **Value/Quotation Approval**
8. **BPO Approval**
9. **BOQ Approval** (Pre-PO)

### Priority 4: Finance Operations
10. **Perubahan Tanggal Invoice**

### Priority 5: New Requirements
11. **TOP Approval** - BELUM ADA
12. **PO Approval** - BELUM ADA

---

## Integration Flow

### Standard Integration Pattern

```
┌─────────────────────┐
│  Source Application │
│  (CRM/Finance/PPC)  │
└──────────┬──────────┘
           │
           │ 1. Create Approval Request
           │    POST /api/Bpm/start-workflow
           ▼
┌─────────────────────────────┐
│   Matrix Authority BPM      │
│                             │
│  • Check Template           │
│  • Create Workflow Steps    │
│  • Assign Approvers         │
│  • Send Notifications       │
└──────────┬──────────────────┘
           │
           │ 2. Workflow Processing
           │    (Sequential/Parallel Steps)
           ▼
┌─────────────────────────────┐
│   Approvers                 │
│   (via Web UI/Email)        │
│                             │
│  • Review Request           │
│  • Approve/Reject           │
│  • Add Comments             │
└──────────┬──────────────────┘
           │
           │ 3. Webhook Callback
           │    POST {application.webhookUrl}
           ▼
┌─────────────────────┐
│  Source Application │
│                     │
│  • Receive Status   │
│  • Update Records   │
│  • Continue Process │
└─────────────────────┘
```

### API Integration Steps

**Step 1: Application Creates Request**
```http
POST http://localhost:8080/api/Bpm/start-workflow
Authorization: Bearer {token}
Content-Type: application/json

{
  "applicationId": 1,
  "transactionTypeId": 1,
  "requesterId": 5,
  "title": "PR-2025-001: Office Supplies",
  "description": "Purchase request for office supplies",
  "amount": 5000000,
  "metadata": {
    "pr_number": "PR-2025-001",
    "department": "IT",
    "items": [
      {"name": "Laptop", "qty": 2, "price": 15000000}
    ]
  }
}
```

**Step 2: Matrix Authority Processes**
- Create ApprovalRequest
- Create ApprovalStepInstances based on template
- Send email notifications to approvers
- Return request ID to application

**Step 3: Approvers Take Action**
- Login to Matrix Authority UI
- View pending tasks
- Approve/Reject with comments

**Step 4: Matrix Authority Callbacks**
```http
POST https://lite.iotech.my.id/api/webhook/pr-approval
Content-Type: application/json

{
  "requestId": "PR-2025-001",
  "matrixRequestId": 123,
  "status": "approved",
  "approvedBy": "Bu Dewi",
  "approvedAt": "2025-11-14T10:00:00Z",
  "comments": "Approved with budget allocation",
  "steps": [
    {
      "stepNumber": 1,
      "approver": "Manager IT",
      "status": "approved",
      "comment": "Budget available"
    },
    {
      "stepNumber": 2,
      "approver": "Finance Director",
      "status": "approved",
      "comment": "Approved"
    }
  ]
}
```

**Step 5: Application Updates Status**
```javascript
// In source application
app.post('/api/webhook/pr-approval', async (req, res) => {
  const { requestId, status, approvedBy, comments } = req.body;

  // Update PR status in database
  await db.purchaseRequests.update({
    where: { pr_number: requestId },
    data: {
      approval_status: status,
      approved_by: approvedBy,
      approved_at: new Date(),
      approval_comments: comments
    }
  });

  // Continue business process
  if (status === 'approved') {
    await convertPRtoPO(requestId);
  }

  res.json({ success: true });
});
```

---

## Transaction Types Configuration

### 1. Purchase Request (PR) - PPC
```json
{
  "code": "PR",
  "name": "Purchase Request",
  "description": "Purchase request approval from PPC",
  "applicationId": 1,
  "requiresAmount": true,
  "icon": "shopping-cart",
  "category": "Procurement"
}
```

**Approval Template**:
- Step 1: Department Manager (SUPERVISORY)
- Step 2: Finance Director (ROLE: FINANCE_DIRECTOR)
- Step 3: CEO (USER: specific) - if amount > 50,000,000

### 2. BOM Approval - Engineer
```json
{
  "code": "BOM",
  "name": "Bill of Materials",
  "description": "BOM list approval from Engineer app",
  "applicationId": 2,
  "requiresAmount": false,
  "icon": "clipboard-list",
  "category": "Engineering"
}
```

**Approval Template**:
- Step 1: Engineer Manager (ROLE: ENGINEER_MANAGER)
- Step 2: Production Manager (ROLE: PRODUCTION_MANAGER)

### 3. Transfer Bank - Finance
```json
{
  "code": "BANK_TRANSFER",
  "name": "Bank Transfer",
  "description": "Bank transfer approval",
  "applicationId": 3,
  "requiresAmount": true,
  "icon": "money-check-alt",
  "category": "Finance"
}
```

**Approval Template** (SPECIFIC USERS):
- Step 1: Bu Dewi (USER: specific)
- Step 2: Bu Melvin (USER: specific)
- Both must approve (Required)

### 4. Buffer Journal HPP - Finance
```json
{
  "code": "JOURNAL_HPP",
  "name": "Buffer Journal HPP",
  "description": "HPP buffer journal approval",
  "applicationId": 3,
  "requiresAmount": true,
  "icon": "file-invoice-dollar",
  "category": "Finance"
}
```

**Approval Template**:
- Step 1: Bu Selly (USER: specific)

### 5. Invoice Date Change - Finance
```json
{
  "code": "INVOICE_DATE",
  "name": "Invoice Date Change",
  "description": "Change invoice date approval",
  "applicationId": 3,
  "requiresAmount": false,
  "icon": "calendar-alt",
  "category": "Finance"
}
```

**Approval Template**:
- Step 1: Finance Manager (ROLE: FINANCE_MANAGER)
- Step 2: Finance Director (ROLE: FINANCE_DIRECTOR)

### 6. Margin Approval - CRM/Estimator
```json
{
  "code": "MARGIN",
  "name": "Margin Approval",
  "description": "Sales margin approval",
  "applicationId": 4,
  "requiresAmount": true,
  "icon": "percentage",
  "category": "Sales"
}
```

**Approval Template** (Conditional):
- If margin < 10%: Sales Manager → Sales Director → CEO
- If margin 10-20%: Sales Manager → Sales Director
- If margin > 20%: Sales Manager only

### 7. Quotation/Value Approval - CRM/Estimator
```json
{
  "code": "QUOTATION",
  "name": "Quotation Approval",
  "description": "Sales quotation value approval",
  "applicationId": 4,
  "requiresAmount": true,
  "icon": "file-contract",
  "category": "Sales"
}
```

**Approval Template** (Amount-based):
- If amount < 100,000,000: Sales Manager
- If amount 100,000,000 - 500,000,000: Sales Manager → Sales Director
- If amount > 500,000,000: Sales Manager → Sales Director → CEO

### 8. BPO Approval - CRM
```json
{
  "code": "BPO",
  "name": "BPO Approval",
  "description": "BPO approval from CRM",
  "applicationId": 4,
  "requiresAmount": false,
  "icon": "handshake",
  "category": "Sales"
}
```

### 9. BOQ Approval - Estimator
```json
{
  "code": "BOQ",
  "name": "Bill of Quantities",
  "description": "BOQ approval for quotation (Pre-PO)",
  "applicationId": 5,
  "requiresAmount": true,
  "icon": "calculator",
  "category": "Estimation"
}
```

### 10. DJO Approval (Manual → Digital)
```json
{
  "code": "DJO",
  "name": "DJO Approval",
  "description": "DJO approval (currently manual)",
  "applicationId": 1,
  "requiresAmount": false,
  "icon": "file-signature",
  "category": "Operations"
}
```

**Question**: Apakah DJO sama dengan PO?

### 11. PO Approval (NEW)
```json
{
  "code": "PO",
  "name": "Purchase Order",
  "description": "Purchase order approval (new requirement)",
  "applicationId": 1,
  "requiresAmount": true,
  "icon": "shopping-bag",
  "category": "Procurement"
}
```

### 12. TOP Approval (NEW)
```json
{
  "code": "TOP",
  "name": "Terms of Payment",
  "description": "Payment terms approval (new requirement)",
  "applicationId": 4,
  "requiresAmount": false,
  "icon": "credit-card",
  "category": "Sales"
}
```

---

## Applications Configuration

### 1. Lite (PPC System)
```json
{
  "name": "Lite - PPC System",
  "code": "LITE_PPC",
  "description": "Production Planning & Control System",
  "baseUrl": "https://lite.iotech.my.id",
  "webhookUrl": "https://lite.iotech.my.id/api/webhook/approval",
  "apiKey": "lite-api-key-secret",
  "isActive": true
}
```

### 2. Engineer App
```json
{
  "name": "Engineer Application",
  "code": "ENG_APP",
  "description": "Engineering BOM & BOQ System",
  "baseUrl": "https://eng-app.iotech.my.id",
  "webhookUrl": "https://eng-app.iotech.my.id/api/webhook/approval",
  "apiKey": "eng-api-key-secret",
  "isActive": true
}
```

### 3. Finance System
```json
{
  "name": "Finance & Accounting",
  "code": "FINANCE",
  "description": "Finance and Accounting System",
  "baseUrl": "https://finance.iotech.my.id",
  "webhookUrl": "https://finance.iotech.my.id/api/webhook/approval",
  "apiKey": "finance-api-key-secret",
  "isActive": true
}
```

### 4. CRM System
```json
{
  "name": "CRM System",
  "code": "CRM",
  "description": "Customer Relationship Management",
  "baseUrl": "https://crm.iotech.my.id",
  "webhookUrl": "https://crm.iotech.my.id/api/webhook/approval",
  "apiKey": "crm-api-key-secret",
  "isActive": true
}
```

### 5. Estimator
```json
{
  "name": "Estimator System",
  "code": "ESTIMATOR",
  "description": "Quotation & Estimation System",
  "baseUrl": "https://estimator.iotech.my.id",
  "webhookUrl": "https://estimator.iotech.my.id/api/webhook/approval",
  "apiKey": "estimator-api-key-secret",
  "isActive": true
}
```

---

## User Roles Required

Based on approval requirements:

### Finance Roles
- **Bu Dewi** - FINANCE_APPROVER_1
- **Bu Melvin** - FINANCE_APPROVER_2
- **Bu Selly** - ACCOUNTING_MANAGER
- Finance Manager
- Finance Director

### Sales Roles
- Sales Manager
- Sales Director

### Engineering Roles
- Engineer Manager
- Production Manager

### Procurement Roles
- PPC Manager
- Procurement Manager

### Executive Roles
- CEO
- COO

---

## Questions to Clarify

1. **DJO vs PO**
   - Apakah DJO sama dengan PO?
   - Jika berbeda, apa perbedaan approval flownya?

2. **TOP (Terms of Payment)**
   - Siapa yang harus approve TOP?
   - Apakah ada aturan khusus berdasarkan payment term?

3. **PO Approval**
   - PO dari mana saja yang perlu approval?
   - Apakah berbeda antara PO dari PR vs PO dari Sales?

4. **Warehouse Approvals**
   - Approval apa yang dibutuhkan di Warehouse?
   - Stock adjustment? Transfer antar gudang?

5. **Social Media Approvals**
   - Content approval?
   - Budget approval untuk ads?

---

## Implementation Priority

### Phase 1: Replace Existing Systems (Month 1)
- ✅ PR Approval (replace https://lite.iotech.my.id/#/approval-pr/)
- ✅ BOM Approval (replace https://eng-app.iotech.my.id/#/bomapproval)
- ✅ Transfer Bank (Bu Dewi & Bu Melvin)

### Phase 2: Digitize Manual Processes (Month 2)
- ✅ DJO Approval (manual → digital)
- ✅ Buffer Journal HPP (Bu Selly)
- ✅ Invoice Date Change

### Phase 3: CRM/Sales Integration (Month 3)
- ✅ Margin Approval
- ✅ Quotation/Value Approval
- ✅ BPO Approval
- ✅ BOQ Approval

### Phase 4: New Requirements (Month 4)
- ✅ TOP Approval
- ✅ PO Approval
- ✅ Warehouse approvals (TBD)
- ✅ Social Media approvals (TBD)

---

## Success Metrics

### Technical Metrics
- ✅ All applications integrated via API
- ✅ Webhook success rate > 99%
- ✅ Average approval time < 24 hours
- ✅ System uptime > 99.9%

### Business Metrics
- ✅ Reduce manual approval time by 50%
- ✅ Complete audit trail for all approvals
- ✅ Unified reporting across all applications
- ✅ User satisfaction > 80%

---

## Next Steps

1. **Clarify Questions** (above)
2. **Create Seed Data** for IOTech-specific:
   - Transaction Types
   - Applications
   - Users & Roles
   - Approval Templates
3. **Update Database Seeder**
4. **Create Integration Guide** for each application
5. **Test with Lite PPC** (pilot)
6. **Roll out to other applications**

---

**Document Owner**: IOTech IT Team
**Last Updated**: 2025-11-14
**Status**: Requirements Gathering
