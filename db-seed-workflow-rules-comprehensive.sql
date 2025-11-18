-- =============================================
-- Matrix Authority BPM - Comprehensive Workflow Rules
-- =============================================
-- Purpose: Create comprehensive dynamic workflow rules for all scenarios
-- Date: 2025-11-18
-- Total: 30+ workflow rules covering all applications
-- =============================================

USE db_matrix_authority;

-- Clear existing workflow rules
DELETE FROM WorkflowRules;
ALTER TABLE WorkflowRules AUTO_INCREMENT = 1;

-- =============================================
-- FINANCE SYSTEM WORKFLOW RULES (Application ID: 1)
-- =============================================

INSERT INTO WorkflowRules (
  ApplicationId, RuleName, TransactionType,
  ConditionField, ConditionOperator, ConditionValue,
  TargetApprovalSteps, IsActive, Priority, CreatedAt, UpdatedAt
)
VALUES
  -- Transfer Bank Rules
  (1, 'Transfer < 50M - Single Approval', 'transfer_bank',
   'amount', '<', '50000000',
   '[{"stepNumber": 1, "userId": 2, "isParallel": false}]',
   1, 100, NOW(), NOW()),

  (1, 'Transfer 50M-100M - Parallel Approval', 'transfer_bank',
   'amount', 'BETWEEN', '50000000,100000000',
   '[{"stepNumber": 1, "userId": 2, "isParallel": true}, {"stepNumber": 1, "userId": 3, "isParallel": true}]',
   1, 90, NOW(), NOW()),

  (1, 'Transfer > 100M - Three Level', 'transfer_bank',
   'amount', '>', '100000000',
   '[{"stepNumber": 1, "userId": 2, "isParallel": false}, {"stepNumber": 2, "userId": 3, "isParallel": false}, {"stepNumber": 3, "roleCode": "CFO", "isParallel": false}]',
   1, 80, NOW(), NOW()),

  (1, 'Transfer to Blacklist Vendor - Reject', 'transfer_bank',
   'beneficiary', 'CONTAINS', 'Unknown',
   '[{"stepNumber": 1, "isAutoRejected": true, "rejectionReason": "Vendor not verified"}]',
   1, 110, NOW(), NOW()),

  -- Buffer Journal Rules
  (1, 'Buffer < 10M - Accountant Only', 'buffer_journal',
   'amount', '<', '10000000',
   '[{"stepNumber": 1, "userId": 4, "isParallel": false}]',
   1, 100, NOW(), NOW()),

  (1, 'Buffer ≥ 10M - Accountant + Manager', 'buffer_journal',
   'amount', '>=', '10000000',
   '[{"stepNumber": 1, "userId": 4, "isParallel": false}, {"stepNumber": 2, "userId": 2, "isParallel": false}]',
   1, 90, NOW(), NOW());

-- =============================================
-- CRM SYSTEM WORKFLOW RULES (Application ID: 2)
-- =============================================

INSERT INTO WorkflowRules (
  ApplicationId, RuleName, TransactionType,
  ConditionField, ConditionOperator, ConditionValue,
  TargetApprovalSteps, IsActive, Priority, CreatedAt, UpdatedAt
)
VALUES
  -- TOP (Terms of Payment) Rules
  (2, 'TOP ≤ 30 Days - Auto Approve', 'top',
   'top_days', '<=', '30',
   '[{"stepNumber": 1, "isAutoApproved": true, "autoApprovalReason": "TOP within safe limit"}]',
   1, 100, NOW(), NOW()),

  (2, 'TOP 31-60 Days - Standard Approval', 'top',
   'top_days', 'BETWEEN', '31,60',
   '[{"stepNumber": 1, "userId": 5, "isParallel": false}, {"stepNumber": 2, "userId": 2, "isParallel": false}]',
   1, 90, NOW(), NOW()),

  (2, 'TOP > 60 Days - Extended Approval', 'top',
   'top_days', '>', '60',
   '[{"stepNumber": 1, "userId": 5, "isParallel": false}, {"stepNumber": 2, "userId": 2, "isParallel": false}, {"stepNumber": 3, "userId": 3, "isParallel": false}]',
   1, 80, NOW(), NOW()),

  (2, 'TOP High Amount + Long Term - Strict', 'top',
   'amount', '>', '150000000',
   '[{"stepNumber": 1, "userId": 5, "isParallel": true}, {"stepNumber": 1, "userId": 2, "isParallel": true}, {"stepNumber": 2, "userId": 3, "isParallel": false}]',
   1, 70, NOW(), NOW()),

  -- Purchase Order Rules
  (2, 'PO < 100M - Finance Only', 'po',
   'amount', '<', '100000000',
   '[{"stepNumber": 1, "userId": 2, "isParallel": false}]',
   1, 100, NOW(), NOW()),

  (2, 'PO 100M-200M - Parallel Finance', 'po',
   'amount', 'BETWEEN', '100000000,200000000',
   '[{"stepNumber": 1, "userId": 2, "isParallel": true}, {"stepNumber": 1, "userId": 3, "isParallel": true}]',
   1, 90, NOW(), NOW()),

  (2, 'PO > 200M - Three Level with CEO', 'po',
   'amount', '>', '200000000',
   '[{"stepNumber": 1, "userId": 2, "isParallel": false}, {"stepNumber": 2, "userId": 3, "isParallel": false}, {"stepNumber": 3, "roleCode": "CEO", "isParallel": false}]',
   1, 80, NOW(), NOW()),

  -- Quotation Rules
  (2, 'Quotation < 50M - Sales Manager', 'quotation',
   'amount', '<', '50000000',
   '[{"stepNumber": 1, "userId": 5, "isParallel": false}]',
   1, 100, NOW(), NOW()),

  (2, 'Quotation ≥ 50M - Sales + Finance', 'quotation',
   'amount', '>=', '50000000',
   '[{"stepNumber": 1, "userId": 5, "isParallel": false}, {"stepNumber": 2, "userId": 2, "isParallel": false}]',
   1, 90, NOW(), NOW()),

  (2, 'Quotation High Risk Customer', 'quotation',
   'customer', 'CONTAINS', 'Risky',
   '[{"stepNumber": 1, "userId": 5, "isParallel": false}, {"stepNumber": 2, "userId": 2, "isParallel": false}, {"stepNumber": 3, "userId": 3, "isParallel": false}]',
   1, 85, NOW(), NOW());

-- =============================================
-- PPC LITE WORKFLOW RULES (Application ID: 3)
-- =============================================

INSERT INTO WorkflowRules (
  ApplicationId, RuleName, TransactionType,
  ConditionField, ConditionOperator, ConditionValue,
  TargetApprovalSteps, IsActive, Priority, CreatedAt, UpdatedAt
)
VALUES
  -- Purchase Request Rules
  (3, 'PR < 15M - Finance Manager', 'purchase_request',
   'total_estimate', '<', '15000000',
   '[{"stepNumber": 1, "userId": 2, "isParallel": false}]',
   1, 100, NOW(), NOW()),

  (3, 'PR 15M-30M - Finance Manager + Director', 'purchase_request',
   'total_estimate', 'BETWEEN', '15000000,30000000',
   '[{"stepNumber": 1, "userId": 2, "isParallel": false}, {"stepNumber": 2, "userId": 3, "isParallel": false}]',
   1, 90, NOW(), NOW()),

  (3, 'PR > 30M - Parallel Directors', 'purchase_request',
   'total_estimate', '>', '30000000',
   '[{"stepNumber": 1, "userId": 2, "isParallel": true}, {"stepNumber": 1, "userId": 3, "isParallel": true}, {"stepNumber": 2, "roleCode": "CEO", "isParallel": false}]',
   1, 80, NOW(), NOW()),

  (3, 'PR Urgent - Fast Track', 'purchase_request',
   'required_date', '<=', 'TODAY+7',
   '[{"stepNumber": 1, "userId": 2, "isParallel": false}]',
   1, 110, NOW(), NOW());

-- =============================================
-- ENGINEER APP WORKFLOW RULES (Application ID: 4)
-- =============================================

INSERT INTO WorkflowRules (
  ApplicationId, RuleName, TransactionType,
  ConditionField, ConditionOperator, ConditionValue,
  TargetApprovalSteps, IsActive, Priority, CreatedAt, UpdatedAt
)
VALUES
  -- BOM (Bill of Materials) Rules
  (4, 'BOM < 5M - Finance Director', 'bom',
   'estimated_cost', '<', '5000000',
   '[{"stepNumber": 1, "userId": 3, "isParallel": false}]',
   1, 100, NOW(), NOW()),

  (4, 'BOM ≥ 5M - Parallel Approval', 'bom',
   'estimated_cost', '>=', '5000000',
   '[{"stepNumber": 1, "userId": 2, "isParallel": true}, {"stepNumber": 1, "userId": 3, "isParallel": true}]',
   1, 90, NOW(), NOW()),

  -- Engineering Change Notice Rules
  (4, 'ECN Low Impact - Finance Director', 'engineering_change',
   'impact', '=', 'Low',
   '[{"stepNumber": 1, "userId": 3, "isParallel": false}]',
   1, 100, NOW(), NOW()),

  (4, 'ECN Medium Impact - Two Level', 'engineering_change',
   'impact', '=', 'Medium',
   '[{"stepNumber": 1, "userId": 3, "isParallel": false}, {"stepNumber": 2, "roleCode": "TECH_DIRECTOR", "isParallel": false}]',
   1, 90, NOW(), NOW()),

  (4, 'ECN High Impact - Multi Level', 'engineering_change',
   'impact', '=', 'High',
   '[{"stepNumber": 1, "userId": 3, "isParallel": false}, {"stepNumber": 2, "roleCode": "TECH_DIRECTOR", "isParallel": false}, {"stepNumber": 3, "roleCode": "CEO", "isParallel": false}]',
   1, 80, NOW(), NOW());

-- =============================================
-- WAREHOUSE SYSTEM WORKFLOW RULES (Application ID: 5)
-- =============================================

INSERT INTO WorkflowRules (
  ApplicationId, RuleName, TransactionType,
  ConditionField, ConditionOperator, ConditionValue,
  TargetApprovalSteps, IsActive, Priority, CreatedAt, UpdatedAt
)
VALUES
  -- Goods Issue Rules
  (5, 'GI < 10M - Purchasing Manager', 'goods_issue',
   'total_value', '<', '10000000',
   '[{"stepNumber": 1, "userId": 7, "isParallel": false}]',
   1, 100, NOW(), NOW()),

  (5, 'GI ≥ 10M - Purchasing + Finance', 'goods_issue',
   'total_value', '>=', '10000000',
   '[{"stepNumber": 1, "userId": 7, "isParallel": false}, {"stepNumber": 2, "userId": 2, "isParallel": false}]',
   1, 90, NOW(), NOW()),

  -- Goods Receipt Rules
  (5, 'GR Standard - Purchasing Manager', 'goods_receipt',
   'total_value', '<', '20000000',
   '[{"stepNumber": 1, "userId": 7, "isParallel": false}]',
   1, 100, NOW(), NOW()),

  -- Stock Transfer Rules
  (5, 'ST < 20M - Purchasing Only', 'stock_transfer',
   'total_value', '<', '20000000',
   '[{"stepNumber": 1, "userId": 7, "isParallel": false}]',
   1, 100, NOW(), NOW()),

  (5, 'ST ≥ 20M - Purchasing + Finance', 'stock_transfer',
   'total_value', '>=', '20000000',
   '[{"stepNumber": 1, "userId": 7, "isParallel": false}, {"stepNumber": 2, "userId": 2, "isParallel": false}]',
   1, 90, NOW(), NOW());

-- =============================================
-- SOCIAL MEDIA WORKFLOW RULES (Application ID: 6)
-- =============================================

INSERT INTO WorkflowRules (
  ApplicationId, RuleName, TransactionType,
  ConditionField, ConditionOperator, ConditionValue,
  TargetApprovalSteps, IsActive, Priority, CreatedAt, UpdatedAt
)
VALUES
  -- Campaign Rules
  (6, 'Campaign < 30M - Finance Manager', 'campaign',
   'budget', '<', '30000000',
   '[{"stepNumber": 1, "userId": 2, "isParallel": false}]',
   1, 100, NOW(), NOW()),

  (6, 'Campaign 30M-50M - Manager + Director', 'campaign',
   'budget', 'BETWEEN', '30000000,50000000',
   '[{"stepNumber": 1, "userId": 2, "isParallel": false}, {"stepNumber": 2, "userId": 3, "isParallel": false}]',
   1, 90, NOW(), NOW()),

  (6, 'Campaign > 50M - Parallel + CEO', 'campaign',
   'budget', '>', '50000000',
   '[{"stepNumber": 1, "userId": 2, "isParallel": true}, {"stepNumber": 1, "userId": 3, "isParallel": true}, {"stepNumber": 2, "roleCode": "CEO", "isParallel": false}]',
   1, 80, NOW(), NOW()),

  (6, 'Campaign Long Duration - Extended Approval', 'campaign',
   'duration_days', '>', '60',
   '[{"stepNumber": 1, "userId": 2, "isParallel": false}, {"stepNumber": 2, "userId": 3, "isParallel": false}]',
   1, 85, NOW(), NOW()),

  -- Boost Post Rules
  (6, 'Boost < 5M - Auto Approve', 'boost_post',
   'budget', '<', '5000000',
   '[{"stepNumber": 1, "isAutoApproved": true, "autoApprovalReason": "Small boost budget"}]',
   1, 100, NOW(), NOW()),

  (6, 'Boost ≥ 5M - Finance Manager', 'boost_post',
   'budget', '>=', '5000000',
   '[{"stepNumber": 1, "userId": 2, "isParallel": false}]',
   1, 90, NOW(), NOW());

-- =============================================
-- SUMMARY
-- =============================================

SELECT '========================================' AS '';
SELECT 'COMPREHENSIVE WORKFLOW RULES CREATED!' AS Status;
SELECT '========================================' AS '';

SELECT 'Total Workflow Rules:' AS Info, COUNT(*) AS Count FROM WorkflowRules;

SELECT '========================================' AS '';
SELECT 'RULES BY APPLICATION:' AS '';
SELECT '========================================' AS '';

SELECT
  app.ApplicationName,
  COUNT(wr.Id) AS RuleCount
FROM WorkflowRules wr
JOIN Applications app ON wr.ApplicationId = app.Id
GROUP BY app.Id, app.ApplicationName
ORDER BY app.Id;

SELECT '========================================' AS '';
SELECT 'RULES BY TRANSACTION TYPE:' AS '';
SELECT '========================================' AS '';

SELECT
  TransactionType,
  COUNT(*) AS RuleCount
FROM WorkflowRules
GROUP BY TransactionType
ORDER BY RuleCount DESC;

SELECT '========================================' AS '';
SELECT 'WORKFLOW RULES DATA READY!' AS '';
SELECT '========================================' AS '';
