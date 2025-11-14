# Approval Use Cases

## System Overview
The Matrix Authority approval system centralizes all approval processes across different departments and applications. Each approval request follows a template that defines the approval workflow.

## CRM & Estimator Approvals

### Margin Change Approval
- **Trigger**: When margin in quotation changes beyond threshold
- **Template**: CRM-Margin-Change
- **Steps**:
  1. Sales Manager approves (role-based)
  2. Finance Manager approves (role-based)
  3. Director approves (role-based, if above threshold)

### Quotation/Value Approval
- **Trigger**: When quotation value exceeds threshold
- **Template**: CRM-Quotation-Value
- **Steps**:
  1. Sales Manager approves
  2. Finance Manager approves
  3. Director approves (if above threshold)

### BPO (Business Process Outsourcing) Approval
- **Trigger**: When creating BPO
- **Template**: CRM-BPO
- **Steps**:
  1. Sales Manager approves
  2. Operations Manager approves
  3. Director approves (if above threshold)

## Manufacturing Approvals

### Invoice Date Change Approval
- **Trigger**: Request to change invoice due date
- **Template**: MFG-Invoice-Date-Change
- **Steps**:
  1. Production Manager approves
  2. Finance Manager approves

## Engineering Approvals

### BOM List Approval
- **Trigger**: When BOM list is created/updated
- **Template**: ENG-BOM-Approval
- **Steps**:
  1. Senior Engineer approves
  2. Engineering Manager approves

### BOQ Approval (during quotation)
- **Trigger**: When BOQ is created for quotation (Pre-PO)
- **Template**: ENG-BOQ-Quotation
- **Steps**:
  1. Senior Engineer approves
  2. Sales Manager approves (for cost verification)

## Finance Approvals

### Bank Transfer Approval
- **Approvers**: Only Bu Dewi and Bu Melvin
- **Template**: FIN-Bank-Transfer
- **Steps**:
  1. Bu Dewi or Bu Melvin approves (specific user assignment)
  2. Second approval by Bu Dewi or Bu Melvin (specific user assignment)

### Buffer Journal Approval (HPP)
- **Approvers**: Bu Selly
- **Template**: FIN-Buffer-Journal-HPP
- **Steps**:
  1. Bu Selly approves (specific user assignment)

## PPC (Production Planning & Control) Approvals

### PR (Purchase Request) Approval
- **Trigger**: When PPC creates PR
- **Template**: PPC-PR
- **Steps**:
  1. PPC Supervisor approves
  2. Department Manager approves
  3. Finance Manager approves (if above threshold)

## Other Potential Approvals

### PO (Purchase Order) Approval
- **Status**: Not yet implemented
- **Template**: To be defined
- **Potential Steps**: To be determined based on company policy

### DJO (Delivery Order) Approval
- **Status**: Currently manual, not digital; only admin approves
- **Future Template**: DJO-Approval
- **Potential Steps**: To be digitized with role-based approval

## Implementation Templates

The system supports creating templates for different approval types:

### Template Structure
```
{
  "name": "Template Name",
  "description": "Description of when this template is used",
  "steps": [
    {
      "stepNumber": 1,
      "approverRole": "finance_manager",  // Role-based or specific user
      "approverUserId": null,            // Specific user (optional)
      "required": true,                  // Whether this step is required
      "isParallel": false                // Whether this can run in parallel with other steps
    }
  ]
}
```

### Sample Template Creation
```javascript
// Example: Creating a template for margin changes in CRM
const marginChangeTemplate = {
  name: "CRM Margin Change Approval",
  description: "Template for approving margin changes in quotations",
  steps: [
    {
      stepNumber: 1,
      approverRole: "sales_manager",
      required: true,
      isParallel: false
    },
    {
      stepNumber: 2,
      approverRole: "finance_manager",
      required: true,
      isParallel: false
    },
    {
      stepNumber: 3,
      approverRole: "director",
      required: false,  // Only required if margin is above threshold
      isParallel: false
    }
  ]
};
```

## Integration Flow

1. Application detects need for approval
2. Application creates approval request with appropriate template
3. Matrix Authority creates step instances based on template
4. Approvers receive notifications for pending steps
5. Approvers approve/reject through Matrix Authority
6. Matrix Authority updates approval status
7. Matrix Authority notifies requesting application via webhook
8. Requesting application updates its records based on approval status