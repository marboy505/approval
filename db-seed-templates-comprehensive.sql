-- =============================================
-- Matrix Authority BPM - Comprehensive Approval Templates
-- =============================================
-- Purpose: Create comprehensive approval templates for all transaction types
-- Date: 2025-11-18
-- Total: 20 templates covering all applications and scenarios
-- =============================================

USE db_matrix_authority;

-- Clear existing templates and steps
DELETE FROM ApprovalTemplateSteps;
DELETE FROM ApprovalTemplates;

-- Reset auto-increment
ALTER TABLE ApprovalTemplates AUTO_INCREMENT = 1;
ALTER TABLE ApprovalTemplateSteps AUTO_INCREMENT = 1;

-- =============================================
-- FINANCE SYSTEM TEMPLATES (Application ID: 1)
-- =============================================

-- Template 1: Transfer Bank - Small Amount (< 50M)
INSERT INTO ApprovalTemplates (ApplicationId, TemplateName, Description, IsActive, CreatedAt, UpdatedAt)
VALUES (1, 'Transfer Bank - Small Amount', 'Approval for bank transfers below Rp 50M - Single approval', 1, NOW(), NOW());

SET @template1_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverUserId, ApproverRole, Required, IsParallel, CreatedAt, UpdatedAt)
VALUES
  (@template1_id, 1, 2, NULL, 1, 0, NOW(), NOW()); -- Bu Dewi (Finance Manager)

-- Template 2: Transfer Bank - Medium Amount (50M - 100M)
INSERT INTO ApprovalTemplates (ApplicationId, TemplateName, Description, IsActive, CreatedAt, UpdatedAt)
VALUES (1, 'Transfer Bank - Medium Amount', 'Approval for bank transfers Rp 50M-100M - Parallel approval', 1, NOW(), NOW());

SET @template2_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverUserId, ApproverRole, Required, IsParallel, CreatedAt, UpdatedAt)
VALUES
  (@template2_id, 1, 2, NULL, 1, 1, NOW(), NOW()), -- Bu Dewi (parallel)
  (@template2_id, 1, 3, NULL, 1, 1, NOW(), NOW()); -- Bu Melvin (parallel)

-- Template 3: Transfer Bank - Large Amount (> 100M)
INSERT INTO ApprovalTemplates (ApplicationId, TemplateName, Description, IsActive, CreatedAt, UpdatedAt)
VALUES (1, 'Transfer Bank - Large Amount', 'Approval for bank transfers above Rp 100M - Three-level approval', 1, NOW(), NOW());

SET @template3_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverUserId, ApproverRole, Required, IsParallel, CreatedAt, UpdatedAt)
VALUES
  (@template3_id, 1, 2, NULL, 1, 0, NOW(), NOW()), -- Bu Dewi
  (@template3_id, 2, 3, NULL, 1, 0, NOW(), NOW()), -- Bu Melvin
  (@template3_id, 3, NULL, 'CFO', 1, 0, NOW(), NOW()); -- CFO Role

-- Template 4: Buffer Journal - Standard
INSERT INTO ApprovalTemplates (ApplicationId, TemplateName, Description, IsActive, CreatedAt, UpdatedAt)
VALUES (1, 'Buffer Journal - Standard', 'Approval for buffer journal entries - Accountant approval', 1, NOW(), NOW());

SET @template4_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverUserId, ApproverRole, Required, IsParallel, CreatedAt, UpdatedAt)
VALUES
  (@template4_id, 1, 4, NULL, 1, 0, NOW(), NOW()); -- Bu Selly (Accountant)

-- Template 5: Buffer Journal - High Impact
INSERT INTO ApprovalTemplates (ApplicationId, TemplateName, Description, IsActive, CreatedAt, UpdatedAt)
VALUES (1, 'Buffer Journal - High Impact', 'Approval for high-impact buffer journals - Two-level approval', 1, NOW(), NOW());

SET @template5_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverUserId, ApproverRole, Required, IsParallel, CreatedAt, UpdatedAt)
VALUES
  (@template5_id, 1, 4, NULL, 1, 0, NOW(), NOW()), -- Bu Selly
  (@template5_id, 2, 2, NULL, 1, 0, NOW(), NOW()); -- Bu Dewi

-- =============================================
-- CRM SYSTEM TEMPLATES (Application ID: 2)
-- =============================================

-- Template 6: TOP - Standard (≤ 30 days)
INSERT INTO ApprovalTemplates (ApplicationId, TemplateName, Description, IsActive, CreatedAt, UpdatedAt)
VALUES (2, 'TOP - Standard (≤30 days)', 'Term of Payment approval for 30 days or less - Sales Manager only', 1, NOW(), NOW());

SET @template6_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverUserId, ApproverRole, Required, IsParallel, CreatedAt, UpdatedAt)
VALUES
  (@template6_id, 1, 5, NULL, 1, 0, NOW(), NOW()); -- John (Sales Manager)

-- Template 7: TOP - Extended (31-60 days)
INSERT INTO ApprovalTemplates (ApplicationId, TemplateName, Description, IsActive, CreatedAt, UpdatedAt)
VALUES (2, 'TOP - Extended (31-60 days)', 'Term of Payment 31-60 days - Sales + Finance approval', 1, NOW(), NOW());

SET @template7_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverUserId, ApproverRole, Required, IsParallel, CreatedAt, UpdatedAt)
VALUES
  (@template7_id, 1, 5, NULL, 1, 0, NOW(), NOW()), -- John
  (@template7_id, 2, 2, NULL, 1, 0, NOW(), NOW()); -- Bu Dewi

-- Template 8: TOP - Risky (> 60 days)
INSERT INTO ApprovalTemplates (ApplicationId, TemplateName, Description, IsActive, CreatedAt, UpdatedAt)
VALUES (2, 'TOP - Risky (>60 days)', 'Term of Payment over 60 days - Three-level approval', 1, NOW(), NOW());

SET @template8_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverUserId, ApproverRole, Required, IsParallel, CreatedAt, UpdatedAt)
VALUES
  (@template8_id, 1, 5, NULL, 1, 0, NOW(), NOW()), -- John
  (@template8_id, 2, 2, NULL, 1, 0, NOW(), NOW()), -- Bu Dewi
  (@template8_id, 3, 3, NULL, 1, 0, NOW(), NOW()); -- Bu Melvin

-- Template 9: Purchase Order - Standard (< 100M)
INSERT INTO ApprovalTemplates (ApplicationId, TemplateName, Description, IsActive, CreatedAt, UpdatedAt)
VALUES (2, 'Purchase Order - Standard', 'PO approval below Rp 100M - Finance approval', 1, NOW(), NOW());

SET @template9_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverUserId, ApproverRole, Required, IsParallel, CreatedAt, UpdatedAt)
VALUES
  (@template9_id, 1, 2, NULL, 1, 0, NOW(), NOW()); -- Bu Dewi

-- Template 10: Purchase Order - Large (≥ 100M)
INSERT INTO ApprovalTemplates (ApplicationId, TemplateName, Description, IsActive, CreatedAt, UpdatedAt)
VALUES (2, 'Purchase Order - Large', 'PO approval Rp 100M or more - Parallel Finance Directors', 1, NOW(), NOW());

SET @template10_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverUserId, ApproverRole, Required, IsParallel, CreatedAt, UpdatedAt)
VALUES
  (@template10_id, 1, 2, NULL, 1, 1, NOW(), NOW()), -- Bu Dewi (parallel)
  (@template10_id, 1, 3, NULL, 1, 1, NOW(), NOW()); -- Bu Melvin (parallel)

-- Template 11: Quotation - Standard
INSERT INTO ApprovalTemplates (ApplicationId, TemplateName, Description, IsActive, CreatedAt, UpdatedAt)
VALUES (2, 'Quotation - Standard', 'Standard quotation approval - Sales Manager', 1, NOW(), NOW());

SET @template11_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverUserId, ApproverRole, Required, IsParallel, CreatedAt, UpdatedAt)
VALUES
  (@template11_id, 1, 5, NULL, 1, 0, NOW(), NOW()); -- John

-- =============================================
-- PPC LITE TEMPLATES (Application ID: 3)
-- =============================================

-- Template 12: Purchase Request - Small (< 20M)
INSERT INTO ApprovalTemplates (ApplicationId, TemplateName, Description, IsActive, CreatedAt, UpdatedAt)
VALUES (3, 'Purchase Request - Small', 'PR approval below Rp 20M - Finance Manager', 1, NOW(), NOW());

SET @template12_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverUserId, ApproverRole, Required, IsParallel, CreatedAt, UpdatedAt)
VALUES
  (@template12_id, 1, 2, NULL, 1, 0, NOW(), NOW()); -- Bu Dewi

-- Template 13: Purchase Request - Large (≥ 20M)
INSERT INTO ApprovalTemplates (ApplicationId, TemplateName, Description, IsActive, CreatedAt, UpdatedAt)
VALUES (3, 'Purchase Request - Large', 'PR approval Rp 20M or more - Two-level approval', 1, NOW(), NOW());

SET @template13_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverUserId, ApproverRole, Required, IsParallel, CreatedAt, UpdatedAt)
VALUES
  (@template13_id, 1, 2, NULL, 1, 0, NOW(), NOW()), -- Bu Dewi
  (@template13_id, 2, 3, NULL, 1, 0, NOW(), NOW()); -- Bu Melvin

-- =============================================
-- ENGINEER APP TEMPLATES (Application ID: 4)
-- =============================================

-- Template 14: BOM - Standard
INSERT INTO ApprovalTemplates (ApplicationId, TemplateName, Description, IsActive, CreatedAt, UpdatedAt)
VALUES (4, 'BOM - Standard', 'Bill of Materials approval - Finance Director review', 1, NOW(), NOW());

SET @template14_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverUserId, ApproverRole, Required, IsParallel, CreatedAt, UpdatedAt)
VALUES
  (@template14_id, 1, 3, NULL, 1, 0, NOW(), NOW()); -- Bu Melvin

-- Template 15: Engineering Change Notice (ECN)
INSERT INTO ApprovalTemplates (ApplicationId, TemplateName, Description, IsActive, CreatedAt, UpdatedAt)
VALUES (4, 'Engineering Change Notice', 'ECN approval for design/material changes - Finance Director', 1, NOW(), NOW());

SET @template15_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverUserId, ApproverRole, Required, IsParallel, CreatedAt, UpdatedAt)
VALUES
  (@template15_id, 1, 3, NULL, 1, 0, NOW(), NOW()); -- Bu Melvin

-- =============================================
-- WAREHOUSE SYSTEM TEMPLATES (Application ID: 5)
-- =============================================

-- Template 16: Goods Issue - Standard
INSERT INTO ApprovalTemplates (ApplicationId, TemplateName, Description, IsActive, CreatedAt, UpdatedAt)
VALUES (5, 'Goods Issue - Standard', 'Goods issue approval - Purchasing Manager', 1, NOW(), NOW());

SET @template16_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverUserId, ApproverRole, Required, IsParallel, CreatedAt, UpdatedAt)
VALUES
  (@template16_id, 1, 7, NULL, 1, 0, NOW(), NOW()); -- Mike

-- Template 17: Stock Transfer - High Value
INSERT INTO ApprovalTemplates (ApplicationId, TemplateName, Description, IsActive, CreatedAt, UpdatedAt)
VALUES (5, 'Stock Transfer - High Value', 'Stock transfer approval - Purchasing + Finance', 1, NOW(), NOW());

SET @template17_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverUserId, ApproverRole, Required, IsParallel, CreatedAt, UpdatedAt)
VALUES
  (@template17_id, 1, 7, NULL, 1, 0, NOW(), NOW()), -- Mike
  (@template17_id, 2, 2, NULL, 1, 0, NOW(), NOW()); -- Bu Dewi

-- =============================================
-- SOCIAL MEDIA TEMPLATES (Application ID: 6)
-- =============================================

-- Template 18: Marketing Campaign - Small (< 30M)
INSERT INTO ApprovalTemplates (ApplicationId, TemplateName, Description, IsActive, CreatedAt, UpdatedAt)
VALUES (6, 'Marketing Campaign - Small', 'Campaign budget below Rp 30M - Finance Manager', 1, NOW(), NOW());

SET @template18_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverUserId, ApproverRole, Required, IsParallel, CreatedAt, UpdatedAt)
VALUES
  (@template18_id, 1, 2, NULL, 1, 0, NOW(), NOW()); -- Bu Dewi

-- Template 19: Marketing Campaign - Large (≥ 30M)
INSERT INTO ApprovalTemplates (ApplicationId, TemplateName, Description, IsActive, CreatedAt, UpdatedAt)
VALUES (6, 'Marketing Campaign - Large', 'Campaign budget Rp 30M or more - Two-level approval', 1, NOW(), NOW());

SET @template19_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverUserId, ApproverRole, Required, IsParallel, CreatedAt, UpdatedAt)
VALUES
  (@template19_id, 1, 2, NULL, 1, 0, NOW(), NOW()), -- Bu Dewi
  (@template19_id, 2, 3, NULL, 1, 0, NOW(), NOW()); -- Bu Melvin

-- Template 20: Boost Post - Quick Approval
INSERT INTO ApprovalTemplates (ApplicationId, TemplateName, Description, IsActive, CreatedAt, UpdatedAt)
VALUES (6, 'Boost Post - Quick', 'Quick approval for social media boost - Finance Manager', 1, NOW(), NOW());

SET @template20_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverUserId, ApproverRole, Required, IsParallel, CreatedAt, UpdatedAt)
VALUES
  (@template20_id, 1, 2, NULL, 1, 0, NOW(), NOW()); -- Bu Dewi

-- =============================================
-- SUMMARY
-- =============================================

SELECT '========================================' AS '';
SELECT 'COMPREHENSIVE TEMPLATES CREATED!' AS Status;
SELECT '========================================' AS '';

SELECT 'Total Templates Created:' AS Info, COUNT(*) AS Count FROM ApprovalTemplates;
SELECT 'Total Template Steps Created:' AS Info, COUNT(*) AS Count FROM ApprovalTemplateSteps;

SELECT '========================================' AS '';
SELECT 'TEMPLATES BY APPLICATION:' AS '';
SELECT '========================================' AS '';

SELECT
  app.ApplicationName,
  COUNT(t.Id) AS TemplateCount
FROM ApprovalTemplates t
JOIN Applications app ON t.ApplicationId = app.Id
GROUP BY app.Id, app.ApplicationName
ORDER BY app.Id;

SELECT '========================================' AS '';
SELECT 'TEMPLATE DETAILS:' AS '';
SELECT '========================================' AS '';

SELECT
  t.Id,
  app.ApplicationName,
  t.TemplateName,
  COUNT(s.Id) AS Steps
FROM ApprovalTemplates t
JOIN Applications app ON t.ApplicationId = app.Id
LEFT JOIN ApprovalTemplateSteps s ON t.Id = s.TemplateId
GROUP BY t.Id, app.ApplicationName, t.TemplateName
ORDER BY t.Id;

SELECT '========================================' AS '';
SELECT 'TEMPLATES DATA READY!' AS '';
SELECT '========================================' AS '';
