-- Script inisialisasi data awal Matrix Authority

USE db_matrix;

-- Tambahkan user admin
INSERT INTO Users (Username, Email, PasswordHash, FullName, Position, Department, IsActive, CreatedAt, UpdatedAt) 
VALUES 
('admin', 'admin@company.com', '$2a$11$3ihX3pRI9ma52IgQFY4gE.9gkq9nB1F4pQnO2L9Y5Z1X5Z1X5Z1X5', 'System Administrator', 'Administrator', 'IT', TRUE, NOW(), NOW()),
('gspe_user', 'user@company.com', '$2a$11$3ihX3pRI9ma52IgQFY4gE.9gkq9nB1F4pQnO2L9Y5Z1X5Z1X5Z1X5', 'GSPE User', 'User', 'IT', TRUE, NOW(), NOW());

-- Tambahkan beberapa aplikasi default
INSERT INTO Applications (Name, Description, WebhookUrl, IsActive, CreatedAt) 
VALUES 
('CRM System', 'Customer Relationship Management System', 'http://crm.company.com/webhook', TRUE, NOW()),
('Finance System', 'Financial Management System', 'http://finance.company.com/webhook', TRUE, NOW()),
('Manufacturing System', 'Production and Manufacturing Management', 'http://mfg.company.com/webhook', TRUE, NOW());

-- Tambahkan beberapa template approval
INSERT INTO ApprovalTemplates (Name, Description, IsActive, CreatedById, CreatedAt, UpdatedAt) 
VALUES 
('Invoice Date Change Approval', 'Template for approving invoice date changes', TRUE, 1, NOW(), NOW()),
('Margin Change Approval', 'Template for approving margin changes in quotations', TRUE, 1, NOW(), NOW()),
('Purchase Request Approval', 'Template for approving purchase requests', TRUE, 1, NOW(), NOW());

-- Tambahkan step untuk Invoice Date Change Approval
INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverRole, ApproverUserId, Required, IsParallel, CreatedAt) 
VALUES 
(1, 1, 'finance_manager', NULL, TRUE, FALSE, NOW()),
(1, 2, 'director', NULL, TRUE, FALSE, NOW());

-- Tambahkan step untuk Margin Change Approval
INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverRole, ApproverUserId, Required, IsParallel, CreatedAt) 
VALUES 
(2, 1, 'sales_manager', NULL, TRUE, FALSE, NOW()),
(2, 2, 'finance_manager', NULL, TRUE, FALSE, NOW());

-- Tambahkan step untuk Purchase Request Approval
INSERT INTO ApprovalTemplateSteps (TemplateId, StepNumber, ApproverRole, ApproverUserId, Required, IsParallel, CreatedAt) 
VALUES 
(3, 1, 'department_head', NULL, TRUE, FALSE, NOW()),
(3, 2, 'finance_manager', NULL, TRUE, FALSE, NOW()),
(3, 3, 'director', NULL, FALSE, FALSE, NOW());  -- Step ini opsional

-- Tambahkan beberapa contoh approval request
INSERT INTO ApprovalRequests (ApplicationId, RequestId, Title, Description, TemplateId, RequesterUserId, Status, CurrentStep, TotalSteps, CreatedAt, UpdatedAt) 
VALUES 
(1, 'REQ-001', 'Invoice Date Change Request', 'Request to change invoice date from 2023-01-15 to 2023-01-20', 1, 2, 'pending', 1, 2, NOW(), NOW()),
(2, 'REQ-002', 'Margin Change Request', 'Request to adjust margin in quotation #QP-2023-001', 2, 2, 'approved', 2, 2, NOW(), NOW());