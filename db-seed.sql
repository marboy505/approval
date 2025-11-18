-- =============================================
-- Matrix Authority BPM - Basic Seed Data
-- =============================================
-- Purpose: Populate basic users and applications
-- Date: 2025-11-18
-- =============================================

USE db_matrix_authority;

-- =============================================
-- USERS
-- =============================================
-- Password for all users: admin123
-- BCrypt hash: $2a$11$N9qo8uLOickgx2ZMRZoMye.IKy8l3qLQ7pVmkBCQG1XnGnBHnO7O2

INSERT INTO Users (Username, Email, PasswordHash, FullName, Position, Department, IsActive, CreatedAt, UpdatedAt)
VALUES
  -- Admin Users
  ('admin', 'admin@matrix-authority.com', '$2a$11$N9qo8uLOickgx2ZMRZoMye.IKy8l3qLQ7pVmkBCQG1XnGnBHnO7O2', 'System Administrator', 'System Administrator', 'IT', 1, NOW(), NOW()),

  -- Finance Users
  ('dewi.finance', 'dewi@iotech.my.id', '$2a$11$N9qo8uLOickgx2ZMRZoMye.IKy8l3qLQ7pVmkBCQG1XnGnBHnO7O2', 'Bu Dewi', 'Finance Manager', 'Finance', 1, NOW(), NOW()),
  ('melvin.finance', 'melvin@iotech.my.id', '$2a$11$N9qo8uLOickgx2ZMRZoMye.IKy8l3qLQ7pVmkBCQG1XnGnBHnO7O2', 'Bu Melvin', 'Finance Director', 'Finance', 1, NOW(), NOW()),
  ('selly.finance', 'selly@iotech.my.id', '$2a$11$N9qo8uLOickgx2ZMRZoMye.IKy8l3qLQ7pVmkBCQG1XnGnBHnO7O2', 'Bu Selly', 'Accountant', 'Finance', 1, NOW(), NOW()),

  -- Sales Users
  ('john.sales', 'john@iotech.my.id', '$2a$11$N9qo8uLOickgx2ZMRZoMye.IKy8l3qLQ7pVmkBCQG1XnGnBHnO7O2', 'John Doe', 'Sales Manager', 'Sales', 1, NOW(), NOW()),
  ('jane.sales', 'jane@iotech.my.id', '$2a$11$N9qo8uLOickgx2ZMRZoMye.IKy8l3qLQ7pVmkBCQG1XnGnBHnO7O2', 'Jane Smith', 'Sales Representative', 'Sales', 1, NOW(), NOW()),

  -- Purchasing Users
  ('mike.purchasing', 'mike@iotech.my.id', '$2a$11$N9qo8uLOickgx2ZMRZoMye.IKy8l3qLQ7pVmkBCQG1XnGnBHnO7O2', 'Mike Johnson', 'Purchasing Manager', 'Purchasing', 1, NOW(), NOW()),

  -- Engineering Users
  ('david.engineer', 'david@iotech.my.id', '$2a$11$N9qo8uLOickgx2ZMRZoMye.IKy8l3qLQ7pVmkBCQG1XnGnBHnO7O2', 'David Lee', 'Engineering Manager', 'Engineering', 1, NOW(), NOW()),

  -- Warehouse Users
  ('sarah.warehouse', 'sarah@iotech.my.id', '$2a$11$N9qo8uLOickgx2ZMRZoMye.IKy8l3qLQ7pVmkBCQG1XnGnBHnO7O2', 'Sarah Chen', 'Warehouse Manager', 'Warehouse', 1, NOW(), NOW()),

  -- Marketing Users
  ('lisa.marketing', 'lisa@iotech.my.id', '$2a$11$N9qo8uLOickgx2ZMRZoMye.IKy8l3qLQ7pVmkBCQG1XnGnBHnO7O2', 'Lisa Wong', 'Marketing Manager', 'Marketing', 1, NOW(), NOW());

-- =============================================
-- APPLICATIONS
-- =============================================

INSERT INTO Applications (ApplicationName, ApiKey, WebhookUrl, IsActive, CreatedAt, UpdatedAt)
VALUES
  -- Finance Application
  ('Finance System',
   'fin_sk_a1b2c3d4e5f6g7h8i9j0',
   'http://localhost:3001/api/webhook/approval-callback',
   1, NOW(), NOW()),

  -- CRM Application
  ('CRM System',
   'crm_sk_k1l2m3n4o5p6q7r8s9t0',
   'http://localhost:3002/api/webhook/approval-callback',
   1, NOW(), NOW()),

  -- PPC Lite Application
  ('PPC Lite',
   'ppc_sk_u1v2w3x4y5z6a7b8c9d0',
   'https://lite.iotech.my.id/api/webhook/approval-callback',
   1, NOW(), NOW()),

  -- Engineer Application
  ('Engineer App',
   'eng_sk_e1f2g3h4i5j6k7l8m9n0',
   'https://eng-app.iotech.my.id/api/webhook/approval-callback',
   1, NOW(), NOW()),

  -- Warehouse Application
  ('Warehouse System',
   'whs_sk_o1p2q3r4s5t6u7v8w9x0',
   'http://localhost:3005/api/webhook/approval-callback',
   1, NOW(), NOW()),

  -- Social Media Application
  ('Social Media Manager',
   'soc_sk_y1z2a3b4c5d6e7f8g9h0',
   'http://localhost:3006/api/webhook/approval-callback',
   1, NOW(), NOW());

-- Display results
SELECT 'Users seeded successfully!' AS Status;
SELECT COUNT(*) AS TotalUsers FROM Users;
SELECT Id, Username, FullName, Position, Department FROM Users;

SELECT 'Applications seeded successfully!' AS Status;
SELECT COUNT(*) AS TotalApplications FROM Applications;
SELECT Id, ApplicationName, ApiKey, IsActive FROM Applications;