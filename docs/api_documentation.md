# Matrix Authority API Documentation

## Overview
Matrix Authority is a centralized approval system that manages approval workflows across multiple applications including CRM, Accounting, Manufacturing, Engineering, Finance, and Warehouse systems.

## Authentication
All API endpoints (except health check) require a valid JWT token in the Authorization header:
```
Authorization: Bearer <token>
```

## API Endpoints

### Approval Requests

#### Create Approval Request
- **POST** `/api/approvals`
- **Description**: Create a new approval request
- **Headers**: 
  - `Authorization: Bearer <token>`
  - `Content-Type: application/json`
- **Body**:
```json
{
  "applicationId": 1,
  "requestId": "REQ-001",
  "title": "Invoice Date Change Request",
  "description": "Request to change invoice date from 2023-01-15 to 2023-01-20",
  "templateId": 1,
  "requesterUserId": 1,
  "data": {
    "originalDate": "2023-01-15",
    "requestedDate": "2023-01-20",
    "reason": "Client requested date change"
  }
}
```
- **Response**: `201 Created` with approval request object

#### Get All Approval Requests
- **GET** `/api/approvals`
- **Description**: Get paginated list of approval requests
- **Query Parameters**:
  - `status` (optional): Filter by status (pending, approved, rejected, cancelled)
  - `applicationId` (optional): Filter by application
  - `requesterUserId` (optional): Filter by requester
  - `page` (optional): Page number (default: 1)
  - `limit` (optional): Items per page (default: 10)
- **Response**: `200 OK` with paginated approval requests

#### Get Specific Approval Request
- **GET** `/api/approvals/:id`
- **Description**: Get details of a specific approval request
- **Response**: `200 OK` with approval request object including steps

#### Approve Step
- **POST** `/api/approvals/:id/steps/:stepId/approve`
- **Description**: Approve a specific step in the approval process
- **Headers**: 
  - `Authorization: Bearer <token>`
  - `Content-Type: application/json`
- **Body**:
```json
{
  "userId": 2,
  "comment": "Approved based on client communication"
}
```
- **Response**: `200 OK` with updated step and request status

#### Reject Step
- **POST** `/api/approvals/:id/steps/:stepId/reject`
- **Description**: Reject a specific step in the approval process
- **Headers**: 
  - `Authorization: Bearer <token>`
  - `Content-Type: application/json`
- **Body**:
```json
{
  "userId": 2,
  "comment": "Does not meet company policy"
}
```
- **Response**: `200 OK` with updated step and request status

#### Cancel Request
- **PUT** `/api/approvals/:id/cancel`
- **Description**: Cancel an approval request (only requester can cancel)
- **Headers**: 
  - `Authorization: Bearer <token>`
  - `Content-Type: application/json`
- **Body**:
```json
{
  "userId": 1
}
```
- **Response**: `200 OK` with updated request status

#### Get Approvals for User
- **GET** `/api/approvals/user/:userId`
- **Description**: Get approval requests that require action from a specific user
- **Query Parameters**:
  - `status` (optional): Filter by status
  - `applicationId` (optional): Filter by application
  - `page` (optional): Page number (default: 1)
  - `limit` (optional): Items per page (default: 10)
- **Response**: `200 OK` with list of approval requests

### Approval Templates

#### Create Approval Template
- **POST** `/api/templates`
- **Description**: Create a new approval template
- **Headers**: 
  - `Authorization: Bearer <token>`
  - `Content-Type: application/json`
- **Body**:
```json
{
  "name": "Invoice Change Approval",
  "description": "Template for approving invoice date changes",
  "createdById": 1,
  "steps": [
    {
      "stepNumber": 1,
      "approverRole": "finance_manager",
      "required": true,
      "isParallel": false
    },
    {
      "stepNumber": 2,
      "approverRole": "director",
      "required": true,
      "isParallel": false
    }
  ]
}
```
- **Response**: `201 Created` with template object

### Users

#### Create User
- **POST** `/api/users`
- **Description**: Create a new user
- **Headers**: 
  - `Authorization: Bearer <token>`
  - `Content-Type: application/json`
- **Body**:
```json
{
  "username": "johndoe",
  "email": "john.doe@company.com",
  "password": "securePassword123",
  "fullName": "John Doe",
  "position": "Finance Manager",
  "department": "Finance"
}
```
- **Response**: `201 Created` with user object (password hash excluded)

### Applications

#### Create Application
- **POST** `/api/applications`
- **Description**: Register a new application that will use the approval system
- **Headers**: 
  - `Authorization: Bearer <token>`
  - `Content-Type: application/json`
- **Body**:
```json
{
  "name": "CRM System",
  "description": "Customer Relationship Management System",
  "webhookUrl": "https://crm.company.com/api/approval-webhook"
}
```
- **Response**: `201 Created` with application object

## Approval Workflow

The approval system follows these general steps:

1. An application creates an approval request using a template
2. The system creates step instances based on the template
3. Each step is assigned to an approver based on role or specific user assignment
4. Approvers can approve or reject steps
5. When all required steps are approved, the request is marked as approved
6. The originating application is notified via webhook

## Application Integration

To integrate with Matrix Authority:

1. Register your application via the `/api/applications` endpoint
2. When you need an approval, create an approval request via `/api/approvals`
3. Implement a webhook endpoint to receive approval status updates
4. Handle approval status changes in your application

## Example Use Cases

### CRM Approval for Margin Changes
1. CRM system detects margin change > threshold
2. Creates approval request using "Margin Change" template
3. Approval follows template: Sales Manager → Finance Manager → Director
4. CRM receives webhook when approval is complete
5. CRM updates record based on approval status

### Manufacturing - Invoice Date Change
1. Manufacturing system requests invoice date change
2. Creates approval request using "Invoice Date Change" template
3. Approval follows template: Production Manager → Finance Manager
4. Manufacturing system receives webhook and updates invoice date

### Finance - Bank Transfer
1. Finance system prepares bank transfer > threshold
2. Creates approval request using "Bank Transfer" template
3. Approval follows template: Finance Manager → Authorized Signatory
4. Finance system receives webhook and processes transfer

## Error Handling

Common error responses:
- `400 Bad Request`: Invalid request format or missing required fields
- `401 Unauthorized`: Missing or invalid authentication token
- `403 Forbidden`: User not authorized for requested action
- `404 Not Found`: Requested resource not found
- `409 Conflict`: Resource already exists (e.g., duplicate username)
- `500 Internal Server Error`: Server error occurred