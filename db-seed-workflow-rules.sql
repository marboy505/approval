-- =============================================
-- Matrix Authority BPM - Workflow Rules Seed Data
-- =============================================
-- Purpose: Create dynamic workflow rules for conditional approvals
-- Date: 2025-11-18
-- =============================================

USE db_matrix_authority;

-- =============================================
-- WORKFLOW RULES
-- =============================================

INSERT INTO WorkflowRules (
  ApplicationId,
  RuleName,
  TransactionType,
  ConditionField,
  ConditionOperator,
  ConditionValue,
  TargetApprovalSteps,
  IsActive,
  Priority,
  CreatedAt,
  UpdatedAt
)
VALUES
  -- =============================================
  -- CRM: TOP (Terms of Payment) Rules
  -- =============================================

  -- Rule 1: TOP ≤ 30 days → Auto Approve
  (2, 'TOP ≤ 30 Days - Auto Approve', 'top',
   'top_days', '<=', '30',
   '[{"stepNumber": 1, "isAutoApproved": true, "autoApprovalReason": "TOP within safe limit"}]',
   1, 100, NOW(), NOW()),

  -- Rule 2: TOP 31-60 days → Sales Manager + Finance Manager
  (2, 'TOP 31-60 Days - Standard Approval', 'top',
   'top_days', 'BETWEEN', '31,60',
   '[{"stepNumber": 1, "roleCode": "SALES_MANAGER", "isParallel": false}, {"stepNumber": 2, "roleCode": "FIN_MANAGER", "isParallel": false}]',
   1, 90, NOW(), NOW()),

  -- Rule 3: TOP > 60 days → Sales Manager + Finance Manager + Finance Director
  (2, 'TOP > 60 Days - Extended Approval', 'top',
   'top_days', '>', '60',
   '[{"stepNumber": 1, "roleCode": "SALES_MANAGER", "isParallel": false}, {"stepNumber": 2, "roleCode": "FIN_MANAGER", "isParallel": false}, {"stepNumber": 3, "roleCode": "FIN_DIRECTOR", "isParallel": false}]',
   1, 80, NOW(), NOW()),

  -- =============================================
  -- CRM: PO (Purchase Order) Rules
  -- =============================================

  -- Rule 4: PO Amount ≤ 50 Million → Sales Manager only
  (2, 'PO ≤ 50M - Sales Manager', 'po',
   'amount', '<=', '50000000',
   '[{"stepNumber": 1, "roleCode": "SALES_MANAGER", "isParallel": false}]',
   1, 100, NOW(), NOW()),

  -- Rule 5: PO Amount 50M - 100M → Sales Manager + Finance Manager
  (2, 'PO 50M-100M - Standard Approval', 'po',
   'amount', 'BETWEEN', '50000001,100000000',
   '[{"stepNumber": 1, "roleCode": "SALES_MANAGER", "isParallel": false}, {"stepNumber": 2, "roleCode": "FIN_MANAGER", "isParallel": false}]',
   1, 90, NOW(), NOW()),

  -- Rule 6: PO Amount > 100M → Sales Manager + Finance Manager + Sales Director + Finance Director
  (2, 'PO > 100M - High Value Approval', 'po',
   'amount', '>', '100000000',
   '[{"stepNumber": 1, "roleCode": "SALES_MANAGER", "isParallel": false}, {"stepNumber": 2, "roleCode": "FIN_MANAGER", "isParallel": false}, {"stepNumber": 3, "roleCode": "SALES_DIRECTOR", "isParallel": true, "parallelLogic": "ALL_REQUIRED"}, {"stepNumber": 3, "roleCode": "FIN_DIRECTOR", "isParallel": true, "parallelLogic": "ALL_REQUIRED"}]',
   1, 80, NOW(), NOW()),

  -- =============================================
  -- CRM: Margin Rules
  -- =============================================

  -- Rule 7: Margin ≥ 20% → Auto Approve
  (2, 'Margin ≥ 20% - Auto Approve', 'margin',
   'margin_percentage', '>=', '20',
   '[{"stepNumber": 1, "isAutoApproved": true, "autoApprovalReason": "Margin within acceptable range"}]',
   1, 100, NOW(), NOW()),

  -- Rule 8: Margin 10-19% → Sales Manager
  (2, 'Margin 10-19% - Sales Manager', 'margin',
   'margin_percentage', 'BETWEEN', '10,19',
   '[{"stepNumber": 1, "roleCode": "SALES_MANAGER", "isParallel": false}]',
   1, 90, NOW(), NOW()),

  -- Rule 9: Margin < 10% → Sales Manager + Finance Manager + Sales Director
  (2, 'Margin < 10% - High Risk Approval', 'margin',
   'margin_percentage', '<', '10',
   '[{"stepNumber": 1, "roleCode": "SALES_MANAGER", "isParallel": false}, {"stepNumber": 2, "roleCode": "FIN_MANAGER", "isParallel": false}, {"stepNumber": 3, "roleCode": "SALES_DIRECTOR", "isParallel": false}]',
   1, 80, NOW(), NOW()),

  -- =============================================
  -- PPC: Purchase Request Rules
  -- =============================================

  -- Rule 10: PR Amount ≤ 10 Million → Purchasing Manager
  (3, 'PR ≤ 10M - Purchasing Manager', 'purchase_request',
   'total_estimate', '<=', '10000000',
   '[{"stepNumber": 1, "roleCode": "PUR_MANAGER", "isParallel": false}]',
   1, 100, NOW(), NOW()),

  -- Rule 11: PR Amount 10M-50M → Purchasing Manager + Finance Manager
  (3, 'PR 10M-50M - Standard Approval', 'purchase_request',
   'total_estimate', 'BETWEEN', '10000001,50000000',
   '[{"stepNumber": 1, "roleCode": "PUR_MANAGER", "isParallel": false}, {"stepNumber": 2, "roleCode": "FIN_MANAGER", "isParallel": false}]',
   1, 90, NOW(), NOW()),

  -- Rule 12: PR Amount > 50M → Purchasing Manager + Finance Manager + Purchasing Director
  (3, 'PR > 50M - High Value Approval', 'purchase_request',
   'total_estimate', '>', '50000000',
   '[{"stepNumber": 1, "roleCode": "PUR_MANAGER", "isParallel": false}, {"stepNumber": 2, "roleCode": "FIN_MANAGER", "isParallel": false}, {"stepNumber": 3, "roleCode": "PUR_DIRECTOR", "isParallel": false}]',
   1, 80, NOW(), NOW()),

  -- =============================================
  -- Engineer: BOM Rules
  -- =============================================

  -- Rule 13: BOM Cost ≤ 5M → Engineering Manager
  (4, 'BOM ≤ 5M - Engineering Manager', 'bom',
   'estimated_cost', '<=', '5000000',
   '[{"stepNumber": 1, "roleCode": "ENG_MANAGER", "isParallel": false}]',
   1, 100, NOW(), NOW()),

  -- Rule 14: BOM Cost > 5M → Engineering Manager + Production Manager
  (4, 'BOM > 5M - Dual Approval', 'bom',
   'estimated_cost', '>', '5000000',
   '[{"stepNumber": 1, "roleCode": "ENG_MANAGER", "isParallel": true, "parallelLogic": "ALL_REQUIRED"}, {"stepNumber": 1, "roleCode": "PROD_MANAGER", "isParallel": true, "parallelLogic": "ALL_REQUIRED"}]',
   1, 90, NOW(), NOW()),

  -- =============================================
  -- Warehouse: Stock Request Rules
  -- =============================================

  -- Rule 15: Stock Request < 1M → Auto Approve
  (5, 'Stock Request < 1M - Auto Approve', 'stock_request',
   'estimated_value', '<', '1000000',
   '[{"stepNumber": 1, "isAutoApproved": true, "autoApprovalReason": "Low value stock request"}]',
   1, 100, NOW(), NOW()),

  -- Rule 16: Stock Request ≥ 1M → Warehouse Manager
  (5, 'Stock Request ≥ 1M - Manager Approval', 'stock_request',
   'estimated_value', '>=', '1000000',
   '[{"stepNumber": 1, "roleCode": "WHS_MANAGER", "isParallel": false}]',
   1, 90, NOW(), NOW()),

  -- =============================================
  -- Social Media: Content Approval Rules
  -- =============================================

  -- Rule 17: Regular Content → Social Media Manager
  (6, 'Regular Content - Manager Approval', 'social_media_post',
   'post_type', '=', 'regular',
   '[{"stepNumber": 1, "roleCode": "SOC_MANAGER", "isParallel": false}]',
   1, 100, NOW(), NOW()),

  -- Rule 18: Campaign Content → Social Media Manager + Marketing Manager
  (6, 'Campaign Content - Dual Approval', 'social_media_post',
   'post_type', '=', 'campaign',
   '[{"stepNumber": 1, "roleCode": "SOC_MANAGER", "isParallel": false}, {"stepNumber": 2, "roleCode": "MKT_MANAGER", "isParallel": false}]',
   1, 90, NOW(), NOW());

-- Display results
SELECT 'Workflow Rules seeded successfully!' AS Status;
SELECT COUNT(*) AS TotalRules FROM WorkflowRules;
SELECT
  Id,
  ApplicationId,
  RuleName,
  TransactionType,
  ConditionField,
  ConditionOperator,
  ConditionValue,
  Priority,
  IsActive
FROM WorkflowRules
ORDER BY ApplicationId, Priority DESC;
