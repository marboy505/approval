-- =============================================
-- Matrix Authority BPM - Comprehensive Approval Data for ALL Users
-- =============================================
-- Purpose: Create comprehensive approval requests covering ALL 10 users
-- Date: 2025-11-18
-- Total: 40+ approval requests with varied statuses
-- =============================================

USE db_matrix_authority;

-- =============================================
-- APPROVAL REQUESTS (40+ requests covering all users)
-- =============================================

INSERT INTO ApprovalRequests (
  ApplicationId,
  ExternalRequestId,
  TransactionType,
  RequestData,
  RequestorUserId,
  Status,
  CreatedAt,
  UpdatedAt
)
VALUES
  -- ====================================
  -- FINANCE SYSTEM REQUESTS (Bu Selly = UserId 4)
  -- ====================================

  -- Transfer Bank Approvals (Pending) - 5 requests
  (1, 'TRF-2025-001', 'transfer_bank',
   '{"amount": 50000000, "from_account": "BCA 1234567890", "to_account": "Mandiri 0987654321", "description": "Vendor payment for raw materials", "beneficiary": "PT. Supplier ABC"}',
   4, 'pending', DATE_SUB(NOW(), INTERVAL 2 HOUR), DATE_SUB(NOW(), INTERVAL 2 HOUR)),

  (1, 'TRF-2025-002', 'transfer_bank',
   '{"amount": 75000000, "from_account": "BCA 1234567890", "to_account": "BNI 1122334455", "description": "Employee salary payment - January 2025", "beneficiary": "Payroll"}',
   4, 'pending', DATE_SUB(NOW(), INTERVAL 5 HOUR), DATE_SUB(NOW(), INTERVAL 5 HOUR)),

  (1, 'TRF-2025-003', 'transfer_bank',
   '{"amount": 25000000, "from_account": "BCA 1234567890", "to_account": "Mandiri 9988776655", "description": "Utility bills payment Q1 2025", "beneficiary": "PLN & PDAM"}',
   4, 'pending', DATE_SUB(NOW(), INTERVAL 1 DAY), DATE_SUB(NOW(), INTERVAL 1 DAY)),

  (1, 'TRF-2025-004', 'transfer_bank',
   '{"amount": 120000000, "from_account": "BCA 1234567890", "to_account": "CIMB 5566778899", "description": "Marketing campaign budget Q1", "beneficiary": "Digital Agency XYZ"}',
   4, 'pending', DATE_SUB(NOW(), INTERVAL 8 HOUR), DATE_SUB(NOW(), INTERVAL 8 HOUR)),

  (1, 'TRF-2025-005', 'transfer_bank',
   '{"amount": 35000000, "from_account": "BCA 1234567890", "to_account": "Permata 3344556677", "description": "Office renovation phase 2", "beneficiary": "PT. Construction Pro"}',
   4, 'pending', DATE_SUB(NOW(), INTERVAL 3 DAY), DATE_SUB(NOW(), INTERVAL 3 DAY)),

  -- Buffer Journal Approvals (Mixed status) - 4 requests
  (1, 'BUF-2025-001', 'buffer_journal',
   '{"journal_no": "JRN-2025-001", "amount": 15000000, "description": "Adjustment for inventory variance Q4 2024", "account_debit": "5100-Raw Materials", "account_credit": "7200-Cost Variance"}',
   4, 'pending', DATE_SUB(NOW(), INTERVAL 3 HOUR), DATE_SUB(NOW(), INTERVAL 3 HOUR)),

  (1, 'BUF-2025-002', 'buffer_journal',
   '{"journal_no": "JRN-2025-002", "amount": 8500000, "description": "Depreciation adjustment for machinery", "account_debit": "6300-Depreciation", "account_credit": "1500-Fixed Assets"}',
   4, 'pending', DATE_SUB(NOW(), INTERVAL 1 DAY), DATE_SUB(NOW(), INTERVAL 1 DAY)),

  (1, 'BUF-2024-099', 'buffer_journal',
   '{"journal_no": "JRN-2024-099", "amount": 12000000, "description": "Year-end adjustment approved", "account_debit": "5100-Raw Materials", "account_credit": "7200-Cost Variance"}',
   4, 'approved', DATE_SUB(NOW(), INTERVAL 8 DAY), DATE_SUB(NOW(), INTERVAL 8 DAY)),

  (1, 'BUF-2024-098', 'buffer_journal',
   '{"journal_no": "JRN-2024-098", "amount": 20000000, "description": "Incorrect adjustment - needs revision", "account_debit": "5100-Raw Materials", "account_credit": "7200-Cost Variance"}',
   4, 'rejected', DATE_SUB(NOW(), INTERVAL 10 DAY), DATE_SUB(NOW(), INTERVAL 10 DAY)),

  -- Transfer Bank (Completed - for history) - 3 requests
  (1, 'TRF-2024-099', 'transfer_bank',
   '{"amount": 30000000, "from_account": "BCA 1234567890", "to_account": "Mandiri 5544332211", "description": "Office equipment purchase", "beneficiary": "PT. Office Supplies"}',
   4, 'approved', DATE_SUB(NOW(), INTERVAL 5 DAY), DATE_SUB(NOW(), INTERVAL 5 DAY)),

  (1, 'TRF-2024-098', 'transfer_bank',
   '{"amount": 45000000, "from_account": "BCA 1234567890", "to_account": "BNI 6677889900", "description": "December 2024 salary payment", "beneficiary": "Payroll"}',
   4, 'approved', DATE_SUB(NOW(), INTERVAL 7 DAY), DATE_SUB(NOW(), INTERVAL 7 DAY)),

  (1, 'TRF-2024-097', 'transfer_bank',
   '{"amount": 95000000, "from_account": "BCA 1234567890", "to_account": "Mandiri 1231231234", "description": "Large payment without proper approval", "beneficiary": "Unknown Vendor"}',
   4, 'rejected', DATE_SUB(NOW(), INTERVAL 12 DAY), DATE_SUB(NOW(), INTERVAL 12 DAY)),

  -- ====================================
  -- CRM SYSTEM REQUESTS
  -- ====================================

  -- Jane Smith (Sales Rep - UserId 6) - 5 requests
  (2, 'TOP-2025-001', 'top',
   '{"customer": "PT. Customer XYZ", "quotation_no": "QT-2025-001", "amount": 150000000, "top_days": 45, "items": ["Product A", "Product B"], "sales_rep": "Jane Smith"}',
   6, 'pending', DATE_SUB(NOW(), INTERVAL 6 HOUR), DATE_SUB(NOW(), INTERVAL 6 HOUR)),

  (2, 'TOP-2025-002', 'top',
   '{"customer": "CV. Retail Partners", "quotation_no": "QT-2025-002", "amount": 85000000, "top_days": 30, "items": ["Product C", "Product D"], "sales_rep": "Jane Smith"}',
   6, 'pending', DATE_SUB(NOW(), INTERVAL 12 HOUR), DATE_SUB(NOW(), INTERVAL 12 HOUR)),

  (2, 'QT-2025-001', 'quotation',
   '{"customer": "PT. New Customer", "quotation_no": "QT-2025-003", "amount": 65000000, "items": ["Product E"], "sales_rep": "Jane Smith"}',
   6, 'pending', DATE_SUB(NOW(), INTERVAL 2 DAY), DATE_SUB(NOW(), INTERVAL 2 DAY)),

  (2, 'TOP-2024-099', 'top',
   '{"customer": "PT. Loyal Customer", "quotation_no": "QT-2024-099", "amount": 100000000, "top_days": 30, "items": ["Product X"], "sales_rep": "Jane Smith"}',
   6, 'approved', DATE_SUB(NOW(), INTERVAL 7 DAY), DATE_SUB(NOW(), INTERVAL 7 DAY)),

  (2, 'TOP-2024-098', 'top',
   '{"customer": "CV. Risky Client", "quotation_no": "QT-2024-098", "amount": 200000000, "top_days": 90, "items": ["Product Y"], "sales_rep": "Jane Smith"}',
   6, 'rejected', DATE_SUB(NOW(), INTERVAL 15 DAY), DATE_SUB(NOW(), INTERVAL 15 DAY)),

  -- John Doe (Sales Manager - UserId 5) - 6 requests
  (2, 'TOP-2025-003', 'top',
   '{"customer": "CV. Retail Group", "quotation_no": "QT-2025-004", "amount": 80000000, "top_days": 60, "items": ["Product C"], "sales_rep": "John Doe"}',
   5, 'pending', DATE_SUB(NOW(), INTERVAL 1 DAY), DATE_SUB(NOW(), INTERVAL 1 DAY)),

  (2, 'PO-2025-001', 'po',
   '{"po_no": "PO-2025-001", "customer": "PT. Big Buyer", "amount": 250000000, "items_count": 15, "delivery_date": "2025-12-01", "sales_rep": "John Doe"}',
   5, 'pending', DATE_SUB(NOW(), INTERVAL 4 HOUR), DATE_SUB(NOW(), INTERVAL 4 HOUR)),

  (2, 'PO-2025-002', 'po',
   '{"po_no": "PO-2025-002", "customer": "PT. Manufacturing Co", "amount": 180000000, "items_count": 12, "delivery_date": "2025-11-25", "sales_rep": "John Doe"}',
   5, 'pending', DATE_SUB(NOW(), INTERVAL 18 HOUR), DATE_SUB(NOW(), INTERVAL 18 HOUR)),

  (2, 'QT-2025-002', 'quotation',
   '{"customer": "PT. Enterprise Client", "quotation_no": "QT-2025-005", "amount": 350000000, "items": ["Product F", "Product G", "Product H"], "sales_rep": "John Doe"}',
   5, 'pending', DATE_SUB(NOW(), INTERVAL 4 DAY), DATE_SUB(NOW(), INTERVAL 4 DAY)),

  (2, 'PO-2024-098', 'po',
   '{"po_no": "PO-2024-098", "customer": "CV. Small Buyer", "amount": 50000000, "items_count": 5, "delivery_date": "2024-11-15", "sales_rep": "John Doe"}',
   5, 'approved', DATE_SUB(NOW(), INTERVAL 10 DAY), DATE_SUB(NOW(), INTERVAL 10 DAY)),

  (2, 'PO-2024-097', 'po',
   '{"po_no": "PO-2024-097", "customer": "PT. Cancelled Order", "amount": 120000000, "items_count": 8, "delivery_date": "2024-11-01", "sales_rep": "John Doe"}',
   5, 'rejected', DATE_SUB(NOW(), INTERVAL 14 DAY), DATE_SUB(NOW(), INTERVAL 14 DAY)),

  -- ====================================
  -- PPC LITE REQUESTS (Mike Purchasing - UserId 7)
  -- ====================================

  (3, 'PR-2025-001', 'purchase_request',
   '{"pr_no": "PR-2025-001", "items": [{"item": "Steel Plate", "qty": 500, "unit": "kg", "estimated_price": 25000}], "total_estimate": 12500000, "required_date": "2025-12-15", "department": "Production"}',
   7, 'pending', DATE_SUB(NOW(), INTERVAL 2 DAY), DATE_SUB(NOW(), INTERVAL 2 DAY)),

  (3, 'PR-2025-002', 'purchase_request',
   '{"pr_no": "PR-2025-002", "items": [{"item": "Aluminum Sheet", "qty": 300, "unit": "kg", "estimated_price": 35000}], "total_estimate": 10500000, "required_date": "2025-12-10", "department": "Production"}',
   7, 'pending', DATE_SUB(NOW(), INTERVAL 5 HOUR), DATE_SUB(NOW(), INTERVAL 5 HOUR)),

  (3, 'PR-2025-003', 'purchase_request',
   '{"pr_no": "PR-2025-003", "items": [{"item": "Industrial Tools Set", "qty": 15, "unit": "set", "estimated_price": 2500000}], "total_estimate": 37500000, "required_date": "2025-12-20", "department": "Maintenance"}',
   7, 'pending', DATE_SUB(NOW(), INTERVAL 1 DAY), DATE_SUB(NOW(), INTERVAL 1 DAY)),

  (3, 'PR-2024-099', 'purchase_request',
   '{"pr_no": "PR-2024-099", "items": [{"item": "Office Supplies", "qty": 100, "unit": "pack", "estimated_price": 150000}], "total_estimate": 15000000, "required_date": "2024-11-30", "department": "Admin"}',
   7, 'approved', DATE_SUB(NOW(), INTERVAL 6 DAY), DATE_SUB(NOW(), INTERVAL 6 DAY)),

  (3, 'PR-2024-098', 'purchase_request',
   '{"pr_no": "PR-2024-098", "items": [{"item": "Expensive Tool", "qty": 10, "unit": "pcs", "estimated_price": 5000000}], "total_estimate": 50000000, "required_date": "2024-11-01", "department": "Production"}',
   7, 'rejected', DATE_SUB(NOW(), INTERVAL 12 DAY), DATE_SUB(NOW(), INTERVAL 12 DAY)),

  -- ====================================
  -- ENGINEER APP REQUESTS (David Lee - UserId 8)
  -- ====================================

  (4, 'BOM-2025-001', 'bom',
   '{"bom_no": "BOM-2025-001", "product": "Product Z - Ver 2.0", "components_count": 25, "estimated_cost": 5000000, "engineer": "David Lee"}',
   8, 'pending', DATE_SUB(NOW(), INTERVAL 10 HOUR), DATE_SUB(NOW(), INTERVAL 10 HOUR)),

  (4, 'BOM-2025-002', 'bom',
   '{"bom_no": "BOM-2025-002", "product": "Product Alpha - Ver 1.5", "components_count": 18, "estimated_cost": 3500000, "engineer": "David Lee"}',
   8, 'pending', DATE_SUB(NOW(), INTERVAL 1 DAY), DATE_SUB(NOW(), INTERVAL 1 DAY)),

  (4, 'ECN-2025-001', 'engineering_change',
   '{"ecn_no": "ECN-2025-001", "product": "Product Beta", "change_description": "Update material specifications", "impact": "Medium", "estimated_cost": 2000000, "engineer": "David Lee"}',
   8, 'pending', DATE_SUB(NOW(), INTERVAL 3 HOUR), DATE_SUB(NOW(), INTERVAL 3 HOUR)),

  (4, 'BOM-2024-099', 'bom',
   '{"bom_no": "BOM-2024-099", "product": "Product Classic", "components_count": 20, "estimated_cost": 4000000, "engineer": "David Lee"}',
   8, 'approved', DATE_SUB(NOW(), INTERVAL 9 DAY), DATE_SUB(NOW(), INTERVAL 9 DAY)),

  (4, 'ECN-2024-099', 'engineering_change',
   '{"ecn_no": "ECN-2024-099", "product": "Product Gamma", "change_description": "Major redesign - too costly", "impact": "High", "estimated_cost": 15000000, "engineer": "David Lee"}',
   8, 'rejected', DATE_SUB(NOW(), INTERVAL 11 DAY), DATE_SUB(NOW(), INTERVAL 11 DAY)),

  -- ====================================
  -- WAREHOUSE SYSTEM REQUESTS (Sarah Chen - UserId 9)
  -- ====================================

  (5, 'GI-2025-001', 'goods_issue',
   '{"gi_no": "GI-2025-001", "department": "Production", "items": [{"item": "Steel Plate", "qty": 200, "unit": "kg"}], "total_value": 5000000, "requested_by": "Sarah Chen"}',
   9, 'pending', DATE_SUB(NOW(), INTERVAL 4 HOUR), DATE_SUB(NOW(), INTERVAL 4 HOUR)),

  (5, 'GR-2025-001', 'goods_receipt',
   '{"gr_no": "GR-2025-001", "supplier": "PT. Material Supplier", "items": [{"item": "Aluminum Sheet", "qty": 500, "unit": "kg"}], "total_value": 17500000, "received_by": "Sarah Chen"}',
   9, 'pending', DATE_SUB(NOW(), INTERVAL 7 HOUR), DATE_SUB(NOW(), INTERVAL 7 HOUR)),

  (5, 'ST-2025-001', 'stock_transfer',
   '{"st_no": "ST-2025-001", "from_warehouse": "Main WH", "to_warehouse": "Factory WH", "items": [{"item": "Product A", "qty": 100, "unit": "pcs"}], "total_value": 25000000, "requested_by": "Sarah Chen"}',
   9, 'pending', DATE_SUB(NOW(), INTERVAL 2 DAY), DATE_SUB(NOW(), INTERVAL 2 DAY)),

  (5, 'GI-2024-099', 'goods_issue',
   '{"gi_no": "GI-2024-099", "department": "Sales", "items": [{"item": "Product B", "qty": 50, "unit": "pcs"}], "total_value": 15000000, "requested_by": "Sarah Chen"}',
   9, 'approved', DATE_SUB(NOW(), INTERVAL 6 DAY), DATE_SUB(NOW(), INTERVAL 6 DAY)),

  (5, 'ST-2024-099', 'stock_transfer',
   '{"st_no": "ST-2024-099", "from_warehouse": "Main WH", "to_warehouse": "Branch WH", "items": [{"item": "Product C", "qty": 200, "unit": "pcs"}], "total_value": 40000000, "requested_by": "Sarah Chen"}',
   9, 'rejected', DATE_SUB(NOW(), INTERVAL 13 DAY), DATE_SUB(NOW(), INTERVAL 13 DAY)),

  -- ====================================
  -- SOCIAL MEDIA REQUESTS (Lisa Wong - UserId 10)
  -- ====================================

  (6, 'CAMP-2025-001', 'campaign',
   '{"campaign_no": "CAMP-2025-001", "campaign_name": "Chinese New Year 2025", "budget": 35000000, "duration_days": 30, "platforms": ["Facebook", "Instagram", "TikTok"], "manager": "Lisa Wong"}',
   10, 'pending', DATE_SUB(NOW(), INTERVAL 5 HOUR), DATE_SUB(NOW(), INTERVAL 5 HOUR)),

  (6, 'CAMP-2025-002', 'campaign',
   '{"campaign_no": "CAMP-2025-002", "campaign_name": "Product Launch Q1", "budget": 50000000, "duration_days": 45, "platforms": ["Facebook", "Instagram", "YouTube"], "manager": "Lisa Wong"}',
   10, 'pending', DATE_SUB(NOW(), INTERVAL 1 DAY), DATE_SUB(NOW(), INTERVAL 1 DAY)),

  (6, 'BOOST-2025-001', 'boost_post',
   '{"boost_no": "BOOST-2025-001", "post_title": "New Product Announcement", "budget": 5000000, "duration_days": 7, "target_audience": "Age 25-45, Indonesia", "manager": "Lisa Wong"}',
   10, 'pending', DATE_SUB(NOW(), INTERVAL 8 HOUR), DATE_SUB(NOW(), INTERVAL 8 HOUR)),

  (6, 'CAMP-2024-099', 'campaign',
   '{"campaign_no": "CAMP-2024-099", "campaign_name": "Year End Sale 2024", "budget": 40000000, "duration_days": 30, "platforms": ["All Platforms"], "manager": "Lisa Wong"}',
   10, 'approved', DATE_SUB(NOW(), INTERVAL 8 DAY), DATE_SUB(NOW(), INTERVAL 8 DAY)),

  (6, 'BOOST-2024-099', 'boost_post',
   '{"boost_no": "BOOST-2024-099", "post_title": "Failed Campaign Test", "budget": 10000000, "duration_days": 14, "target_audience": "Too broad", "manager": "Lisa Wong"}',
   10, 'rejected', DATE_SUB(NOW(), INTERVAL 16 DAY), DATE_SUB(NOW(), INTERVAL 16 DAY));

-- =============================================
-- APPROVAL STEP INSTANCES - PENDING TASKS
-- =============================================

-- ====================================
-- FINANCE: Transfer Bank Requests
-- ====================================

-- TRF-2025-001: Parallel approval (Bu Dewi & Bu Melvin) - Both pending
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  IsParallelStep, ParallelLogic, CreatedAt, UpdatedAt
)
VALUES
  (1, 1, 2, 'pending', 1, 'ALL_REQUIRED', DATE_SUB(NOW(), INTERVAL 2 HOUR), DATE_SUB(NOW(), INTERVAL 2 HOUR)),
  (1, 1, 3, 'pending', 1, 'ALL_REQUIRED', DATE_SUB(NOW(), INTERVAL 2 HOUR), DATE_SUB(NOW(), INTERVAL 2 HOUR));

-- TRF-2025-002: Parallel approval - Bu Dewi approved, Bu Melvin pending
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  ApprovedAt, Comments, IsParallelStep, ParallelLogic, CreatedAt, UpdatedAt
)
VALUES
  (2, 1, 2, 'approved', DATE_SUB(NOW(), INTERVAL 3 HOUR), 'Approved - Payroll verified', 1, 'ALL_REQUIRED', DATE_SUB(NOW(), INTERVAL 5 HOUR), DATE_SUB(NOW(), INTERVAL 3 HOUR)),
  (2, 1, 3, 'pending', NULL, NULL, 1, 'ALL_REQUIRED', DATE_SUB(NOW(), INTERVAL 5 HOUR), DATE_SUB(NOW(), INTERVAL 5 HOUR));

-- TRF-2025-003: Parallel approval - Both pending
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  IsParallelStep, ParallelLogic, CreatedAt, UpdatedAt
)
VALUES
  (3, 1, 2, 'pending', 1, 'ALL_REQUIRED', DATE_SUB(NOW(), INTERVAL 1 DAY), DATE_SUB(NOW(), INTERVAL 1 DAY)),
  (3, 1, 3, 'pending', 1, 'ALL_REQUIRED', DATE_SUB(NOW(), INTERVAL 1 DAY), DATE_SUB(NOW(), INTERVAL 1 DAY));

-- TRF-2025-004: High value - 3 step approval (Bu Dewi → Bu Melvin → CFO)
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (4, 1, 2, 'pending', 0, DATE_SUB(NOW(), INTERVAL 8 HOUR), DATE_SUB(NOW(), INTERVAL 8 HOUR));

-- TRF-2025-005: Bu Dewi approved, now at Bu Melvin
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  ApprovedAt, Comments, IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (5, 1, 2, 'approved', DATE_SUB(NOW(), INTERVAL 3 DAY), 'Approved - Renovation budget OK', 0, DATE_SUB(NOW(), INTERVAL 3 DAY), DATE_SUB(NOW(), INTERVAL 3 DAY)),
  (5, 2, 3, 'pending', NULL, NULL, 0, DATE_SUB(NOW(), INTERVAL 3 DAY), DATE_SUB(NOW(), INTERVAL 3 DAY));

-- ====================================
-- FINANCE: Buffer Journal Requests
-- ====================================

-- BUF-2025-001: Bu Selly (Accountant) approval
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (6, 1, 4, 'pending', 0, DATE_SUB(NOW(), INTERVAL 3 HOUR), DATE_SUB(NOW(), INTERVAL 3 HOUR));

-- BUF-2025-002: Bu Selly approval
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (7, 1, 4, 'pending', 0, DATE_SUB(NOW(), INTERVAL 1 DAY), DATE_SUB(NOW(), INTERVAL 1 DAY));

-- ====================================
-- CRM: Jane Smith (Sales Rep) Requests
-- ====================================

-- TOP-2025-001: John (Sales Manager) approval
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (13, 1, 5, 'pending', 0, DATE_SUB(NOW(), INTERVAL 6 HOUR), DATE_SUB(NOW(), INTERVAL 6 HOUR));

-- TOP-2025-002: John (Sales Manager) approved, now at Bu Dewi (Finance)
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  ApprovedAt, Comments, IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (14, 1, 5, 'approved', DATE_SUB(NOW(), INTERVAL 10 HOUR), 'Approved - Good customer', 0, DATE_SUB(NOW(), INTERVAL 12 HOUR), DATE_SUB(NOW(), INTERVAL 10 HOUR)),
  (14, 2, 2, 'pending', NULL, NULL, 0, DATE_SUB(NOW(), INTERVAL 10 HOUR), DATE_SUB(NOW(), INTERVAL 10 HOUR));

-- QT-2025-001: John (Sales Manager) approval
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (15, 1, 5, 'pending', 0, DATE_SUB(NOW(), INTERVAL 2 DAY), DATE_SUB(NOW(), INTERVAL 2 DAY));

-- ====================================
-- CRM: John Doe (Sales Manager) Requests
-- ====================================

-- TOP-2025-003: Bu Dewi (Finance) approval
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (18, 1, 2, 'pending', 0, DATE_SUB(NOW(), INTERVAL 1 DAY), DATE_SUB(NOW(), INTERVAL 1 DAY));

-- PO-2025-001: Bu Dewi approval (high value)
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (19, 1, 2, 'pending', 0, DATE_SUB(NOW(), INTERVAL 4 HOUR), DATE_SUB(NOW(), INTERVAL 4 HOUR));

-- PO-2025-002: Bu Dewi approval
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (20, 1, 2, 'pending', 0, DATE_SUB(NOW(), INTERVAL 18 HOUR), DATE_SUB(NOW(), INTERVAL 18 HOUR));

-- QT-2025-002: Very high value - Parallel Bu Dewi & Bu Melvin
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  IsParallelStep, ParallelLogic, CreatedAt, UpdatedAt
)
VALUES
  (21, 1, 2, 'pending', 1, 'ALL_REQUIRED', DATE_SUB(NOW(), INTERVAL 4 DAY), DATE_SUB(NOW(), INTERVAL 4 DAY)),
  (21, 1, 3, 'pending', 1, 'ALL_REQUIRED', DATE_SUB(NOW(), INTERVAL 4 DAY), DATE_SUB(NOW(), INTERVAL 4 DAY));

-- ====================================
-- PPC: Mike Purchasing Requests
-- ====================================

-- PR-2025-001: Bu Dewi (Finance) approval
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (24, 1, 2, 'pending', 0, DATE_SUB(NOW(), INTERVAL 2 DAY), DATE_SUB(NOW(), INTERVAL 2 DAY));

-- PR-2025-002: Bu Dewi approval
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (25, 1, 2, 'pending', 0, DATE_SUB(NOW(), INTERVAL 5 HOUR), DATE_SUB(NOW(), INTERVAL 5 HOUR));

-- PR-2025-003: High value - Bu Dewi approved, now at Bu Melvin
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  ApprovedAt, Comments, IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (26, 1, 2, 'approved', DATE_SUB(NOW(), INTERVAL 1 DAY), 'Approved - Tools needed', 0, DATE_SUB(NOW(), INTERVAL 1 DAY), DATE_SUB(NOW(), INTERVAL 1 DAY)),
  (26, 2, 3, 'pending', NULL, NULL, 0, DATE_SUB(NOW(), INTERVAL 1 DAY), DATE_SUB(NOW(), INTERVAL 1 DAY));

-- ====================================
-- ENGINEER: David Lee Requests
-- ====================================

-- BOM-2025-001: David (Engineering Manager) needs approval from Bu Melvin
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (29, 1, 3, 'pending', 0, DATE_SUB(NOW(), INTERVAL 10 HOUR), DATE_SUB(NOW(), INTERVAL 10 HOUR));

-- BOM-2025-002: Bu Melvin approval
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (30, 1, 3, 'pending', 0, DATE_SUB(NOW(), INTERVAL 1 DAY), DATE_SUB(NOW(), INTERVAL 1 DAY));

-- ECN-2025-001: Bu Melvin approval
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (31, 1, 3, 'pending', 0, DATE_SUB(NOW(), INTERVAL 3 HOUR), DATE_SUB(NOW(), INTERVAL 3 HOUR));

-- ====================================
-- WAREHOUSE: Sarah Chen Requests
-- ====================================

-- GI-2025-001: Mike (Purchasing Manager) approval
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (34, 1, 7, 'pending', 0, DATE_SUB(NOW(), INTERVAL 4 HOUR), DATE_SUB(NOW(), INTERVAL 4 HOUR));

-- GR-2025-001: Mike approval
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (35, 1, 7, 'pending', 0, DATE_SUB(NOW(), INTERVAL 7 HOUR), DATE_SUB(NOW(), INTERVAL 7 HOUR));

-- ST-2025-001: Mike approved, now at Bu Dewi (Finance)
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  ApprovedAt, Comments, IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (36, 1, 7, 'approved', DATE_SUB(NOW(), INTERVAL 2 DAY), 'Approved - Stock transfer OK', 0, DATE_SUB(NOW(), INTERVAL 2 DAY), DATE_SUB(NOW(), INTERVAL 2 DAY)),
  (36, 2, 2, 'pending', NULL, NULL, 0, DATE_SUB(NOW(), INTERVAL 2 DAY), DATE_SUB(NOW(), INTERVAL 2 DAY));

-- ====================================
-- SOCIAL MEDIA: Lisa Wong Requests
-- ====================================

-- CAMP-2025-001: Bu Dewi (Finance) approval
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (39, 1, 2, 'pending', 0, DATE_SUB(NOW(), INTERVAL 5 HOUR), DATE_SUB(NOW(), INTERVAL 5 HOUR));

-- CAMP-2025-002: High budget - Bu Dewi approved, now at Bu Melvin
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  ApprovedAt, Comments, IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (40, 1, 2, 'approved', DATE_SUB(NOW(), INTERVAL 1 DAY), 'Approved - Q1 campaign budget', 0, DATE_SUB(NOW(), INTERVAL 1 DAY), DATE_SUB(NOW(), INTERVAL 1 DAY)),
  (40, 2, 3, 'pending', NULL, NULL, 0, DATE_SUB(NOW(), INTERVAL 1 DAY), DATE_SUB(NOW(), INTERVAL 1 DAY));

-- BOOST-2025-001: Bu Dewi approval (small budget)
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (41, 1, 2, 'pending', 0, DATE_SUB(NOW(), INTERVAL 8 HOUR), DATE_SUB(NOW(), INTERVAL 8 HOUR));

-- =============================================
-- COMPLETED APPROVAL STEP INSTANCES (For History)
-- =============================================

-- BUF-2024-099 (Approved by Bu Selly)
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  ApprovedAt, Comments, IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (8, 1, 4, 'approved', DATE_SUB(NOW(), INTERVAL 8 DAY), 'Approved - Year-end adjustment', 0, DATE_SUB(NOW(), INTERVAL 8 DAY), DATE_SUB(NOW(), INTERVAL 8 DAY));

-- BUF-2024-098 (Rejected by Bu Selly)
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  RejectedAt, Comments, IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (9, 1, 4, 'rejected', DATE_SUB(NOW(), INTERVAL 10 DAY), 'Rejected - Needs proper documentation', 0, DATE_SUB(NOW(), INTERVAL 10 DAY), DATE_SUB(NOW(), INTERVAL 10 DAY));

-- TRF-2024-099 (Approved - Parallel Bu Dewi & Bu Melvin)
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  ApprovedAt, Comments, IsParallelStep, ParallelLogic, CreatedAt, UpdatedAt
)
VALUES
  (10, 1, 2, 'approved', DATE_SUB(NOW(), INTERVAL 5 DAY), 'Approved', 1, 'ALL_REQUIRED', DATE_SUB(NOW(), INTERVAL 5 DAY), DATE_SUB(NOW(), INTERVAL 5 DAY)),
  (10, 1, 3, 'approved', DATE_SUB(NOW(), INTERVAL 5 DAY), 'Approved', 1, 'ALL_REQUIRED', DATE_SUB(NOW(), INTERVAL 5 DAY), DATE_SUB(NOW(), INTERVAL 5 DAY));

-- TRF-2024-098 (Approved - Parallel)
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  ApprovedAt, Comments, IsParallelStep, ParallelLogic, CreatedAt, UpdatedAt
)
VALUES
  (11, 1, 2, 'approved', DATE_SUB(NOW(), INTERVAL 7 DAY), 'Approved', 1, 'ALL_REQUIRED', DATE_SUB(NOW(), INTERVAL 7 DAY), DATE_SUB(NOW(), INTERVAL 7 DAY)),
  (11, 1, 3, 'approved', DATE_SUB(NOW(), INTERVAL 7 DAY), 'Approved', 1, 'ALL_REQUIRED', DATE_SUB(NOW(), INTERVAL 7 DAY), DATE_SUB(NOW(), INTERVAL 7 DAY));

-- TRF-2024-097 (Rejected by Bu Melvin)
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  RejectedAt, Comments, IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (12, 1, 3, 'rejected', DATE_SUB(NOW(), INTERVAL 12 DAY), 'Rejected - Unknown vendor, needs verification', 0, DATE_SUB(NOW(), INTERVAL 12 DAY), DATE_SUB(NOW(), INTERVAL 12 DAY));

-- TOP-2024-099 (Jane Smith - Approved)
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  ApprovedAt, Comments, IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (16, 1, 5, 'approved', DATE_SUB(NOW(), INTERVAL 7 DAY), 'Approved', 0, DATE_SUB(NOW(), INTERVAL 7 DAY), DATE_SUB(NOW(), INTERVAL 7 DAY)),
  (16, 2, 2, 'approved', DATE_SUB(NOW(), INTERVAL 7 DAY), 'Approved', 0, DATE_SUB(NOW(), INTERVAL 7 DAY), DATE_SUB(NOW(), INTERVAL 7 DAY));

-- TOP-2024-098 (Jane Smith - Rejected by John)
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  RejectedAt, Comments, IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (17, 1, 5, 'rejected', DATE_SUB(NOW(), INTERVAL 15 DAY), 'Rejected - TOP 90 days too risky for new customer', 0, DATE_SUB(NOW(), INTERVAL 15 DAY), DATE_SUB(NOW(), INTERVAL 15 DAY));

-- PO-2024-098 (John Doe - Approved)
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  ApprovedAt, Comments, IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (22, 1, 2, 'approved', DATE_SUB(NOW(), INTERVAL 10 DAY), 'Approved', 0, DATE_SUB(NOW(), INTERVAL 10 DAY), DATE_SUB(NOW(), INTERVAL 10 DAY));

-- PO-2024-097 (John Doe - Rejected by Bu Dewi)
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  RejectedAt, Comments, IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (23, 1, 2, 'rejected', DATE_SUB(NOW(), INTERVAL 14 DAY), 'Rejected - Customer cancelled, no longer needed', 0, DATE_SUB(NOW(), INTERVAL 14 DAY), DATE_SUB(NOW(), INTERVAL 14 DAY));

-- PR-2024-099 (Mike - Approved by Bu Dewi)
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  ApprovedAt, Comments, IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (27, 1, 2, 'approved', DATE_SUB(NOW(), INTERVAL 6 DAY), 'Approved', 0, DATE_SUB(NOW(), INTERVAL 6 DAY), DATE_SUB(NOW(), INTERVAL 6 DAY));

-- PR-2024-098 (Mike - Rejected by Bu Melvin)
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  RejectedAt, Comments, IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (28, 1, 3, 'rejected', DATE_SUB(NOW(), INTERVAL 12 DAY), 'Rejected - Budget exceeded, needs director approval', 0, DATE_SUB(NOW(), INTERVAL 12 DAY), DATE_SUB(NOW(), INTERVAL 12 DAY));

-- BOM-2024-099 (David - Approved by Bu Melvin)
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  ApprovedAt, Comments, IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (32, 1, 3, 'approved', DATE_SUB(NOW(), INTERVAL 9 DAY), 'Approved', 0, DATE_SUB(NOW(), INTERVAL 9 DAY), DATE_SUB(NOW(), INTERVAL 9 DAY));

-- ECN-2024-099 (David - Rejected by Bu Melvin)
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  RejectedAt, Comments, IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (33, 1, 3, 'rejected', DATE_SUB(NOW(), INTERVAL 11 DAY), 'Rejected - Redesign cost too high, needs optimization', 0, DATE_SUB(NOW(), INTERVAL 11 DAY), DATE_SUB(NOW(), INTERVAL 11 DAY));

-- GI-2024-099 (Sarah - Approved by Mike)
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  ApprovedAt, Comments, IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (37, 1, 7, 'approved', DATE_SUB(NOW(), INTERVAL 6 DAY), 'Approved - Goods issue for sales', 0, DATE_SUB(NOW(), INTERVAL 6 DAY), DATE_SUB(NOW(), INTERVAL 6 DAY));

-- ST-2024-099 (Sarah - Rejected by Mike)
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  RejectedAt, Comments, IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (38, 1, 7, 'rejected', DATE_SUB(NOW(), INTERVAL 13 DAY), 'Rejected - Branch warehouse at capacity', 0, DATE_SUB(NOW(), INTERVAL 13 DAY), DATE_SUB(NOW(), INTERVAL 13 DAY));

-- CAMP-2024-099 (Lisa - Approved by Bu Dewi & Bu Melvin)
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  ApprovedAt, Comments, IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (42, 1, 2, 'approved', DATE_SUB(NOW(), INTERVAL 8 DAY), 'Approved', 0, DATE_SUB(NOW(), INTERVAL 8 DAY), DATE_SUB(NOW(), INTERVAL 8 DAY)),
  (42, 2, 3, 'approved', DATE_SUB(NOW(), INTERVAL 8 DAY), 'Approved', 0, DATE_SUB(NOW(), INTERVAL 8 DAY), DATE_SUB(NOW(), INTERVAL 8 DAY));

-- BOOST-2024-099 (Lisa - Rejected by Bu Dewi)
INSERT INTO ApprovalStepInstances (
  ApprovalRequestId, StepNumber, ApproverUserId, Status,
  RejectedAt, Comments, IsParallelStep, CreatedAt, UpdatedAt
)
VALUES
  (43, 1, 2, 'rejected', DATE_SUB(NOW(), INTERVAL 16 DAY), 'Rejected - Target audience too broad, needs refinement', 0, DATE_SUB(NOW(), INTERVAL 16 DAY), DATE_SUB(NOW(), INTERVAL 16 DAY));

-- =============================================
-- SUMMARY & VERIFICATION
-- =============================================

SELECT '========================================' AS '';
SELECT 'COMPREHENSIVE APPROVAL DATA CREATED!' AS Status;
SELECT '========================================' AS '';

SELECT 'Total Approval Requests Created:' AS Info, COUNT(*) AS Count FROM ApprovalRequests;
SELECT 'Total Step Instances Created:' AS Info, COUNT(*) AS Count FROM ApprovalStepInstances;

SELECT '========================================' AS '';
SELECT 'BREAKDOWN BY STATUS:' AS '';
SELECT '========================================' AS '';

SELECT Status, COUNT(*) AS Count
FROM ApprovalRequests
GROUP BY Status
ORDER BY Status;

SELECT '========================================' AS '';
SELECT 'PENDING TASKS BY USER:' AS '';
SELECT '========================================' AS '';

SELECT
  u.FullName AS Approver,
  u.Position,
  COUNT(asi.Id) AS PendingTasks
FROM ApprovalStepInstances asi
JOIN Users u ON asi.ApproverUserId = u.Id
WHERE asi.Status = 'pending'
GROUP BY u.Id, u.FullName, u.Position
ORDER BY PendingTasks DESC;

SELECT '========================================' AS '';
SELECT 'REQUESTS BY REQUESTOR:' AS '';
SELECT '========================================' AS '';

SELECT
  u.FullName AS Requestor,
  u.Position,
  COUNT(ar.Id) AS TotalRequests,
  SUM(CASE WHEN ar.Status = 'pending' THEN 1 ELSE 0 END) AS Pending,
  SUM(CASE WHEN ar.Status = 'approved' THEN 1 ELSE 0 END) AS Approved,
  SUM(CASE WHEN ar.Status = 'rejected' THEN 1 ELSE 0 END) AS Rejected
FROM ApprovalRequests ar
JOIN Users u ON ar.RequestorUserId = u.Id
GROUP BY u.Id, u.FullName, u.Position
ORDER BY TotalRequests DESC;

SELECT '========================================' AS '';
SELECT 'SAMPLE PENDING TASKS (FOR VERIFICATION):' AS '';
SELECT '========================================' AS '';

SELECT
  ar.ExternalRequestId,
  app.ApplicationName,
  req.FullName AS Requester,
  apr.FullName AS AssignedTo,
  asi.StepNumber,
  asi.Status,
  ar.CreatedAt
FROM ApprovalStepInstances asi
JOIN ApprovalRequests ar ON asi.ApprovalRequestId = ar.Id
JOIN Applications app ON ar.ApplicationId = app.Id
JOIN Users req ON ar.RequestorUserId = req.Id
JOIN Users apr ON asi.ApproverUserId = apr.Id
WHERE asi.Status = 'pending'
ORDER BY ar.CreatedAt DESC
LIMIT 10;

SELECT '========================================' AS '';
SELECT 'DATABASE SEEDING COMPLETE!' AS '';
SELECT '========================================' AS '';
SELECT 'You can now login and see tasks for each user:' AS '';
SELECT '  - admin / admin123 = See ALL tasks' AS '';
SELECT '  - dewi.finance / admin123 = See tasks assigned to Bu Dewi' AS '';
SELECT '  - melvin.finance / admin123 = See tasks assigned to Bu Melvin' AS '';
SELECT '  - selly.finance / admin123 = See tasks assigned to Bu Selly' AS '';
SELECT '  - john.sales / admin123 = See tasks assigned to John' AS '';
SELECT '  - jane.sales / admin123 = See tasks from Jane (requestor view)' AS '';
SELECT '  - mike.purchasing / admin123 = See tasks assigned to Mike' AS '';
SELECT '  - david.engineer / admin123 = See requests from David (requestor view)' AS '';
SELECT '  - sarah.warehouse / admin123 = See requests from Sarah (requestor view)' AS '';
SELECT '  - lisa.marketing / admin123 = See requests from Lisa (requestor view)' AS '';
SELECT '========================================' AS '';
