-- =====================================================
-- Matrix Authority - Approval Templates Seed Data
-- Templates untuk: CRM, Finance, PPC, Engineer
-- =====================================================

-- Cek apakah users sudah ada, jika belum buat sample users
INSERT INTO Users (Username, Email, PasswordHash, FullName, Position, Department, IsActive, CreatedAt, UpdatedAt)
VALUES
    ('bu.dewi', 'dewi@company.com', '$2a$11$dummyhash', 'Bu Dewi', 'Finance Manager', 'Finance', TRUE, NOW(), NOW()),
    ('bu.melvin', 'melvin@company.com', '$2a$11$dummyhash', 'Bu Melvin', 'Finance Director', 'Finance', TRUE, NOW(), NOW()),
    ('bu.selly', 'selly@company.com', '$2a$11$dummyhash', 'Bu Selly', 'Accountant', 'Finance', TRUE, NOW(), NOW()),
    ('manager.crm', 'crm.manager@company.com', '$2a$11$dummyhash', 'CRM Manager', 'Manager', 'CRM', TRUE, NOW(), NOW()),
    ('director.sales', 'director@company.com', '$2a$11$dummyhash', 'Sales Director', 'Director', 'Sales', TRUE, NOW(), NOW()),
    ('manager.ppc', 'ppc.manager@company.com', '$2a$11$dummyhash', 'PPC Manager', 'Manager', 'PPC', TRUE, NOW(), NOW()),
    ('manager.engineer', 'eng.manager@company.com', '$2a$11$dummyhash', 'Engineering Manager', 'Manager', 'Engineering', TRUE, NOW(), NOW()),
    ('admin.system', 'admin@company.com', '$2a$11$dummyhash', 'System Admin', 'Admin', 'IT', TRUE, NOW(), NOW())
ON DUPLICATE KEY UPDATE UpdatedAt = NOW();

-- =====================================================
-- 1. CRM & ESTIMATOR TEMPLATES
-- =====================================================

-- 1.1 TOP (Terms of Payment) Approval
INSERT INTO ApprovalTemplates (Name, Description, IsActive, CreatedById, CreatedAt, UpdatedAt)
VALUES ('TOP Approval', 'Approval untuk perubahan Terms of Payment di CRM/Estimator', TRUE,
    (SELECT Id FROM Users WHERE Username = 'admin.system' LIMIT 1), NOW(), NOW());

SET @top_template_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverRole, ApproverUserId, Required, IsParallel, CreatedAt)
VALUES
    (@top_template_id, 1, 'Manager', (SELECT Id FROM Users WHERE Username = 'manager.crm' LIMIT 1), TRUE, FALSE, NOW()),
    (@top_template_id, 2, 'Director', (SELECT Id FROM Users WHERE Username = 'director.sales' LIMIT 1), TRUE, FALSE, NOW());

-- 1.2 Margin Approval
INSERT INTO ApprovalTemplates (Name, Description, IsActive, CreatedById, CreatedAt, UpdatedAt)
VALUES ('Margin Approval', 'Approval untuk perubahan margin di CRM/Estimator', TRUE,
    (SELECT Id FROM Users WHERE Username = 'admin.system' LIMIT 1), NOW(), NOW());

SET @margin_template_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverRole, ApproverUserId, Required, IsParallel, CreatedAt)
VALUES
    (@margin_template_id, 1, 'Manager', (SELECT Id FROM Users WHERE Username = 'manager.crm' LIMIT 1), TRUE, FALSE, NOW()),
    (@margin_template_id, 2, 'Director', (SELECT Id FROM Users WHERE Username = 'director.sales' LIMIT 1), TRUE, FALSE, NOW());

-- 1.3 Value/Quotation Approval
INSERT INTO ApprovalTemplates (Name, Description, IsActive, CreatedById, CreatedAt, UpdatedAt)
VALUES ('Quotation Value Approval', 'Approval untuk nilai quotation di CRM/Estimator', TRUE,
    (SELECT Id FROM Users WHERE Username = 'admin.system' LIMIT 1), NOW(), NOW());

SET @quotation_template_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverRole, ApproverUserId, Required, IsParallel, CreatedAt)
VALUES
    (@quotation_template_id, 1, 'Manager', (SELECT Id FROM Users WHERE Username = 'manager.crm' LIMIT 1), TRUE, FALSE, NOW()),
    (@quotation_template_id, 2, 'Director', (SELECT Id FROM Users WHERE Username = 'director.sales' LIMIT 1), TRUE, FALSE, NOW());

-- 1.4 BPO (Blanket Purchase Order) Approval
INSERT INTO ApprovalTemplates (Name, Description, IsActive, CreatedById, CreatedAt, UpdatedAt)
VALUES ('BPO Approval', 'Approval untuk Blanket Purchase Order', TRUE,
    (SELECT Id FROM Users WHERE Username = 'admin.system' LIMIT 1), NOW(), NOW());

SET @bpo_template_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverRole, ApproverUserId, Required, IsParallel, CreatedAt)
VALUES
    (@bpo_template_id, 1, 'Manager', (SELECT Id FROM Users WHERE Username = 'manager.crm' LIMIT 1), TRUE, FALSE, NOW()),
    (@bpo_template_id, 2, 'Director', (SELECT Id FROM Users WHERE Username = 'director.sales' LIMIT 1), TRUE, FALSE, NOW());

-- 1.5 PO (Purchase Order) Approval
INSERT INTO ApprovalTemplates (Name, Description, IsActive, CreatedById, CreatedAt, UpdatedAt)
VALUES ('PO Approval', 'Approval untuk Purchase Order', TRUE,
    (SELECT Id FROM Users WHERE Username = 'admin.system' LIMIT 1), NOW(), NOW());

SET @po_template_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverRole, ApproverUserId, Required, IsParallel, CreatedAt)
VALUES
    (@po_template_id, 1, 'Manager', (SELECT Id FROM Users WHERE Username = 'manager.crm' LIMIT 1), TRUE, FALSE, NOW()),
    (@po_template_id, 2, 'Finance Manager', (SELECT Id FROM Users WHERE Username = 'bu.dewi' LIMIT 1), TRUE, FALSE, NOW());

-- 1.6 DJO (Delivery Job Order) Approval - Digital
INSERT INTO ApprovalTemplates (Name, Description, IsActive, CreatedById, CreatedAt, UpdatedAt)
VALUES ('DJO Approval', 'Approval untuk Delivery Job Order (Digital)', TRUE,
    (SELECT Id FROM Users WHERE Username = 'admin.system' LIMIT 1), NOW(), NOW());

SET @djo_template_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverRole, ApproverUserId, Required, IsParallel, CreatedAt)
VALUES
    (@djo_template_id, 1, 'Manager', (SELECT Id FROM Users WHERE Username = 'manager.crm' LIMIT 1), TRUE, FALSE, NOW()),
    (@djo_template_id, 2, 'Admin', (SELECT Id FROM Users WHERE Username = 'admin.system' LIMIT 1), TRUE, FALSE, NOW());

-- =====================================================
-- 2. FINANCE TEMPLATES
-- =====================================================

-- 2.1 Transfer Bank Approval (Bu Dewi DAN Bu Melvin - PARALLEL)
INSERT INTO ApprovalTemplates (Name, Description, IsActive, CreatedById, CreatedAt, UpdatedAt)
VALUES ('Bank Transfer Approval', 'Approval untuk transfer bank (Parallel: Bu Dewi & Bu Melvin)', TRUE,
    (SELECT Id FROM Users WHERE Username = 'admin.system' LIMIT 1), NOW(), NOW());

SET @transfer_template_id = LAST_INSERT_ID();

-- NOTE: StepNumber SAMA = Parallel Approval
INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverRole, ApproverUserId, Required, IsParallel, CreatedAt)
VALUES
    (@transfer_template_id, 1, 'Finance Manager', (SELECT Id FROM Users WHERE Username = 'bu.dewi' LIMIT 1), TRUE, TRUE, NOW()),
    (@transfer_template_id, 1, 'Finance Director', (SELECT Id FROM Users WHERE Username = 'bu.melvin' LIMIT 1), TRUE, TRUE, NOW());

-- 2.2 Buffer Journal / HPP Approval (Bu Selly)
INSERT INTO ApprovalTemplates (Name, Description, IsActive, CreatedById, CreatedAt, UpdatedAt)
VALUES ('Buffer Journal HPP Approval', 'Approval untuk buffer journal/HPP oleh Bu Selly', TRUE,
    (SELECT Id FROM Users WHERE Username = 'admin.system' LIMIT 1), NOW(), NOW());

SET @journal_template_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverRole, ApproverUserId, Required, IsParallel, CreatedAt)
VALUES
    (@journal_template_id, 1, 'Accountant', (SELECT Id FROM Users WHERE Username = 'bu.selly' LIMIT 1), TRUE, FALSE, NOW());

-- 2.3 Invoice Date Change Approval
INSERT INTO ApprovalTemplates (Name, Description, IsActive, CreatedById, CreatedAt, UpdatedAt)
VALUES ('Invoice Date Change Approval', 'Approval untuk perubahan tanggal invoice', TRUE,
    (SELECT Id FROM Users WHERE Username = 'admin.system' LIMIT 1), NOW(), NOW());

SET @invoice_template_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverRole, ApproverUserId, Required, IsParallel, CreatedAt)
VALUES
    (@invoice_template_id, 1, 'Finance Manager', (SELECT Id FROM Users WHERE Username = 'bu.dewi' LIMIT 1), TRUE, FALSE, NOW()),
    (@invoice_template_id, 2, 'Accountant', (SELECT Id FROM Users WHERE Username = 'bu.selly' LIMIT 1), TRUE, FALSE, NOW());

-- =====================================================
-- 3. PPC TEMPLATES
-- =====================================================

-- 3.1 Purchase Request (PR) Approval
INSERT INTO ApprovalTemplates (Name, Description, IsActive, CreatedById, CreatedAt, UpdatedAt)
VALUES ('Purchase Request (PR) Approval', 'Approval untuk Purchase Request dari PPC', TRUE,
    (SELECT Id FROM Users WHERE Username = 'admin.system' LIMIT 1), NOW(), NOW());

SET @pr_template_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverRole, ApproverUserId, Required, IsParallel, CreatedAt)
VALUES
    (@pr_template_id, 1, 'Manager', (SELECT Id FROM Users WHERE Username = 'manager.ppc' LIMIT 1), TRUE, FALSE, NOW()),
    (@pr_template_id, 2, 'Finance Manager', (SELECT Id FROM Users WHERE Username = 'bu.dewi' LIMIT 1), TRUE, FALSE, NOW());

-- =====================================================
-- 4. ENGINEER TEMPLATES
-- =====================================================

-- 4.1 BOM List Approval
INSERT INTO ApprovalTemplates (Name, Description, IsActive, CreatedById, CreatedAt, UpdatedAt)
VALUES ('BOM List Approval', 'Approval untuk Bill of Materials List', TRUE,
    (SELECT Id FROM Users WHERE Username = 'admin.system' LIMIT 1), NOW(), NOW());

SET @bom_template_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverRole, ApproverUserId, Required, IsParallel, CreatedAt)
VALUES
    (@bom_template_id, 1, 'Manager', (SELECT Id FROM Users WHERE Username = 'manager.engineer' LIMIT 1), TRUE, FALSE, NOW()),
    (@bom_template_id, 2, 'Director', (SELECT Id FROM Users WHERE Username = 'director.sales' LIMIT 1), FALSE, FALSE, NOW());

-- 4.2 BOQ (Bill of Quantity) Approval - saat Quotation (Pre-PO)
INSERT INTO ApprovalTemplates (Name, Description, IsActive, CreatedById, CreatedAt, UpdatedAt)
VALUES ('BOQ Quotation Approval', 'Approval untuk Bill of Quantity saat Quotation (Pre-PO)', TRUE,
    (SELECT Id FROM Users WHERE Username = 'admin.system' LIMIT 1), NOW(), NOW());

SET @boq_template_id = LAST_INSERT_ID();

INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverRole, ApproverUserId, Required, IsParallel, CreatedAt)
VALUES
    (@boq_template_id, 1, 'Manager', (SELECT Id FROM Users WHERE Username = 'manager.engineer' LIMIT 1), TRUE, FALSE, NOW()),
    (@boq_template_id, 2, 'Manager', (SELECT Id FROM Users WHERE Username = 'manager.crm' LIMIT 1), TRUE, FALSE, NOW());

-- =====================================================
-- SUMMARY OF TEMPLATES CREATED
-- =====================================================
-- CRM/Estimator: 6 templates (TOP, Margin, Quotation, BPO, PO, DJO)
-- Finance: 3 templates (Bank Transfer, Buffer Journal, Invoice Date)
-- PPC: 1 template (PR)
-- Engineer: 2 templates (BOM, BOQ)
-- TOTAL: 12 approval templates
-- =====================================================

SELECT 'Template creation completed!' AS Status;
SELECT COUNT(*) AS TotalTemplates FROM ApprovalTemplates;
SELECT COUNT(*) AS TotalSteps FROM ApprovalTemplateSteps;
