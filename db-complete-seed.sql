-- =====================================================
-- Matrix Authority - Complete Data Seed
-- Complete seed data for production-ready application
-- =====================================================

-- Switch to the database
USE db_matrix;

-- Start transaction for data integrity
START TRANSACTION;

-- Clear existing data (safe for fresh install)
DELETE FROM ApprovalStepInstances;
DELETE FROM ApprovalRequests;
DELETE FROM ApprovalTemplateSteps;
DELETE FROM ApprovalTemplates;
DELETE FROM UserApplicationPermissions;
DELETE FROM WebhookLogs;
DELETE FROM UserRole;
DELETE FROM GroupMember;
DELETE FROM WorkflowRules;
DELETE FROM ApprovalGroups;
DELETE FROM Roles;
DELETE FROM Users;
DELETE FROM Applications;

-- Insert system administrators and sample users
INSERT INTO Users (Username, Email, PasswordHash, FullName, Position, Department, IsActive, ManagerId, CreatedAt, UpdatedAt)
VALUES
    -- System administrators
    ('admin', 'admin@company.com', '$2a$11$3ihX3pRI9ma52IgQFY4gE.9gkq9nB1F4pQnO2L9Y5Z1X5Z1X5Z1X5', 'System Administrator', 'System Admin', 'IT', TRUE, NULL, NOW(), NOW()),
    ('ceo', 'ceo@company.com', '$2a$11$3ihX3pRI9ma52IgQFY4gE.9gkq9nB1F4pQnO2L9Y5Z1X5Z1X5Z1X5', 'Chief Executive Officer', 'CEO', 'Executive', TRUE, NULL, NOW(), NOW()),
    
    -- Finance Department
    ('bu.dewi', 'dewi.finance@company.com', '$2a$11$3ihX3pRI9ma52IgQFY4gE.9gkq9nB1F4pQnO2L9Y5Z1X5Z1X5Z1X5', 'Bu Dewi', 'Finance Manager', 'Finance', TRUE, NULL, NOW(), NOW()),
    ('bu.melvin', 'melvin.finance@company.com', '$2a$11$3ihX3pRI9ma52IgQFY4gE.9gkq9nB1F4pQnO2L9Y5Z1X5Z1X5Z1X5', 'Bu Melvin', 'Finance Director', 'Finance', TRUE, 3, NOW(), NOW()), -- Melvin reports to Dewi
    ('bu.selly', 'selly.finance@company.com', '$2a$11$3ihX3pRI9ma52IgQFY4gE.9gkq9nB1F4pQnO2L9Y5Z1X5Z1X5Z1X5', 'Bu Selly', 'Accountant', 'Finance', TRUE, 3, NOW(), NOW()), -- Selly reports to Dewi
    
    -- Sales/CRM Department
    ('sales.manager', 'manager.sales@company.com', '$2a$11$3ihX3pRI9ma52IgQFY4gE.9gkq9nB1F4pQnO2L9Y5Z1X5Z1X5Z1X5', 'Sales Manager', 'Manager', 'Sales', TRUE, NULL, NOW(), NOW()),
    ('sales.director', 'director.sales@company.com', '$2a$11$3ihX3pRI9ma52IgQFY4gE.9gkq9nB1F4pQnO2L9Y5Z1X5Z1X5Z1X5', 'Sales Director', 'Director', 'Sales', TRUE, NULL, NOW(), NOW()),
    
    -- PPC Department
    ('ppc.manager', 'manager.ppc@company.com', '$2a$11$3ihX3pRI9ma52IgQFY4gE.9gkq9nB1F4pQnO2L9Y5Z1X5Z1X5Z1X5', 'PPC Manager', 'Manager', 'PPC', TRUE, NULL, NOW(), NOW()),
    
    -- Engineering Department
    ('eng.manager', 'manager.eng@company.com', '$2a$11$3ihX3pRI9ma52IgQFY4gE.9gkq9nB1F4pQnO2L9Y5Z1X5Z1X5Z1X5', 'Engineering Manager', 'Manager', 'Engineering', TRUE, NULL, NOW(), NOW()),
    
    -- IT Department
    ('it.manager', 'manager.it@company.com', '$2a$11$3ihX3pRI9ma52IgQFY4gE.9gkq9nB1F4pQnO2L9Y5Z1X5Z1X5Z1X5', 'IT Manager', 'Manager', 'IT', TRUE, NULL, NOW(), NOW()),
    ('it.director', 'director.it@company.com', '$2a$11$3ihX3pRI9ma52IgQFY4gE.9gkq9nB1F4pQnO2L9Y5Z1X5Z1X5Z1X5', 'IT Director', 'Director', 'IT', TRUE, NULL, NOW(), NOW());

-- Assign manager relationships
UPDATE Users SET ManagerId = 2 WHERE Username IN ('bu.dewi', 'sales.manager', 'ppc.manager', 'eng.manager', 'it.manager'); -- All report to CEO
UPDATE Users SET ManagerId = 10 WHERE Username = 'it.director'; -- IT Director reports to IT Manager

-- Insert applications
INSERT INTO Applications (Name, Description, WebhookUrl, IsActive, CreatedAt)
VALUES
    ('CRM System', 'Customer Relationship Management System', 'http://crm.company.com/webhook', TRUE, NOW()),
    ('Finance System', 'Financial Management System', 'http://finance.company.com/webhook', TRUE, NOW()),
    ('Manufacturing System', 'Production and Manufacturing Management', 'http://mfg.company.com/webhook', TRUE, NOW()),
    ('PPC System', 'Production Planning and Control System', 'http://ppc.company.com/webhook', TRUE, NOW()),
    ('Engineering System', 'Engineering and Design System', 'http://eng.company.com/webhook', TRUE, NOW());

-- Insert roles
INSERT INTO Roles (RoleCode, RoleName, Description, IsActive, CreatedAt)
VALUES
    ('CEO', 'Chief Executive Officer', 'Company CEO with highest approval authority', TRUE, NOW()),
    ('DIRECTOR', 'Director', 'Department Director level approval', TRUE, NOW()),
    ('MANAGER', 'Manager', 'Department Manager level approval', TRUE, NOW()),
    ('FINANCE_DIRECTOR', 'Finance Director', 'Finance Department Director approval', TRUE, NOW()),
    ('FINANCE_MANAGER', 'Finance Manager', 'Finance Department Manager approval', TRUE, NOW()),
    ('FINANCE_STAFF', 'Finance Staff', 'Finance Department Staff approval', TRUE, NOW()),
    ('IT_DIRECTOR', 'IT Director', 'IT Department Director approval', TRUE, NOW()),
    ('IT_MANAGER', 'IT Manager', 'IT Department Manager approval', TRUE, NOW()),
    ('OPS_DIRECTOR', 'Operations Director', 'Operations Department Director approval', TRUE, NOW()),
    ('OPS_MANAGER', 'Operations Manager', 'Operations Department Manager approval', TRUE, NOW()),
    ('PURCHASING_MANAGER', 'Purchasing Manager', 'Purchasing Manager approval', TRUE, NOW());

-- Create approval groups
INSERT INTO ApprovalGroups (GroupCode, GroupName, Description, IsActive, CreatedAt)
VALUES
    ('EXEC_COMMITTEE', 'Executive Committee', 'Executive management committee for high-level approvals', TRUE, NOW()),
    ('BUDGET_COMMITTEE', 'Budget Committee', 'Budget approval committee', TRUE, NOW()),
    ('IT_COMMITTEE', 'IT Steering Committee', 'IT projects and purchases committee', TRUE, NOW()),
    ('FINANCE_TEAM', 'Finance Team', 'Finance department team for various approvals', TRUE, NOW()),
    ('PROCUREMENT_TEAM', 'Procurement Team', 'Procurement team for purchasing approvals', TRUE, NOW());

-- Assign users to roles
INSERT INTO UserRole (UserId, RoleId, AssignedAt)
VALUES
    -- CEO role
    (2, 1, NOW()), -- ceo has CEO role
    
    -- Director roles
    (7, 2, NOW()), -- Sales Director has DIRECTOR role
    (4, 4, NOW()), -- Bu Melvin has FINANCE_DIRECTOR role
    (11, 7, NOW()), -- IT Director has IT_DIRECTOR role
    (2, 2, NOW()), -- CEO also has DIRECTOR role
    
    -- Manager roles
    (3, 3, NOW()), -- Bu Dewi has MANAGER role
    (6, 3, NOW()), -- Sales Manager has MANAGER role
    (8, 3, NOW()), -- PPC Manager has MANAGER role
    (9, 3, NOW()), -- Engineering Manager has MANAGER role
    (10, 8, NOW()), -- IT Manager has IT_MANAGER role
    (4, 5, NOW()), -- Bu Melvin also has FINANCE_MANAGER role
    (3, 5, NOW()); -- Bu Dewi also has FINANCE_MANAGER role

-- Add members to approval groups
INSERT INTO GroupMember (GroupId, UserId, JoinedAt)
VALUES
    -- Executive committee members
    (1, 2, NOW()), -- CEO
    (1, 4, NOW()), -- Finance Director (Bu Melvin)
    (1, 11, NOW()), -- IT Director
    
    -- Budget committee members
    (2, 2, NOW()), -- CEO
    (2, 4, NOW()), -- Finance Director
    
    -- IT Committee members
    (3, 11, NOW()), -- IT Director
    (3, 1, NOW()), -- System Admin
    
    -- Finance Team members
    (4, 4, NOW()), -- Finance Director
    (4, 3, NOW()), -- Finance Manager (Bu Dewi)
    (4, 5, NOW()), -- Accountant (Bu Selly)
    
    -- Procurement Team members
    (5, 8, NOW()), -- PPC Manager
    (5, 11, NOW()); -- IT Director

-- Insert workflow rules for BPM
INSERT INTO WorkflowRules (ApplicationId, TransactionType, Priority, Conditions, ActionType, ActionDetails, IsActive, CreatedAt, UpdatedAt)
VALUES
    -- CRM/Estimator rules
    (1, 'PURCHASE_ORDER', 1, '{"field": "amount", "operator": ">", "value": 10000}', 'REQUIRE_APPROVAL_BY', '{"type": "SUPERVISORY", "levels": 1}', TRUE, NOW(), NOW()),
    (1, 'PURCHASE_ORDER', 2, '{"field": "amount", "operator": ">", "value": 50000}', 'REQUIRE_APPROVAL_BY', '{"type": "ROLE", "roleCode": "FINANCE_MANAGER"}', TRUE, NOW(), NOW()),
    (1, 'PURCHASE_ORDER', 3, '{"field": "amount", "operator": ">", "value": 100000}', 'REQUIRE_APPROVAL_BY', '{"type": "ROLE", "roleCode": "FINANCE_DIRECTOR"}', TRUE, NOW(), NOW()),
    
    -- Finance rules
    (2, 'BANK_TRANSFER', 1, '{"field": "amount", "operator": ">", "value": 50000}', 'REQUIRE_APPROVAL_BY', '{"type": "GROUP", "groupCode": "EXEC_COMMITTEE"}', TRUE, NOW(), NOW()),
    (2, 'BANK_TRANSFER', 2, '{"field": "amount", "operator": ">", "value": 20000}', 'REQUIRE_APPROVAL_BY', '{"type": "SUPERVISORY", "levels": 1, "required": true}', TRUE, NOW(), NOW()),
    
    -- Manufacturing rules
    (3, 'PURCHASE_REQUEST', 1, '{"field": "amount", "operator": ">", "value": 15000}', 'REQUIRE_APPROVAL_BY', '{"type": "SUPERVISORY", "levels": 1}', TRUE, NOW(), NOW()),
    (3, 'PURCHASE_REQUEST', 2, '{"field": "amount", "operator": ">", "value": 30000}', 'REQUIRE_APPROVAL_BY', '{"type": "GROUP", "groupCode": "FINANCE_TEAM"}', TRUE, NOW(), NOW()),
    (3, 'PURCHASE_REQUEST', 3, '{"field": "amount", "operator": ">", "value": 75000}', 'REQUIRE_APPROVAL_BY', '{"type": "USER", "userId": 2}', TRUE, NOW(), NOW()), -- CEO approval for high amounts
    
    -- PPC rules
    (4, 'PURCHASE_REQUEST', 1, '{"field": "department", "operator": "IN", "value": ["PPC", "Production"]}', 'REQUIRE_APPROVAL_BY', '{"type": "SUPERVISORY", "levels": 1}', TRUE, NOW(), NOW()),
    (4, 'PURCHASE_REQUEST', 2, '{"field": "amount", "operator": ">", "value": 25000}', 'REQUIRE_APPROVAL_BY', '{"type": "GROUP", "groupCode": "BUDGET_COMMITTEE"}', TRUE, NOW(), NOW());

-- Insert approval templates (traditional template-based approvals)
INSERT INTO ApprovalTemplates (Name, Description, IsActive, CreatedById, CreatedAt, UpdatedAt)
VALUES
    -- CRM/Estimator templates
    ('TOP Approval', 'Approval for Terms of Payment changes in CRM/Estimator', TRUE, 1, NOW(), NOW()),
    ('Margin Approval', 'Approval for margin changes in quotations', TRUE, 1, NOW(), NOW()),
    ('Quotation Value Approval', 'Approval for high-value quotations', TRUE, 1, NOW(), NOW()),
    ('BPO Approval', 'Blanket Purchase Order approval', TRUE, 1, NOW(), NOW()),
    ('PO Approval', 'Purchase Order approval', TRUE, 1, NOW(), NOW()),
    ('DJO Approval', 'Delivery Job Order approval', TRUE, 1, NOW(), NOW()),
    
    -- Finance templates
    ('Bank Transfer Approval', 'Approval for bank transfers', TRUE, 1, NOW(), NOW()),
    ('Buffer Journal HPP Approval', 'Approval for buffer journal/HPP by Bu Selly', TRUE, 1, NOW(), NOW()),
    ('Invoice Date Change Approval', 'Approval for invoice date changes', TRUE, 1, NOW(), NOW()),
    
    -- PPC templates
    ('Purchase Request (PR) Approval', 'Approval for Purchase Requests from PPC', TRUE, 1, NOW(), NOW()),
    
    -- Engineering templates
    ('BOM List Approval', 'Approval for Bill of Materials List', TRUE, 1, NOW(), NOW()),
    ('BOQ Quotation Approval', 'Approval for Bill of Quantity during quotation phase', TRUE, 1, NOW(), NOW());

-- Insert approval template steps
-- TOP Approval steps
INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverRole, ApproverUserId, Required, IsParallel, CreatedAt)
VALUES
    -- TOP Approval (1st template)
    (1, 1, 'Manager', (SELECT Id FROM Users WHERE Username = 'sales.manager'), TRUE, FALSE, NOW()),
    (1, 2, 'Director', (SELECT Id FROM Users WHERE Username = 'sales.director'), TRUE, FALSE, NOW()),
    
    -- Margin Approval (2nd template)
    (2, 1, 'Manager', (SELECT Id FROM Users WHERE Username = 'sales.manager'), TRUE, FALSE, NOW()),
    (2, 2, 'Director', (SELECT Id FROM Users WHERE Username = 'sales.director'), TRUE, FALSE, NOW()),
    
    -- Quotation Value Approval (3rd template)
    (3, 1, 'Manager', (SELECT Id FROM Users WHERE Username = 'sales.manager'), TRUE, FALSE, NOW()),
    (3, 2, 'Director', (SELECT Id FROM Users WHERE Username = 'sales.director'), TRUE, FALSE, NOW()),
    
    -- BPO Approval (4th template)
    (4, 1, 'Manager', (SELECT Id FROM Users WHERE Username = 'sales.manager'), TRUE, FALSE, NOW()),
    (4, 2, 'Director', (SELECT Id FROM Users WHERE Username = 'sales.director'), TRUE, FALSE, NOW()),
    
    -- PO Approval (5th template) - Parallel approval example
    (5, 1, 'Manager', (SELECT Id FROM Users WHERE Username = 'sales.manager'), TRUE, FALSE, NOW()),
    (5, 2, 'Finance Manager', (SELECT Id FROM Users WHERE Username = 'bu.dewi'), TRUE, FALSE, NOW()),
    
    -- DJO Approval (6th template)
    (6, 1, 'Manager', (SELECT Id FROM Users WHERE Username = 'sales.manager'), TRUE, FALSE, NOW()),
    (6, 2, 'Admin', (SELECT Id FROM Users WHERE Username = 'admin'), TRUE, FALSE, NOW()),
    
    -- Bank Transfer Approval (7th template) - Parallel approval (Bu Dewi & Bu Melvin)
    (7, 1, 'Finance Manager', (SELECT Id FROM Users WHERE Username = 'bu.dewi'), TRUE, TRUE, NOW()), -- Parallel
    (7, 1, 'Finance Director', (SELECT Id FROM Users WHERE Username = 'bu.melvin'), TRUE, TRUE, NOW()), -- Parallel
    
    -- Buffer Journal HPP Approval (8th template)
    (8, 1, 'Accountant', (SELECT Id FROM Users WHERE Username = 'bu.selly'), TRUE, FALSE, NOW()),
    
    -- Invoice Date Change Approval (9th template)
    (9, 1, 'Finance Manager', (SELECT Id FROM Users WHERE Username = 'bu.dewi'), TRUE, FALSE, NOW()),
    (9, 2, 'Accountant', (SELECT Id FROM Users WHERE Username = 'bu.selly'), TRUE, FALSE, NOW()),
    
    -- Purchase Request (PR) Approval (10th template)
    (10, 1, 'Manager', (SELECT Id FROM Users WHERE Username = 'ppc.manager'), TRUE, FALSE, NOW()),
    (10, 2, 'Finance Manager', (SELECT Id FROM Users WHERE Username = 'bu.dewi'), TRUE, FALSE, NOW()),
    
    -- BOM List Approval (11th template)
    (11, 1, 'Manager', (SELECT Id FROM Users WHERE Username = 'eng.manager'), TRUE, FALSE, NOW()),
    (11, 2, 'Director', (SELECT Id FROM Users WHERE Username = 'sales.director'), FALSE, FALSE, NOW()),
    
    -- BOQ Quotation Approval (12th template)
    (12, 1, 'Manager', (SELECT Id FROM Users WHERE Username = 'eng.manager'), TRUE, FALSE, NOW()),
    (12, 2, 'Manager', (SELECT Id FROM Users WHERE Username = 'sales.manager'), TRUE, FALSE, NOW());

-- Insert sample approval requests with steps
INSERT INTO ApprovalRequests (ApplicationId, RequestId, Title, Description, TemplateId, RequesterUserId, Status, CurrentStep, TotalSteps, Data, CreatedAt, UpdatedAt)
VALUES
    -- CRM Requests
    (1, 'CRM-2025-001', 'High Value Quotation Approval', 'Quotation for customer ABC worth $75,000', 3, 6, 'approved', 2, 2, '{"customer": "ABC Corp", "amount": 75000, "validity_days": 30}', NOW(), NOW()),
    (1, 'CRM-2025-002', 'Margin Change Request', 'Request to adjust margin in quotation #QP-2025-001', 2, 6, 'approved', 2, 2, '{"quotation_id": "QP-2025-001", "original_margin": 15, "new_margin": 18, "reason": "Competitive pricing adjustment"}', NOW(), NOW()),
    
    -- Finance Requests
    (2, 'FIN-2025-001', 'Bank Transfer Request', 'Transfer to vendor for approved purchase', 7, 4, 'pending', 1, 1, '{"amount": 45000, "vendor": "Supplier XYZ", "account_number": "1234567890", "bank": "BCA"}', NOW(), NOW()),
    (2, 'FIN-2025-002', 'Invoice Date Change', 'Change invoice date from 2025-01-15 to 2025-01-20', 9, 5, 'approved', 2, 2, '{"invoice_number": "INV-2025-001", "original_date": "2025-01-15", "new_date": "2025-01-20", "reason": "Customer request"}', NOW(), NOW()),
    
    -- Manufacturing/PPC Requests
    (3, 'MFG-2025-001', 'Purchase Request for Raw Materials', 'Request for 500 units of raw material A', 10, 8, 'pending', 1, 2, '{"material_name": "Raw Material A", "quantity": 500, "estimated_price": 150000, "vendor": "Supplier ABC"}', NOW(), NOW()),
    (4, 'PPC-2025-001', 'PPC Purchase Request Approval', 'Request for machinery spare parts', 10, 8, 'rejected', 1, 2, '{"item_name": "Machinery Spare Part #123", "quantity": 2, "estimated_price": 25000, "vendor": "Machinery Co."}', NOW(), NOW()),
    
    -- Engineering Requests
    (5, 'ENG-2025-001', 'BOM List Approval', 'New BOM for product X', 11, 9, 'pending', 1, 2, '{"product_name": "Product X", "product_code": "PX-2025", "revision": "1.0", "estimated_cost": 120000}', NOW(), NOW()),
    (5, 'ENG-2025-002', 'BOQ Quotation Approval', 'BOQ for customer project', 12, 9, 'pending', 1, 2, '{"project_name": "Customer Project ABC", "estimated_cost": 85000, "validity_days": 21}', NOW(), NOW());

-- Insert approval step instances for the requests
-- For FIN-2025-001 (Bank Transfer - parallel approval)
INSERT INTO ApprovalStepInstances (RequestId, StepNumber, ApproverUserId, ApproverRole, Status, ApprovedById, ApprovedAt, Comment, CreatedAt, UpdatedAt)
VALUES
    -- Already approved steps
    (1, 1, 6, 'Manager', 'approved', 6, DATE_SUB(NOW(), INTERVAL 3 DAY), 'Approved based on customer relationship', NOW(), NOW()),
    (1, 2, 7, 'Director', 'approved', 7, DATE_SUB(NOW(), INTERVAL 2 DAY), 'Budget approved', NOW(), NOW()),
    
    (2, 1, 6, 'Manager', 'approved', 6, DATE_SUB(NOW(), INTERVAL 5 DAY), 'Margin adjustment approved', NOW(), NOW()),
    (2, 2, 7, 'Director', 'approved', 7, DATE_SUB(NOW(), INTERVAL 4 DAY), 'Approved', NOW(), NOW()),
    
    -- Pending steps for finance requests
    (3, 1, 3, 'Finance Manager', 'pending', NULL, NULL, NULL, NOW(), NOW()), -- Bu Dewi
    (3, 1, 4, 'Finance Director', 'pending', NULL, NULL, NULL, NOW(), NOW()), -- Bu Melvin (parallel)
    
    (4, 1, 3, 'Finance Manager', 'approved', 3, DATE_SUB(NOW(), INTERVAL 1 DAY), 'Valid request', NOW(), NOW()),
    (4, 2, 5, 'Accountant', 'approved', 5, DATE_SUB(NOW(), INTERVAL 1 DAY), 'Date change approved', NOW(), NOW()),
    
    -- Pending steps for manufacturing request
    (5, 1, 8, 'Manager', 'pending', NULL, NULL, NULL, NOW(), NOW()), -- PPC Manager
    (5, 2, 3, 'Finance Manager', 'waiting', NULL, NULL, NULL, NOW(), NOW()), -- Finance Manager (waiting)
    
    -- Rejected step for PPC request
    (6, 1, 8, 'Manager', 'rejected', 8, DATE_SUB(NOW(), INTERVAL 2 DAY), 'Insufficient justification', NOW(), NOW()),
    
    -- Pending steps for engineering requests
    (7, 1, 9, 'Manager', 'pending', NULL, NULL, NULL, NOW(), NOW()), -- Engineering Manager
    (7, 2, 7, 'Director', 'waiting', NULL, NULL, NULL, NOW(), NOW()), -- Sales Director
    
    (8, 1, 9, 'Manager', 'pending', NULL, NULL, NULL, NOW(), NOW()), -- Engineering Manager
    (8, 2, 6, 'Manager', 'waiting', NULL, NULL, NULL, NOW(), NOW()); -- Sales Manager

-- Commit the transaction
COMMIT;

-- Verify data insertion
SELECT 
    'Users' AS table_name, COUNT(*) AS count FROM Users
    UNION ALL
    SELECT 'Applications', COUNT(*) FROM Applications
    UNION ALL
    SELECT 'Roles', COUNT(*) FROM Roles
    UNION ALL
    SELECT 'ApprovalGroups', COUNT(*) FROM ApprovalGroups
    UNION ALL
    SELECT 'WorkflowRules', COUNT(*) FROM WorkflowRules
    UNION ALL
    SELECT 'ApprovalTemplates', COUNT(*) FROM ApprovalTemplates
    UNION ALL
    SELECT 'ApprovalRequests', COUNT(*) FROM ApprovalRequests
    UNION ALL
    SELECT 'ApprovalStepInstances', COUNT(*) FROM ApprovalStepInstances;

SELECT 'Data seed completed successfully!' AS Status;