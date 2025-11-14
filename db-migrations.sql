-- Migrations untuk Matrix Authority MySQL

CREATE DATABASE IF NOT EXISTS db_matrix;
USE db_matrix;

CREATE TABLE Users (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Username VARCHAR(50) UNIQUE NOT NULL,
    Email VARCHAR(100) UNIQUE NOT NULL,
    PasswordHash VARCHAR(255) NOT NULL,
    FullName VARCHAR(100) NOT NULL,
    Position VARCHAR(100) NULL,
    Department VARCHAR(100) NULL,
    IsActive BOOLEAN DEFAULT TRUE,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);

CREATE TABLE ApprovalTemplates (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Description TEXT NULL,
    IsActive BOOLEAN DEFAULT TRUE,
    CreatedById INT NULL,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (CreatedById) REFERENCES Users(Id)
);

CREATE TABLE ApprovalTemplateSteps (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    TemplateId INT NOT NULL,
    StepNumber INT NOT NULL,
    ApproverRole VARCHAR(100) NOT NULL,
    ApproverUserId INT NULL,
    Required BOOLEAN DEFAULT TRUE,
    IsParallel BOOLEAN DEFAULT FALSE,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (TemplateId) REFERENCES ApprovalTemplates(Id) ON DELETE CASCADE,
    FOREIGN KEY (ApproverUserId) REFERENCES Users(Id)
);

CREATE TABLE Applications (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Description TEXT NULL,
    WebhookUrl VARCHAR(255) NULL,
    IsActive BOOLEAN DEFAULT TRUE,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE ApprovalRequests (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    ApplicationId INT NOT NULL,
    RequestId VARCHAR(100) NOT NULL, -- ID from the requesting application
    Title VARCHAR(255) NOT NULL,
    Description TEXT NULL,
    TemplateId INT NULL,
    RequesterUserId INT NULL,
    Status ENUM('pending', 'approved', 'rejected', 'cancelled') DEFAULT 'pending',
    CurrentStep INT DEFAULT 1,
    TotalSteps INT DEFAULT 0,
    Data JSON NULL, -- Additional data specific to the approval request
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (ApplicationId) REFERENCES Applications(Id),
    FOREIGN KEY (TemplateId) REFERENCES ApprovalTemplates(Id),
    FOREIGN KEY (RequesterUserId) REFERENCES Users(Id)
);

CREATE TABLE ApprovalStepInstances (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    RequestId INT NOT NULL,
    StepNumber INT NOT NULL,
    ApproverUserId INT NULL,
    ApproverRole VARCHAR(100) NULL,
    Status ENUM('pending', 'approved', 'rejected', 'skipped') DEFAULT 'pending',
    ApprovedById INT NULL,
    ApprovedAt DATETIME NULL,
    Comment TEXT NULL,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (RequestId) REFERENCES ApprovalRequests(Id) ON DELETE CASCADE,
    FOREIGN KEY (ApprovedById) REFERENCES Users(Id),
    FOREIGN KEY (ApproverUserId) REFERENCES Users(Id)
);

CREATE TABLE WebhookLogs (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    RequestId INT NULL,
    ApplicationId INT NULL,
    EndpointUrl VARCHAR(255) NULL,
    RequestBody TEXT NULL,
    ResponseStatus INT NULL,
    ResponseBody TEXT NULL,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (RequestId) REFERENCES ApprovalRequests(Id),
    FOREIGN KEY (ApplicationId) REFERENCES Applications(Id)
);

CREATE TABLE UserApplicationPermissions (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NULL,
    ApplicationId INT NULL,
    PermissionLevel VARCHAR(50) NULL, -- viewer, approver, admin
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (UserId) REFERENCES Users(Id),
    FOREIGN KEY (ApplicationId) REFERENCES Applications(Id)
);

-- Indeks untuk kinerja
CREATE INDEX idx_approval_requests_status ON ApprovalRequests(Status);
CREATE INDEX idx_approval_requests_application ON ApprovalRequests(ApplicationId);
CREATE INDEX idx_approval_requests_requester ON ApprovalRequests(RequesterUserId);
CREATE INDEX idx_approval_step_instances_request ON ApprovalStepInstances(RequestId);
CREATE INDEX idx_approval_step_instances_approver ON ApprovalStepInstances(ApproverUserId);