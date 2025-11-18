-- =============================================
-- Matrix Authority BPM - Roles Seed Data
-- =============================================
-- Purpose: Populate Roles table with initial role data
-- Date: 2025-11-18
-- =============================================

USE db_matrix_authority;

-- Insert Roles
INSERT INTO Roles (RoleCode, RoleName, Description, IsActive, CreatedAt, UpdatedAt)
VALUES
  -- System Roles
  ('SUPER_ADMIN', 'Super Admin', 'Full system access with all permissions', 1, NOW(), NOW()),
  ('SYS_ADMIN', 'System Administrator', 'System administration and configuration', 1, NOW(), NOW()),

  -- Finance Roles
  ('FIN_DIRECTOR', 'Finance Director', 'Approve high-value financial transactions (Director level)', 1, NOW(), NOW()),
  ('FIN_MANAGER', 'Finance Manager', 'Manage and approve finance operations', 1, NOW(), NOW()),
  ('ACCOUNTANT', 'Accountant', 'Process and verify accounting documents', 1, NOW(), NOW()),
  ('FIN_STAFF', 'Finance Staff', 'Basic finance operations', 1, NOW(), NOW()),

  -- Sales & CRM Roles
  ('SALES_DIRECTOR', 'Sales Director', 'Approve large deals and strategic decisions', 1, NOW(), NOW()),
  ('SALES_MANAGER', 'Sales Manager', 'Manage sales team and approve quotations', 1, NOW(), NOW()),
  ('SALES_REP', 'Sales Representative', 'Create quotations and manage customers', 1, NOW(), NOW()),

  -- Purchasing & Procurement Roles
  ('PUR_DIRECTOR', 'Purchasing Director', 'Approve large purchase orders', 1, NOW(), NOW()),
  ('PUR_MANAGER', 'Purchasing Manager', 'Manage procurement and approve purchase requests', 1, NOW(), NOW()),
  ('PUR_STAFF', 'Purchasing Staff', 'Create purchase requests', 1, NOW(), NOW()),

  -- Engineering & Production Roles
  ('ENG_MANAGER', 'Engineering Manager', 'Approve BOM and technical specifications', 1, NOW(), NOW()),
  ('PROD_MANAGER', 'Production Manager', 'Manage production operations', 1, NOW(), NOW()),
  ('ENGINEER', 'Engineer', 'Create and maintain technical documents', 1, NOW(), NOW()),

  -- Warehouse & Logistics Roles
  ('WHS_MANAGER', 'Warehouse Manager', 'Manage warehouse operations and inventory', 1, NOW(), NOW()),
  ('LOG_COORD', 'Logistics Coordinator', 'Coordinate shipping and deliveries', 1, NOW(), NOW()),

  -- Marketing & Social Media Roles
  ('MKT_MANAGER', 'Marketing Manager', 'Approve marketing campaigns and content', 1, NOW(), NOW()),
  ('SOC_MANAGER', 'Social Media Manager', 'Manage social media content and posting', 1, NOW(), NOW()),
  ('CONTENT_CREATOR', 'Content Creator', 'Create marketing content', 1, NOW(), NOW()),

  -- General Management Roles
  ('DEPT_MANAGER', 'Department Manager', 'Manage department operations and approvals', 1, NOW(), NOW()),
  ('TEAM_LEAD', 'Team Lead', 'Lead team and coordinate activities', 1, NOW(), NOW()),
  ('EMPLOYEE', 'Employee', 'General employee access', 1, NOW(), NOW());

-- Display results
SELECT 'Roles seeded successfully!' AS Status;
SELECT COUNT(*) AS TotalRoles FROM Roles;
SELECT * FROM Roles ORDER BY Id;
