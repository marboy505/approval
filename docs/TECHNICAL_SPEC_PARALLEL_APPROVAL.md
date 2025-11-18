# Technical Specification: Parallel Approval Logic

**Document Information**
- **Title**: Parallel Approval Logic Technical Specification
- **Version**: 1.0
- **Date**: 2025-11-18
- **Author**: System Architect
- **Status**: Final

---

## 1. Overview

### Purpose
Parallel approval allows multiple approvers to review a request simultaneously at the same step, with configurable logic for determining when the step is complete.

### Use Cases

**Finance - Transfer Bank (BOTH Required)**:
- Bu Dewi AND Bu Melvin must BOTH approve
- If ONE rejects → entire request rejected
- Used for high-security transactions

**Group Approval (ANY Required)**:
- Finance Group: Bu Dewi, Bu Melvin, Bu Santi
- ANY ONE of them can approve
- Faster processing, maintains accountability

**Majority Approval (N of M)**:
- Board of Directors (5 members)
- At least 3 out of 5 must approve
- Democratic decision making

---

## 2. Architecture

```
┌──────────────────────────────────────────────┐
│  Approval Request Created                    │
│  Step 1: Parallel Approval Required          │
└──────────────────┬───────────────────────────┘
                   │
                   ▼
┌──────────────────────────────────────────────┐
│  Create Multiple Step Instances              │
│  ┌────────────┐  ┌────────────┐             │
│  │ Instance 1 │  │ Instance 2 │             │
│  │ Bu Dewi    │  │ Bu Melvin  │             │
│  │ Status:    │  │ Status:    │             │
│  │ pending    │  │ pending    │             │
│  └────────────┘  └────────────┘             │
└──────────────────┬───────────────────────────┘
                   │
                   ▼
┌──────────────────────────────────────────────┐
│  Approver 1 Takes Action                     │
│  Bu Dewi clicks "Approve"                    │
└──────────────────┬───────────────────────────┘
                   │
                   ▼
┌──────────────────────────────────────────────┐
│  Update Instance 1                           │
│  ┌────────────┐  ┌────────────┐             │
│  │ Instance 1 │  │ Instance 2 │             │
│  │ Bu Dewi    │  │ Bu Melvin  │             │
│  │ Status:    │  │ Status:    │             │
│  │ APPROVED ✓ │  │ pending    │             │
│  └────────────┘  └────────────┘             │
└──────────────────┬───────────────────────────┘
                   │
                   ▼
┌──────────────────────────────────────────────┐
│  Check Parallel Completion Logic             │
│                                              │
│  Logic Type: ALL_REQUIRED                    │
│  Approved: 1 / 2                             │
│  Result: NOT COMPLETE (wait for Bu Melvin)   │
└──────────────────┬───────────────────────────┘
                   │
                   ▼
┌──────────────────────────────────────────────┐
│  Approver 2 Takes Action                     │
│  Bu Melvin clicks "Approve"                  │
└──────────────────┬───────────────────────────┘
                   │
                   ▼
┌──────────────────────────────────────────────┐
│  Update Instance 2                           │
│  ┌────────────┐  ┌────────────┐             │
│  │ Instance 1 │  │ Instance 2 │             │
│  │ Bu Dewi    │  │ Bu Melvin  │             │
│  │ Status:    │  │ Status:    │             │
│  │ APPROVED ✓ │  │ APPROVED ✓ │             │
│  └────────────┘  └────────────┘             │
└──────────────────┬───────────────────────────┘
                   │
                   ▼
┌──────────────────────────────────────────────┐
│  Check Parallel Completion Logic             │
│                                              │
│  Logic Type: ALL_REQUIRED                    │
│  Approved: 2 / 2                             │
│  Result: STEP COMPLETE ✓                     │
└──────────────────┬───────────────────────────┘
                   │
                   ▼
┌──────────────────────────────────────────────┐
│  Move to Next Step or Complete Request       │
└──────────────────────────────────────────────┘
```

---

## 3. Data Model

### Enhanced ApprovalStepInstances Table

```sql
ALTER TABLE ApprovalStepInstances
ADD COLUMN ParallelGroupId VARCHAR(50) NULL COMMENT 'Groups parallel instances together',
ADD COLUMN ParallelLogic ENUM('ALL_REQUIRED', 'ANY_ONE', 'MAJORITY', 'N_OF_M') DEFAULT 'ALL_REQUIRED',
ADD COLUMN RequiredApprovals INT NULL COMMENT 'For N_OF_M logic: N required approvals',
ADD COLUMN TotalApprovers INT NULL COMMENT 'For N_OF_M logic: M total approvers';

-- Index for querying parallel groups
CREATE INDEX idx_approval_steps_parallel_group ON ApprovalStepInstances(RequestId, StepNumber, ParallelGroupId);
```

### Example Data

**Transfer Bank (BOTH Required)**:
```sql
-- Request ID: 123, Step 1: Bu Dewi AND Bu Melvin

INSERT INTO ApprovalStepInstances VALUES
(1, 123, 1, 10, 'Finance Manager', 'pending', NULL, NULL, NULL, NOW(), NOW(), 'parallel-group-1', 'ALL_REQUIRED', 2, 2),
(2, 123, 1, 11, 'Finance Director', 'pending', NULL, NULL, NULL, NOW(), NOW(), 'parallel-group-1', 'ALL_REQUIRED', 2, 2);

-- Both instances have:
-- - Same RequestId (123)
-- - Same StepNumber (1)
-- - Same ParallelGroupId ('parallel-group-1')
-- - ParallelLogic = 'ALL_REQUIRED'
-- - RequiredApprovals = 2
-- - TotalApprovers = 2
```

**Finance Group (ANY ONE)**:
```sql
-- Request ID: 124, Step 1: ANY ONE of Finance Group

INSERT INTO ApprovalStepInstances VALUES
(3, 124, 1, 10, 'Finance Manager', 'pending', NULL, NULL, NULL, NOW(), NOW(), 'parallel-group-2', 'ANY_ONE', 1, 3),
(4, 124, 1, 11, 'Finance Director', 'pending', NULL, NULL, NULL, NOW(), NOW(), 'parallel-group-2', 'ANY_ONE', 1, 3),
(5, 124, 1, 12, 'Finance VP', 'pending', NULL, NULL, NULL, NOW(), NOW(), 'parallel-group-2', 'ANY_ONE', 1, 3);
```

**Board Approval (3 of 5)**:
```sql
-- Request ID: 125, Step 1: At least 3 out of 5 directors

INSERT INTO ApprovalStepInstances VALUES
(6, 125, 1, 20, 'Director', 'pending', NULL, NULL, NULL, NOW(), NOW(), 'parallel-group-3', 'N_OF_M', 3, 5),
(7, 125, 1, 21, 'Director', 'pending', NULL, NULL, NULL, NOW(), NOW(), 'parallel-group-3', 'N_OF_M', 3, 5),
(8, 125, 1, 22, 'Director', 'pending', NULL, NULL, NULL, NOW(), NOW(), 'parallel-group-3', 'N_OF_M', 3, 5),
(9, 125, 1, 23, 'Director', 'pending', NULL, NULL, NULL, NOW(), NOW(), 'parallel-group-3', 'N_OF_M', 3, 5),
(10, 125, 1, 24, 'Director', 'pending', NULL, NULL, NULL, NOW(), NOW(), 'parallel-group-3', 'N_OF_M', 3, 5);
```

---

## 4. Parallel Logic Types

### 4.1 ALL_REQUIRED (Default for Finance)

**Rules**:
- ALL approvers must approve
- ONE rejection = entire step rejected
- Step complete only when ALL approve

**Use Cases**:
- Transfer Bank (Bu Dewi + Bu Melvin)
- High-value contracts (multiple signatories)
- Compliance approvals (multiple departments)

**Implementation**:
```csharp
private bool IsParallelStepComplete_AllRequired(List<ApprovalStepInstance> instances)
{
    // All must approve
    var allApproved = instances.All(i => i.Status == "approved");

    // Any rejection fails the step
    var anyRejected = instances.Any(i => i.Status == "rejected");

    if (anyRejected)
    {
        // Mark all other instances as skipped
        foreach (var instance in instances.Where(i => i.Status == "pending"))
        {
            instance.Status = "skipped";
        }
        return true; // Step complete (rejected)
    }

    return allApproved;
}
```

**Example Flow**:
```
Initial State:
Bu Dewi:   [pending]
Bu Melvin: [pending]
→ NOT COMPLETE (waiting for both)

After Bu Dewi approves:
Bu Dewi:   [approved] ✓
Bu Melvin: [pending]
→ NOT COMPLETE (waiting for Bu Melvin)

After Bu Melvin approves:
Bu Dewi:   [approved] ✓
Bu Melvin: [approved] ✓
→ COMPLETE ✓ (step approved)

OR if Bu Melvin rejects:
Bu Dewi:   [approved] ✓
Bu Melvin: [rejected] ✗
→ COMPLETE (step rejected, entire request rejected)
```

### 4.2 ANY_ONE (Fastest Response)

**Rules**:
- ANY ONE approver can approve
- First to act determines outcome
- Other instances become "skipped"

**Use Cases**:
- Finance Group (any senior finance person)
- Manager coverage (any available manager)
- Fast-track approvals

**Implementation**:
```csharp
private bool IsParallelStepComplete_AnyOne(List<ApprovalStepInstance> instances)
{
    // Check if anyone approved
    var anyApproved = instances.Any(i => i.Status == "approved");
    if (anyApproved)
    {
        // Mark others as skipped
        foreach (var instance in instances.Where(i => i.Status == "pending"))
        {
            instance.Status = "skipped";
        }
        return true;
    }

    // Check if anyone rejected
    var anyRejected = instances.Any(i => i.Status == "rejected");
    if (anyRejected)
    {
        // Mark others as skipped
        foreach (var instance in instances.Where(i => i.Status == "pending"))
        {
            instance.Status = "skipped";
        }
        return true;
    }

    return false;
}
```

**Example Flow**:
```
Initial State:
Bu Dewi:   [pending]
Bu Melvin: [pending]
Bu Santi:  [pending]
→ NOT COMPLETE (waiting for any one)

After Bu Dewi approves:
Bu Dewi:   [approved] ✓
Bu Melvin: [skipped] (no longer needed)
Bu Santi:  [skipped] (no longer needed)
→ COMPLETE ✓ (step approved)
```

### 4.3 MAJORITY (Democratic)

**Rules**:
- More than 50% must approve
- If rejection > 50%, step rejected
- Step complete when outcome certain

**Use Cases**:
- Committee decisions
- Board voting
- Team consensus

**Implementation**:
```csharp
private bool IsParallelStepComplete_Majority(List<ApprovalStepInstance> instances)
{
    var total = instances.Count;
    var requiredMajority = (total / 2) + 1; // > 50%

    var approvedCount = instances.Count(i => i.Status == "approved");
    var rejectedCount = instances.Count(i => i.Status == "rejected");
    var pendingCount = instances.Count(i => i.Status == "pending");

    // Majority approved
    if (approvedCount >= requiredMajority)
    {
        // Mark pending as skipped
        foreach (var instance in instances.Where(i => i.Status == "pending"))
        {
            instance.Status = "skipped";
        }
        return true;
    }

    // Majority rejected
    if (rejectedCount >= requiredMajority)
    {
        // Mark pending as skipped
        foreach (var instance in instances.Where(i => i.Status == "pending"))
        {
            instance.Status = "skipped";
        }
        return true;
    }

    // Check if outcome is still possible
    // Can't reach majority approval if: approved + pending < majority
    if (approvedCount + pendingCount < requiredMajority)
    {
        // Rejection is certain
        foreach (var instance in instances.Where(i => i.Status == "pending"))
        {
            instance.Status = "skipped";
        }
        return true;
    }

    // Can't reach majority rejection if: rejected + pending < majority
    if (rejectedCount + pendingCount < requiredMajority)
    {
        // Approval is certain (but wait for actual approvals)
        // Don't skip yet, let remaining approvers act
    }

    return false;
}
```

**Example Flow (5 approvers)**:
```
Required: 3 out of 5 (majority)

State 1:
A: [approved] ✓
B: [approved] ✓
C: [pending]
D: [pending]
E: [pending]
→ NOT COMPLETE (2/5, need 1 more)

State 2:
A: [approved] ✓
B: [approved] ✓
C: [approved] ✓
D: [pending] → [skipped]
E: [pending] → [skipped]
→ COMPLETE ✓ (majority reached)

Alternative State:
A: [approved] ✓
B: [rejected] ✗
C: [rejected] ✗
D: [rejected] ✗
E: [pending] → [skipped]
→ COMPLETE (majority rejected)
```

### 4.4 N_OF_M (Flexible)

**Rules**:
- Exactly N approvals required out of M approvers
- Step complete when N approvals reached
- Step rejected when (M - N + 1) rejections reached

**Use Cases**:
- "2 out of 3 managers" approval
- "3 out of 5 board members" approval
- Flexible quorum

**Implementation**:
```csharp
private bool IsParallelStepComplete_NofM(
    List<ApprovalStepInstance> instances,
    int requiredApprovals,
    int totalApprovers)
{
    var approvedCount = instances.Count(i => i.Status == "approved");
    var rejectedCount = instances.Count(i => i.Status == "rejected");
    var pendingCount = instances.Count(i => i.Status == "pending");

    // Required approvals reached
    if (approvedCount >= requiredApprovals)
    {
        // Mark pending as skipped
        foreach (var instance in instances.Where(i => i.Status == "pending"))
        {
            instance.Status = "skipped";
        }
        return true;
    }

    // Calculate max possible approvals
    var maxPossibleApprovals = approvedCount + pendingCount;

    // Can't reach required approvals
    if (maxPossibleApprovals < requiredApprovals)
    {
        // Rejection is certain
        foreach (var instance in instances.Where(i => i.Status == "pending"))
        {
            instance.Status = "skipped";
        }
        return true;
    }

    return false;
}
```

**Example Flow (3 of 5)**:
```
Required: 3 approvals out of 5 approvers

State 1:
A: [approved] ✓
B: [approved] ✓
C: [pending]
D: [pending]
E: [pending]
→ NOT COMPLETE (2/5, need 1 more)

State 2:
A: [approved] ✓
B: [approved] ✓
C: [approved] ✓
D: [pending] → [skipped]
E: [pending] → [skipped]
→ COMPLETE ✓ (reached 3 approvals)

Rejection Scenario:
A: [rejected] ✗
B: [rejected] ✗
C: [rejected] ✗
D: [pending] → [skipped]
E: [pending] → [skipped]
→ COMPLETE (max possible = 2, can't reach 3)
```

---

## 5. Implementation

### BpmService.cs - Parallel Logic

```csharp
// File: backend/MatrixAuthority.API/Services/BpmService.cs

public async Task<ApprovalRequest> SubmitDecisionAsync(
    int stepInstanceId,
    int userId,
    string action, // "approve" or "reject"
    string comment)
{
    using var transaction = await _context.Database.BeginTransactionAsync();

    try
    {
        // 1. Get step instance
        var stepInstance = await _context.ApprovalStepInstances
            .Include(s => s.ApprovalRequest)
            .FirstOrDefaultAsync(s => s.Id == stepInstanceId);

        if (stepInstance == null)
        {
            throw new NotFoundException($"Step instance {stepInstanceId} not found");
        }

        // 2. Verify user is the assigned approver
        if (stepInstance.ApproverUserId != userId)
        {
            throw new UnauthorizedException("You are not authorized to approve this step");
        }

        // 3. Check if already actioned
        if (stepInstance.Status != "pending")
        {
            throw new BusinessException($"Step already {stepInstance.Status}");
        }

        // 4. Update step instance
        stepInstance.Status = action == "approve" ? "approved" : "rejected";
        stepInstance.ApprovedById = userId;
        stepInstance.ApprovedAt = DateTime.UtcNow;
        stepInstance.Comment = comment;
        stepInstance.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        // 5. Check if this is part of parallel approval
        if (!string.IsNullOrEmpty(stepInstance.ParallelGroupId))
        {
            await HandleParallelApprovalAsync(stepInstance);
        }
        else
        {
            // Sequential approval
            await HandleSequentialApprovalAsync(stepInstance);
        }

        await transaction.CommitAsync();

        return stepInstance.ApprovalRequest;
    }
    catch
    {
        await transaction.RollbackAsync();
        throw;
    }
}

private async Task HandleParallelApprovalAsync(ApprovalStepInstance stepInstance)
{
    var request = stepInstance.ApprovalRequest;

    // Get all instances in the same parallel group
    var parallelInstances = await _context.ApprovalStepInstances
        .Where(s =>
            s.RequestId == stepInstance.RequestId &&
            s.StepNumber == stepInstance.StepNumber &&
            s.ParallelGroupId == stepInstance.ParallelGroupId
        )
        .ToListAsync();

    // Check if parallel step is complete
    bool isComplete = false;
    bool isApproved = false;

    switch (stepInstance.ParallelLogic)
    {
        case "ALL_REQUIRED":
            isComplete = IsParallelStepComplete_AllRequired(parallelInstances, out isApproved);
            break;

        case "ANY_ONE":
            isComplete = IsParallelStepComplete_AnyOne(parallelInstances, out isApproved);
            break;

        case "MAJORITY":
            isComplete = IsParallelStepComplete_Majority(parallelInstances, out isApproved);
            break;

        case "N_OF_M":
            isComplete = IsParallelStepComplete_NofM(
                parallelInstances,
                stepInstance.RequiredApprovals ?? 0,
                stepInstance.TotalApprovers ?? parallelInstances.Count,
                out isApproved
            );
            break;

        default:
            throw new NotSupportedException($"Parallel logic {stepInstance.ParallelLogic} not supported");
    }

    if (isComplete)
    {
        if (isApproved)
        {
            // Move to next step
            await MoveToNextStepAsync(request);
        }
        else
        {
            // Reject entire request
            request.Status = "rejected";
            request.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // Send webhook
            await _webhookService.SendApprovalStatusWebhookAsync(request);

            // Send email notifications
            await _notificationService.SendRejectionNotificationAsync(request);
        }
    }
}

private bool IsParallelStepComplete_AllRequired(
    List<ApprovalStepInstance> instances,
    out bool isApproved)
{
    var allApproved = instances.All(i => i.Status == "approved");
    var anyRejected = instances.Any(i => i.Status == "rejected");

    if (anyRejected)
    {
        // Mark all pending as skipped
        foreach (var instance in instances.Where(i => i.Status == "pending"))
        {
            instance.Status = "skipped";
            instance.UpdatedAt = DateTime.UtcNow;
        }
        isApproved = false;
        return true;
    }

    if (allApproved)
    {
        isApproved = true;
        return true;
    }

    isApproved = false;
    return false;
}

private bool IsParallelStepComplete_AnyOne(
    List<ApprovalStepInstance> instances,
    out bool isApproved)
{
    var anyApproved = instances.Any(i => i.Status == "approved");
    var anyRejected = instances.Any(i => i.Status == "rejected");

    if (anyApproved || anyRejected)
    {
        // Mark all pending as skipped
        foreach (var instance in instances.Where(i => i.Status == "pending"))
        {
            instance.Status = "skipped";
            instance.UpdatedAt = DateTime.UtcNow;
        }

        isApproved = anyApproved;
        return true;
    }

    isApproved = false;
    return false;
}

private bool IsParallelStepComplete_Majority(
    List<ApprovalStepInstance> instances,
    out bool isApproved)
{
    var total = instances.Count;
    var requiredMajority = (total / 2) + 1;

    var approvedCount = instances.Count(i => i.Status == "approved");
    var rejectedCount = instances.Count(i => i.Status == "rejected");
    var pendingCount = instances.Count(i => i.Status == "pending");

    // Majority approved
    if (approvedCount >= requiredMajority)
    {
        foreach (var instance in instances.Where(i => i.Status == "pending"))
        {
            instance.Status = "skipped";
            instance.UpdatedAt = DateTime.UtcNow;
        }
        isApproved = true;
        return true;
    }

    // Majority rejected
    if (rejectedCount >= requiredMajority)
    {
        foreach (var instance in instances.Where(i => i.Status == "pending"))
        {
            instance.Status = "skipped";
            instance.UpdatedAt = DateTime.UtcNow;
        }
        isApproved = false;
        return true;
    }

    // Check if outcome is certain
    if (approvedCount + pendingCount < requiredMajority)
    {
        // Can't reach majority approval
        foreach (var instance in instances.Where(i => i.Status == "pending"))
        {
            instance.Status = "skipped";
            instance.UpdatedAt = DateTime.UtcNow;
        }
        isApproved = false;
        return true;
    }

    isApproved = false;
    return false;
}

private bool IsParallelStepComplete_NofM(
    List<ApprovalStepInstance> instances,
    int requiredApprovals,
    int totalApprovers,
    out bool isApproved)
{
    var approvedCount = instances.Count(i => i.Status == "approved");
    var rejectedCount = instances.Count(i => i.Status == "rejected");
    var pendingCount = instances.Count(i => i.Status == "pending");

    // Required approvals reached
    if (approvedCount >= requiredApprovals)
    {
        foreach (var instance in instances.Where(i => i.Status == "pending"))
        {
            instance.Status = "skipped";
            instance.UpdatedAt = DateTime.UtcNow;
        }
        isApproved = true;
        return true;
    }

    // Can't reach required approvals
    var maxPossibleApprovals = approvedCount + pendingCount;
    if (maxPossibleApprovals < requiredApprovals)
    {
        foreach (var instance in instances.Where(i => i.Status == "pending"))
        {
            instance.Status = "skipped";
            instance.UpdatedAt = DateTime.UtcNow;
        }
        isApproved = false;
        return true;
    }

    isApproved = false;
    return false;
}
```

---

## 6. UI Considerations

### Approver View

**Show Parallel Status**:
```vue
<template>
  <v-card>
    <v-card-title>Transfer Bank Approval</v-card-title>

    <v-card-text>
      <!-- Parallel approval info -->
      <v-alert type="info" outlined>
        <strong>Parallel Approval Required</strong><br/>
        This request requires approval from BOTH approvers:

        <v-list dense class="mt-2">
          <v-list-item v-for="approver in parallelApprovers" :key="approver.id">
            <v-list-item-icon>
              <v-icon :color="getStatusColor(approver.status)">
                {{ getStatusIcon(approver.status) }}
              </v-icon>
            </v-list-item-icon>
            <v-list-item-content>
              <v-list-item-title>{{ approver.name }}</v-list-item-title>
              <v-list-item-subtitle>
                {{ getStatusText(approver.status) }}
                {{ approver.approvedAt ? ' - ' + formatDate(approver.approvedAt) : '' }}
              </v-list-item-subtitle>
            </v-list-item-content>
          </v-list-item>
        </v-list>
      </v-alert>

      <!-- Approval details -->
      <div class="mt-4">
        <strong>Amount:</strong> Rp {{ formatCurrency(request.amount) }}<br/>
        <strong>Beneficiary:</strong> {{ request.beneficiaryName }}<br/>
        <strong>Bank:</strong> {{ request.bankName }}
      </div>
    </v-card-text>

    <v-card-actions>
      <v-btn color="success" @click="approve" :disabled="!canApprove">
        Approve
      </v-btn>
      <v-btn color="error" outlined @click="reject" :disabled="!canApprove">
        Reject
      </v-btn>
    </v-card-actions>
  </v-card>
</template>

<script>
export default {
  computed: {
    canApprove() {
      // Check if current user is one of the approvers and hasn't acted yet
      const myInstance = this.parallelApprovers.find(
        a => a.userId === this.currentUserId
      );
      return myInstance && myInstance.status === 'pending';
    }
  },
  methods: {
    getStatusColor(status) {
      const colors = {
        pending: 'grey',
        approved: 'success',
        rejected: 'error',
        skipped: 'grey'
      };
      return colors[status] || 'grey';
    },
    getStatusIcon(status) {
      const icons = {
        pending: 'mdi-clock-outline',
        approved: 'mdi-check-circle',
        rejected: 'mdi-close-circle',
        skipped: 'mdi-minus-circle'
      };
      return icons[status] || 'mdi-help-circle';
    },
    getStatusText(status) {
      const texts = {
        pending: 'Pending',
        approved: 'Approved',
        rejected: 'Rejected',
        skipped: 'Skipped (no longer needed)'
      };
      return texts[status] || status;
    }
  }
}
</script>
```

---

## 7. Testing

### Test Cases

**TC-001: ALL_REQUIRED - Both Approve**
```
Given: Transfer Bank request with Bu Dewi AND Bu Melvin required
When: Bu Dewi approves
Then: Status = pending (waiting for Bu Melvin)
When: Bu Melvin approves
Then: Status = approved, step complete
```

**TC-002: ALL_REQUIRED - One Rejects**
```
Given: Transfer Bank request with Bu Dewi AND Bu Melvin required
When: Bu Dewi approves
Then: Status = pending
When: Bu Melvin rejects
Then: Status = rejected, entire request rejected, Bu Dewi's approval doesn't matter
```

**TC-003: ANY_ONE - First Approves**
```
Given: Finance Group request (Bu Dewi, Bu Melvin, Bu Santi) - ANY ONE
When: Bu Dewi approves
Then: Status = approved, step complete, Bu Melvin and Bu Santi skipped
```

**TC-004: MAJORITY - 3 of 5**
```
Given: Board approval (5 directors) - majority required
When: Director A approves
And: Director B approves
Then: Status = pending (2/5, need 1 more for majority)
When: Director C approves
Then: Status = approved, step complete, Directors D and E skipped
```

**TC-005: N_OF_M - 2 of 3**
```
Given: Manager approval (3 managers) - 2 required
When: Manager A approves
Then: Status = pending (1/3, need 1 more)
When: Manager B approves
Then: Status = approved, step complete, Manager C skipped
```

**TC-006: N_OF_M - Can't Reach Required**
```
Given: Manager approval (3 managers) - 2 required
When: Manager A rejects
And: Manager B rejects
Then: Status = rejected (max possible = 1, can't reach 2), Manager C skipped
```

### Unit Tests

```csharp
[Fact]
public void IsParallelComplete_AllRequired_BothApprove_ReturnsTrue()
{
    // Arrange
    var instances = new List<ApprovalStepInstance>
    {
        new() { Status = "approved" },
        new() { Status = "approved" }
    };

    // Act
    var isComplete = IsParallelStepComplete_AllRequired(instances, out var isApproved);

    // Assert
    Assert.True(isComplete);
    Assert.True(isApproved);
}

[Fact]
public void IsParallelComplete_AllRequired_OneRejects_ReturnsTrueFalse()
{
    // Arrange
    var instances = new List<ApprovalStepInstance>
    {
        new() { Status = "approved" },
        new() { Status = "rejected" }
    };

    // Act
    var isComplete = IsParallelStepComplete_AllRequired(instances, out var isApproved);

    // Assert
    Assert.True(isComplete);
    Assert.False(isApproved);
}

[Fact]
public void IsParallelComplete_AnyOne_FirstApproves_ReturnsTrue()
{
    // Arrange
    var instances = new List<ApprovalStepInstance>
    {
        new() { Status = "approved" },
        new() { Status = "pending" },
        new() { Status = "pending" }
    };

    // Act
    var isComplete = IsParallelStepComplete_AnyOne(instances, out var isApproved);

    // Assert
    Assert.True(isComplete);
    Assert.True(isApproved);
    Assert.Equal(2, instances.Count(i => i.Status == "skipped"));
}

[Fact]
public void IsParallelComplete_NofM_ReachesRequired_ReturnsTrue()
{
    // Arrange: 3 of 5 required
    var instances = new List<ApprovalStepInstance>
    {
        new() { Status = "approved" },
        new() { Status = "approved" },
        new() { Status = "approved" },
        new() { Status = "pending" },
        new() { Status = "pending" }
    };

    // Act
    var isComplete = IsParallelStepComplete_NofM(instances, 3, 5, out var isApproved);

    // Assert
    Assert.True(isComplete);
    Assert.True(isApproved);
    Assert.Equal(2, instances.Count(i => i.Status == "skipped"));
}
```

---

## 8. Performance Optimization

### Database Queries

**Efficient parallel group query**:
```csharp
// Load all parallel instances in one query
var parallelInstances = await _context.ApprovalStepInstances
    .Where(s =>
        s.RequestId == requestId &&
        s.StepNumber == stepNumber &&
        s.ParallelGroupId == parallelGroupId
    )
    .AsNoTracking() // Read-only
    .ToListAsync();
```

**Use indexes**:
```sql
CREATE INDEX idx_approval_steps_parallel
ON ApprovalStepInstances(RequestId, StepNumber, ParallelGroupId, Status);
```

---

## 9. Edge Cases

### What if approver is unavailable?

**Delegation feature** (future):
```
If Bu Dewi is on leave:
- Bu Dewi delegates to Bu Santi
- Bu Santi sees Bu Dewi's approval tasks
- Bu Santi can approve on behalf of Bu Dewi
```

### What if approval times out?

**Escalation feature** (future):
```
If no response after 24 hours:
- Send reminder email
- Escalate to manager
- Auto-skip if configured
```

---

## Document Version History

| Version | Date | Author | Changes |
|---------|------|--------|---------|
| 1.0 | 2025-11-18 | System Architect | Initial version |

---

**Status**: Ready for Implementation
