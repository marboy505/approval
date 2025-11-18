-- =============================================
-- Matrix Authority BPM - Groups Seed Data
-- =============================================
-- Purpose: Populate Groups table with initial group data
-- Date: 2025-11-18
-- =============================================

USE db_matrix_authority;

-- Insert Groups
INSERT INTO `Groups` (GroupCode, GroupName, Description, IsActive, CreatedAt, UpdatedAt)
VALUES
  -- Department Groups
  ('DEPT_FINANCE', 'Finance Department', 'All members of Finance department', 1, NOW(), NOW()),
  ('DEPT_SALES', 'Sales Department', 'All members of Sales department', 1, NOW(), NOW()),
  ('DEPT_PURCHASING', 'Purchasing Department', 'All members of Purchasing department', 1, NOW(), NOW()),
  ('DEPT_ENGINEERING', 'Engineering Department', 'All members of Engineering department', 1, NOW(), NOW()),
  ('DEPT_PRODUCTION', 'Production Department', 'All members of Production department', 1, NOW(), NOW()),
  ('DEPT_WAREHOUSE', 'Warehouse Department', 'All members of Warehouse department', 1, NOW(), NOW()),
  ('DEPT_MARKETING', 'Marketing Department', 'All members of Marketing department', 1, NOW(), NOW()),
  ('DEPT_IT', 'IT Department', 'All members of IT department', 1, NOW(), NOW()),
  ('DEPT_HR', 'HR Department', 'All members of HR department', 1, NOW(), NOW()),

  -- Hierarchical Groups
  ('HIER_DIRECTORS', 'Directors', 'All directors across departments', 1, NOW(), NOW()),
  ('HIER_MANAGERS', 'Managers', 'All managers across departments', 1, NOW(), NOW()),
  ('HIER_TEAMLEADS', 'Team Leads', 'All team leads across departments', 1, NOW(), NOW()),

  -- Functional Groups
  ('FUNC_FIN_APPROVE', 'Finance Approvers', 'Users who can approve financial transactions', 1, NOW(), NOW()),
  ('FUNC_CRM_APPROVE', 'CRM Approvers', 'Users who can approve CRM transactions', 1, NOW(), NOW()),
  ('FUNC_PUR_APPROVE', 'Purchasing Approvers', 'Users who can approve purchase requests', 1, NOW(), NOW()),
  ('FUNC_ENG_APPROVE', 'Engineering Approvers', 'Users who can approve engineering documents', 1, NOW(), NOW()),

  -- Special Groups
  ('SPEC_SYSADMIN', 'System Administrators', 'System administrators with full access', 1, NOW(), NOW()),
  ('SPEC_AUDIT', 'Audit Team', 'Users who can audit all transactions', 1, NOW(), NOW()),
  ('SPEC_EXECUTIVE', 'Executive Team', 'C-level executives', 1, NOW(), NOW()),

  -- Project-Based Groups
  ('PROJ_ALPHA', 'Project Alpha Team', 'Members working on Project Alpha', 1, NOW(), NOW()),
  ('PROJ_BETA', 'Project Beta Team', 'Members working on Project Beta', 1, NOW(), NOW());

-- Display results
SELECT 'Groups seeded successfully!' AS Status;
SELECT COUNT(*) AS TotalGroups FROM `Groups`;
SELECT * FROM `Groups` ORDER BY Id;
