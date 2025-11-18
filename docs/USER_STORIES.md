# Matrix Authority BPM - User Stories & Acceptance Criteria

**Document Information**
- **Project**: Matrix Authority BPM
- **Version**: 1.0
- **Date**: 2025-11-18
- **Product Owner**: Business Lead
- **Status**: Approved

---

## Story Template

```
As a [role]
I want [feature]
So that [benefit]

Acceptance Criteria:
✓ Criterion 1
✓ Criterion 2
✓ Criterion 3

Story Points: [1, 2, 3, 5, 8, 13, 21]
Priority: [P0-Critical, P1-High, P2-Medium, P3-Low]
Epic: [Epic Name]
Sprint: [Sprint Number]
```

---

## EPIC 1: Finance Pilot Integration

### Story 1.1: Transfer Bank Approval Request

**ID**: US-001
**Epic**: Finance Pilot
**Priority**: P0 - Critical
**Story Points**: 13

```
As a Finance staff member (requester)
I want to request approval for bank transfers
So that I can process payments after getting required approvals from Bu Dewi and Bu Melvin

Acceptance Criteria:
✓ Can create transfer request with all required fields:
  - Beneficiary name
  - Beneficiary account number
  - Bank name
  - Amount
  - Purpose/description
✓ "Request Approval" button is visible and functional
✓ Clicking button sends request to Matrix Authority API
✓ Matrix Authority creates parallel approval (Bu Dewi + Bu Melvin)
✓ Transfer status changes to "pending_approval"
✓ Success message shown to user
✓ Both Bu Dewi and Bu Melvin receive email notification within 1 minute
✓ Requester can view approval status in Finance app
✓ Link to Matrix Authority approval page provided
✓ Error handling:
  - Clear error message if API call fails
  - Transfer remains in "draft" state
  - Can retry approval request

Technical Notes:
- Use Matrix Authority SDK: npm install @iotech/matrix-authority-sdk
- API Endpoint: POST /api/Bpm/start-workflow
- Webhook URL: https://finance.iotech.my.id/api/webhook/approval

Test Scenarios:
1. Happy path: Create transfer → Request approval → Both approve → Success
2. Error: Matrix API down → Show user-friendly error
3. Edge case: Already requested → Show appropriate message
4. Performance: Response time < 2 seconds

Definition of Done:
✓ Code complete and reviewed
✓ Unit tests written (coverage > 70%)
✓ Integration tested with Matrix Authority staging
✓ Manual testing completed by QA
✓ UAT approved by Finance team
✓ Documentation updated
✓ No critical bugs
```

---

### Story 1.2: Parallel Approval Processing

**ID**: US-002
**Epic**: Finance Pilot
**Priority**: P0 - Critical
**Story Points**: 8

```
As Bu Dewi or Bu Melvin (approver)
I want to approve or reject transfer bank requests
So that I can control which transfers are processed

Acceptance Criteria:
✓ Receive email notification when approval is needed
✓ Email contains:
  - Transfer details (beneficiary, amount, purpose)
  - Requester name
  - "Review Request" link to Matrix Authority
✓ Can login to Matrix Authority
✓ See transfer in "My Approvals" list
✓ Can view complete transfer details
✓ Can see parallel approval status:
  - Bu Dewi: [Pending/Approved/Rejected]
  - Bu Melvin: [Pending/Approved/Rejected]
✓ Can approve with optional comment
✓ Can reject with mandatory comment
✓ After approval:
  - My status updates to "Approved"
  - Other approver status still shows (Pending or Approved)
  - If both approved: Request status = "Approved"
  - If one rejected: Request status = "Rejected" immediately
✓ Webhook sent to Finance app after completion
✓ Cannot approve if already acted (button disabled)
✓ Cannot approve if not assigned to me

Parallel Logic - ALL_REQUIRED:
✓ Both Bu Dewi AND Bu Melvin must approve
✓ ONE rejection = entire request rejected
✓ Bu Dewi's approval status independent of Bu Melvin
✓ Bu Melvin's approval status independent of Bu Dewi
✓ Final approval only when BOTH approved

Edge Cases:
✓ What if both try to approve simultaneously? → Both succeed
✓ What if one rejects while other is reviewing? → Rejection takes precedence
✓ What if approver is on leave? → (Future: Delegation feature)

Test Scenarios:
1. Bu Dewi approves → Bu Melvin approves → Success
2. Bu Dewi approves → Bu Melvin rejects → Rejected
3. Bu Dewi rejects → Bu Melvin's approval not needed → Rejected
4. Both approve simultaneously → No race condition

Definition of Done:
✓ Parallel approval logic implemented
✓ ALL_REQUIRED logic working correctly
✓ UI shows parallel status clearly
✓ Email notifications sent
✓ Webhook triggered correctly
✓ Unit tests pass
✓ Integration tests pass
✓ UAT passed by Bu Dewi and Bu Melvin
```

---

### Story 1.3: Webhook Callback Handler

**ID**: US-003
**Epic**: Finance Pilot
**Priority**: P0 - Critical
**Story Points**: 8

```
As Finance application
I want to receive approval status updates via webhook
So that I can automatically process approved transfers and notify users

Acceptance Criteria:
✓ Webhook endpoint exists: POST /api/webhook/approval-callback
✓ Endpoint accepts JSON payload with:
  - event type (approval.approved, approval.rejected, approval.cancelled)
  - requestId (Finance transfer ID)
  - matrixRequestId (Matrix Authority ID)
  - status (approved/rejected/cancelled)
  - approvalData (who approved, when, comments)
  - metadata (original transfer data)
✓ Signature verification (HMAC-SHA256):
  - Verify X-Matrix-Signature header
  - Reject if signature invalid (401 Unauthorized)
✓ Timestamp verification:
  - Check X-Matrix-Timestamp header
  - Reject if > 5 minutes old (prevent replay attacks)
✓ Processing for "approved" status:
  - Update transfer status to "approved"
  - Set approved_at timestamp
  - Log who approved (Bu Dewi, Bu Melvin)
  - Trigger transfer processing to bank
  - Send notification email to requester
✓ Processing for "rejected" status:
  - Update transfer status to "rejected"
  - Store rejection reason
  - Set rejected_at timestamp
  - Send notification email to requester with reason
✓ Webhook logging:
  - Log all webhook attempts
  - Store payload, status, timestamp
  - Useful for debugging
✓ Error handling:
  - Return 200 OK on success
  - Return 401 on auth failure
  - Return 500 on processing error (Matrix will retry)
✓ Performance:
  - Respond within 5 seconds
  - Process async after response (don't block)
  - Handle concurrent webhooks

Security Requirements:
✓ Signature verification mandatory
✓ Timestamp validation mandatory
✓ HTTPS only
✓ Rate limiting (max 100 req/min per application)
✓ Log suspicious activity

Test Scenarios:
1. Valid webhook (approved) → Process successfully
2. Valid webhook (rejected) → Process successfully
3. Invalid signature → Reject with 401
4. Expired timestamp → Reject with 401
5. Malformed JSON → Reject with 400
6. Processing error → Return 500 (Matrix retries)
7. Concurrent webhooks → No race conditions

Definition of Done:
✓ Webhook endpoint implemented
✓ Signature verification working
✓ All status types handled
✓ Error handling robust
✓ Unit tests pass
✓ Integration tests with Matrix Authority pass
✓ Security review passed
✓ Load tested (100 concurrent webhooks)
```

---

### Story 1.4: Buffer Journal Approval

**ID**: US-004
**Epic**: Finance Pilot
**Priority**: P1 - High
**Story Points**: 8

```
As Finance staff member
I want to request approval for buffer journal entries (HPP)
So that Bu Selly can review and approve accounting entries

Acceptance Criteria:
✓ Can create buffer journal entry with:
  - Journal type (HPP)
  - Account code
  - Debit amount
  - Credit amount
  - Description
  - Supporting documents (attachments)
✓ "Request Approval" button functional
✓ Single approver: Bu Selly
✓ Bu Selly receives email notification
✓ Bu Selly can approve/reject
✓ Webhook sent to Finance app
✓ Journal processed if approved
✓ Journal blocked if rejected

Differences from Transfer Bank:
- Single approver (not parallel)
- Different transaction type
- May have attachments
- Different business rules

Test Scenarios:
1. Create journal → Bu Selly approves → Success
2. Create journal → Bu Selly rejects → Journal blocked
3. Journal with attachments → View in approval UI

Definition of Done:
✓ Buffer journal approval working
✓ Bu Selly can approve/reject
✓ Webhook integration working
✓ UAT passed by Bu Selly
```

---

## EPIC 2: CRM Integration

### Story 2.1: TOP (Terms of Payment) Approval

**ID**: US-010
**Epic**: CRM Integration
**Priority**: P0 - Critical
**Story Points**: 13

```
As Sales staff member
I want to request approval for Terms of Payment changes
So that I can offer flexible payment terms to customers within policy

Acceptance Criteria:
✓ Can request TOP approval in quotation module
✓ Workflow rules applied automatically:
  - TOP ≤ 30 days → Auto-approve (no manual approval)
  - TOP 31-60 days → Sales Manager + Finance Manager
  - TOP > 60 days → Sales Manager + Finance Manager + Sales Director
✓ Requester sees which approval path will be taken
✓ All approvers notified via email
✓ Sequential approval (step-by-step)
✓ Can view approval progress
✓ Webhook updates CRM when approved/rejected
✓ Quotation can proceed if approved
✓ Quotation blocked if rejected

Workflow Rules:
Rule 1 (Priority 1): IF requested_top_days <= 30 THEN auto_approve
Rule 2 (Priority 2): IF requested_top_days > 30 AND requested_top_days <= 60 THEN
  Step 1: Sales Manager
  Step 2: Finance Manager (Bu Dewi)
Rule 3 (Priority 3): IF requested_top_days > 60 THEN
  Step 1: Sales Manager
  Step 2: Finance Manager (Bu Dewi)
  Step 3: Sales Director

Data Required:
- Quotation ID
- Customer name
- Customer type (VIP/Regular)
- Quotation amount
- Current TOP (days)
- Requested TOP (days)
- Reason for change
- Sales person name

Test Scenarios:
1. TOP 30 days → Auto-approved instantly
2. TOP 45 days → Manager + Finance approval
3. TOP 90 days → Manager + Finance + Director approval
4. Rejection at any step → Quotation cannot proceed

Definition of Done:
✓ Workflow rules created in database
✓ CRM integration complete
✓ All 3 rules working correctly
✓ Webhook integration working
✓ Email notifications sent
✓ UAT passed by Sales team
```

---

### Story 2.2: PO (Purchase Order) Approval

**ID**: US-011
**Epic**: CRM Integration
**Priority**: P0 - Critical
**Story Points**: 13

```
As Sales staff member
I want to request approval for Purchase Orders
So that large POs are reviewed by appropriate managers

Acceptance Criteria:
✓ Can request PO approval in CRM
✓ Amount-based workflow rules:
  - PO < Rp 10 juta → Department Manager only
  - PO Rp 10-50 juta → Manager + Finance Manager
  - PO > Rp 50 juta → Manager + Finance Manager + Director
  - PO > Rp 100 juta → Manager + Finance + Director + CEO
✓ Sequential approval process
✓ All approvers notified
✓ Can attach PO document
✓ Webhook updates CRM
✓ PO can be issued if approved

Workflow Rules:
Rule 1: IF amount < 10000000 THEN
  Step 1: Department Manager
Rule 2: IF amount >= 10000000 AND amount <= 50000000 THEN
  Step 1: Department Manager
  Step 2: Finance Manager
Rule 3: IF amount > 50000000 AND amount <= 100000000 THEN
  Step 1: Department Manager
  Step 2: Finance Manager
  Step 3: Director
Rule 4: IF amount > 100000000 THEN
  Step 1: Department Manager
  Step 2: Finance Manager
  Step 3: Director
  Step 4: CEO

Test Scenarios:
1. PO Rp 5 juta → Manager only
2. PO Rp 30 juta → Manager + Finance
3. PO Rp 75 juta → Manager + Finance + Director
4. PO Rp 150 juta → Manager + Finance + Director + CEO

Definition of Done:
✓ Workflow rules created
✓ CRM integration complete
✓ All amount thresholds working
✓ Webhook integration working
✓ UAT passed
```

---

### Story 2.3: Margin Approval

**ID**: US-012
**Epic**: CRM Integration
**Priority**: P0 - Critical
**Story Points**: 8

```
As Sales staff member
I want to request approval for quotations with below-target margin
So that I can offer competitive prices while maintaining oversight

Acceptance Criteria:
✓ System calculates margin percentage
✓ Compare with target margin (configured per product/category)
✓ Workflow rules:
  - Margin >= target → Auto-approve
  - Margin between (target - 5%) and target → Sales Manager
  - Margin < (target - 5%) → Sales Manager + Sales Director
✓ Margin calculation shown clearly
✓ Reason for below-target margin required
✓ Approval history tracked

Workflow Rules:
Rule 1: IF margin >= target_margin THEN auto_approve
Rule 2: IF margin >= (target_margin - 5) AND margin < target_margin THEN
  Step 1: Sales Manager
Rule 3: IF margin < (target_margin - 5) THEN
  Step 1: Sales Manager
  Step 2: Sales Director

Example:
- Target margin: 30%
- Actual margin: 32% → Auto-approve
- Actual margin: 27% → Sales Manager
- Actual margin: 22% → Sales Manager + Sales Director

Test Scenarios:
1. Margin 32% (target 30%) → Auto-approve
2. Margin 27% (target 30%) → Sales Manager approval
3. Margin 22% (target 30%) → Sales Manager + Director

Definition of Done:
✓ Margin calculation correct
✓ Workflow rules working
✓ CRM integration complete
✓ UAT passed
```

---

## EPIC 3: PPC & Engineer Integration

### Story 3.1: Purchase Request (PR) Approval

**ID**: US-020
**Epic**: PPC Integration
**Priority**: P0 - Critical
**Story Points**: 13

```
As PPC staff member
I want to request approval for Purchase Requests
So that materials can be procured after proper approval

Acceptance Criteria:
✓ Replace current Lite PR approval system
✓ Workflow rules:
  - PR < Rp 10 juta → Manager only
  - PR Rp 10-50 juta → Manager + Finance Director
  - PR > Rp 50 juta → Manager + Finance Director + CEO
✓ Can attach PR documents
✓ Sequential approval
✓ Webhook updates Lite system
✓ PR can proceed to procurement if approved

Current System to Replace:
- URL: https://lite.iotech.my.id/#/approval-pr/
- Keep UI same (minimal disruption)
- Backend calls Matrix Authority
- Users don't notice difference (seamless)

Migration Strategy:
- Phase 1: Parallel run (both systems active)
- Phase 2: Compare results (1 month)
- Phase 3: Full cutover
- Phase 4: Decommission old system

Test Scenarios:
1. PR Rp 5 juta → Manager approval
2. PR Rp 30 juta → Manager + Finance Director
3. PR Rp 75 juta → Manager + Finance Director + CEO
4. Compare old system vs new system (same results)

Definition of Done:
✓ Integration complete
✓ Lite backend modified
✓ Parallel run successful
✓ Results match old system
✓ Performance acceptable
✓ UAT passed by PPC team
```

---

### Story 3.2: BOM (Bill of Materials) Approval

**ID**: US-021
**Epic**: Engineer Integration
**Priority**: P1 - High
**Story Points**: 8

```
As Engineer
I want to submit BOM for approval
So that production can proceed with approved materials list

Acceptance Criteria:
✓ Replace current eng-app BOM approval (currently bypassed)
✓ Workflow:
  - Step 1: Engineering Manager
  - Step 2: Production Manager
✓ BOM details visible to approvers
✓ Can attach BOM documents
✓ Webhook updates eng-app
✓ Production can start after approval

Current System:
- URL: https://eng-app.iotech.my.id/#/bomapproval
- Currently bypassed (not in use)
- Re-activate with Matrix Authority

Test Scenarios:
1. Submit BOM → Engineering Manager approves → Production Manager approves → Success
2. Submit BOM → Engineering Manager rejects → BOM needs revision

Definition of Done:
✓ Integration complete
✓ BOM approval activated
✓ UAT passed by Engineering team
```

---

## EPIC 4: Advanced Features

### Story 4.1: Approval Delegation

**ID**: US-030
**Epic**: Advanced Features
**Priority**: P2 - Medium
**Story Points**: 8

```
As Bu Dewi (approver)
I want to delegate my approvals to Bu Santi when I'm on leave
So that approvals don't get blocked during my absence

Acceptance Criteria:
✓ Can access delegation management UI
✓ Can create temporary delegation:
  - Select delegate (Bu Santi)
  - Set start date
  - Set end date
  - Provide reason
✓ Can create permanent delegation (no end date)
✓ Delegate receives all my approval tasks
✓ Delegation shows clearly in approval UI:
  - "Bu Santi (delegated from Bu Dewi)"
✓ Can revoke delegation anytime
✓ Can view delegation history
✓ Audit trail records delegation
✓ Email notification to delegate
✓ Auto-expiry when end date reached

Business Rules:
- Can only delegate to users in same department
- Can only delegate active approvals (not historical)
- Cannot delegate to self
- Cannot create overlapping delegations

Test Scenarios:
1. Create delegation → Delegate sees tasks → Can approve
2. Delegation expires → Approvals return to original approver
3. Revoke delegation → Immediate effect

Definition of Done:
✓ UI implemented
✓ Backend logic working
✓ Email notifications sent
✓ Audit trail complete
✓ UAT passed
```

---

### Story 4.2: Timeout & Escalation

**ID**: US-031
**Epic**: Advanced Features
**Priority**: P2 - Medium
**Story Points**: 8

```
As System Administrator
I want approval requests to escalate if not responded to
So that approvals don't get stuck indefinitely

Acceptance Criteria:
✓ Configure timeout per transaction type:
  - Transfer Bank: 24 hours
  - PR: 48 hours
  - PO: 24 hours
  - BOM: 72 hours
✓ Escalation rules:
  - After 50% of timeout: Send reminder email
  - After 100% of timeout: Send urgent reminder + notify manager
  - After 150% of timeout: Escalate to manager (manager can approve)
  - After 200% of timeout: Auto-approve (if configured) or flag for review
✓ Escalation logs maintained
✓ Dashboard shows escalated approvals
✓ Manager notification includes reason for escalation

Escalation Tiers:
- Tier 1 (50% timeout): Reminder email to approver
- Tier 2 (100% timeout): Urgent reminder + notify manager
- Tier 3 (150% timeout): Escalate to manager (can approve)
- Tier 4 (200% timeout): Executive notification

Example:
Transfer Bank (24h timeout):
- 12h: Reminder email to Bu Dewi
- 24h: Urgent reminder + notify Finance Director
- 36h: Finance Director can approve on behalf of Bu Dewi
- 48h: Executive (CFO) notified

Test Scenarios:
1. Approval pending for 12h → Reminder sent
2. Approval pending for 24h → Urgent reminder + manager notified
3. Approval pending for 36h → Manager can approve
4. Approval pending for 48h → Executive notified

Definition of Done:
✓ Timeout rules configurable
✓ Background job checks timeouts
✓ Escalation logic working
✓ Email notifications sent
✓ Dashboard shows escalations
✓ UAT passed
```

---

### Story 4.3: Dashboard Analytics

**ID**: US-032
**Epic**: Advanced Features
**Priority**: P2 - Medium
**Story Points**: 8

```
As Executive/Manager
I want to see analytics dashboard for approval process
So that I can identify bottlenecks and improve efficiency

Acceptance Criteria:
✓ Dashboard shows key metrics:
  - Total pending approvals
  - Average approval time (by type)
  - Approval rate (approved vs rejected)
  - Rejection rate by approver
  - Top requesters
  - Busiest approval types
  - Bottleneck identification (slowest steps)
✓ Charts:
  - Line chart: Approval trends (last 30 days)
  - Bar chart: Approvals by department
  - Pie chart: Approval status distribution
  - Bar chart: Average time per approval type
  - Heatmap: Approval activity (by hour/day)
✓ Filters:
  - Date range
  - Department
  - Approval type
  - Status
  - Approver
✓ Export to Excel
✓ Export to PDF
✓ Scheduled email reports (weekly/monthly)

Key Metrics:
- Total approvals this month
- Pending approvals (breakdown by type)
- Average approval time: 18 hours (target: < 24h)
- On-time approval rate: 85% (target: > 90%)
- Escalation rate: 5% (target: < 5%)

Bottleneck Identification:
- Which step takes longest?
- Which approver is slowest?
- Which department has most pending?
- Which time of day is busiest?

Test Scenarios:
1. View dashboard → See all metrics
2. Filter by date range → Metrics update
3. Export to Excel → File downloaded
4. Identify bottleneck → Shows slowest step

Definition of Done:
✓ Dashboard UI implemented
✓ All charts working
✓ Export functionality working
✓ Performance good (< 3s load time)
✓ UAT passed by management
```

---

## Story Point Reference

**1 Point**: Trivial (< 1 hour)
- Update text/label
- Fix typo
- Minor UI adjustment

**2 Points**: Simple (2-4 hours)
- Add validation
- Update email template
- Simple bug fix

**3 Points**: Small (1 day)
- Add new field
- Simple API endpoint
- Basic UI component

**5 Points**: Medium (2-3 days)
- New feature (simple)
- Complex validation
- Integration with external API

**8 Points**: Large (1 week)
- New module
- Complex feature
- Multiple integrations

**13 Points**: Very Large (2 weeks)
- Major feature
- Complex integration
- Multiple components

**21 Points**: Epic (break down into smaller stories)

---

## Priority Definitions

**P0 - Critical**:
- Blocks core functionality
- Must have for MVP
- High business value
- High user impact

**P1 - High**:
- Important feature
- Needed for launch
- Significant business value
- Noticeable user impact

**P2 - Medium**:
- Nice to have
- Can defer to next release
- Moderate business value
- Some user impact

**P3 - Low**:
- Enhancement
- Future consideration
- Low business value
- Minimal user impact

---

## User Story Status

| Status | Description |
|--------|-------------|
| Draft | Story being written |
| Ready | Story ready for sprint planning |
| In Sprint | Story added to current sprint |
| In Progress | Development started |
| Code Review | Waiting for code review |
| Testing | QA testing in progress |
| Done | Meets Definition of Done |
| Accepted | Product Owner accepted |
| Released | Deployed to production |

---

## Definition of Done (DoD) Checklist

For a story to be considered "Done", it must meet ALL criteria:

✓ **Code Complete**
  - All code written and committed
  - Code follows coding standards
  - No commented-out code
  - No TODO/FIXME comments

✓ **Code Reviewed**
  - Peer reviewed by at least 1 developer
  - All review comments addressed
  - Pull request approved

✓ **Tested**
  - Unit tests written (coverage ≥ 70%)
  - Unit tests passing
  - Integration tests passing (if applicable)
  - Manual testing completed by developer
  - QA testing completed
  - All acceptance criteria met
  - No critical bugs
  - No P1 bugs without workaround

✓ **Documentation**
  - Code documented (comments where needed)
  - API documentation updated (Swagger)
  - User documentation updated (if user-facing)
  - README updated (if needed)

✓ **Deployed**
  - Deployed to development environment
  - Deployed to staging environment
  - Smoke tested in staging

✓ **Product Owner Review**
  - Demo to Product Owner
  - Product Owner acceptance
  - Meets business requirements

---

## Document Version History

| Version | Date | Author | Changes |
|---------|------|--------|---------|
| 1.0 | 2025-11-18 | Product Owner | Initial version with all Phase 1-4 stories |

---

**Total User Stories**: 15
**Total Story Points**: 155
**Estimated Duration**: 19 weeks (at 8 points per week per developer)

**Status**: Ready for Sprint Planning
