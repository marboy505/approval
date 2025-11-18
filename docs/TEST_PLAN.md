# Matrix Authority BPM - Master Test Plan

**Document Information**
- **Project**: Matrix Authority BPM - Full Implementation
- **Version**: 1.0
- **Date**: 2025-11-18
- **Test Manager**: QA Lead
- **Status**: Draft

---

## 1. Test Strategy

### Testing Pyramid

```
                  /\
                 /  \
                / E2E \          Manual Testing
               /  UI   \         User Acceptance
              /─────────\       ──────────────────
             /           \
            / Integration \     API Testing
           /   Tests      \    Integration Testing
          /───────────────\   ──────────────────────
         /                 \
        /   Unit Tests      \  Component Testing
       /  (70% coverage)     \ Mock Testing
      /─────────────────────\ ────────────────────
```

### Test Levels

| Level | Coverage | Tool | Responsibility |
|-------|----------|------|----------------|
| Unit Tests | 70% | xUnit, Moq | Developers |
| Integration Tests | API endpoints | Postman, xUnit | QA + Developers |
| System Tests | End-to-end flows | Manual, Selenium | QA Team |
| UAT | Business workflows | Manual | Business Users |
| Performance Tests | Load & stress | k6, JMeter | DevOps + QA |
| Security Tests | Vulnerabilities | OWASP ZAP, Manual | Security Team |

---

## 2. Test Scope

### In Scope

**Phase 1 - Finance Pilot**:
- Transfer Bank approval (parallel)
- Buffer Journal approval (single)
- Invoice Date Change approval
- Webhook integration with Finance app
- Email notifications

**Phase 2 - CRM Integration**:
- TOP approval (conditional)
- PO approval (conditional)
- Margin approval (conditional)
- Quotation approval (conditional)
- BPO approval

**Phase 3 - PPC & Engineer**:
- PR approval (sequential)
- BOM approval
- BOQ approval

**Phase 4 - Complete Integration**:
- Warehouse approvals (TBD)
- Social Media approvals (TBD)
- Manufacturing PO

**Phase 5 - Enhancements**:
- Delegation feature
- Timeout & escalation
- Dashboard analytics
- CI/CD pipeline

### Out of Scope

- Performance testing beyond 100 concurrent users
- Mobile app testing (no mobile app yet)
- Third-party integrations beyond defined apps
- Penetration testing (separate engagement)

---

## 3. Test Environment

### Environments

| Environment | Purpose | URL | Database | Data |
|-------------|---------|-----|----------|------|
| Development | Developer testing | http://localhost:8080 | db_matrix_dev | Seed data |
| Staging | QA testing | https://approval-staging.iotech.my.id | db_matrix_staging | Sanitized prod data |
| UAT | User acceptance | https://approval-uat.iotech.my.id | db_matrix_uat | Production-like data |
| Production | Live system | https://approval.iotech.my.id | db_matrix_prod | Real data |

### Test Data Strategy

**Development**:
- Use db-seed.sql for baseline data
- Create test-specific data as needed
- Reset database between test runs

**Staging**:
- Copy sanitized production data weekly
- Mask sensitive information (emails, account numbers)
- Maintain 1000+ approval requests for testing

**UAT**:
- Production-like data
- Real user accounts (test mode)
- Limited to UAT participants

---

## 4. Test Cases by Feature

### 4.1 Finance Pilot - Transfer Bank Approval

#### TC-FIN-001: Transfer Bank - Both Approve (Happy Path)

**Priority**: P0 (Critical)
**Type**: Functional
**Preconditions**:
- Finance app integrated with Matrix Authority
- Bu Dewi and Bu Melvin have active accounts
- Transfer request exists (ID: TEST-001, Amount: Rp 10,000,000)

**Test Steps**:
1. Login to Finance app as requester
2. Create transfer bank request
   - Beneficiary: PT Test Company
   - Account: 1234567890
   - Bank: BCA
   - Amount: Rp 10,000,000
   - Purpose: Vendor payment
3. Click "Request Approval" button
4. Verify success message shown
5. Verify transfer status = "pending_approval"
6. Check email inbox for Bu Dewi
7. Check email inbox for Bu Melvin
8. Login to Matrix Authority as Bu Dewi
9. Navigate to "My Approvals"
10. Find transfer TEST-001
11. Click "View Details"
12. Review transfer information
13. Click "Approve"
14. Add comment: "Verified, approved"
15. Submit approval
16. Verify success message
17. Verify Bu Dewi's status = "approved"
18. Verify Bu Melvin's status still = "pending"
19. Verify overall request status still = "pending"
20. Login to Matrix Authority as Bu Melvin
21. Navigate to "My Approvals"
22. Find transfer TEST-001
23. Click "Approve"
24. Submit approval
25. Verify success message
26. Verify Bu Melvin's status = "approved"
27. Verify overall request status = "approved"
28. Login to Finance app
29. Navigate to transfer TEST-001
30. Verify status = "approved"
31. Verify "Approved by" shows both Bu Dewi and Bu Melvin
32. Verify "Approved at" timestamp
33. Check webhook logs in Matrix Authority
34. Verify webhook sent to Finance app
35. Verify webhook status = 200 OK

**Expected Results**:
✓ Transfer approved after both approvers approve
✓ Email notifications sent to both approvers
✓ Webhook callback successful
✓ Finance app status updated correctly
✓ Audit trail complete

**Test Data**:
```json
{
  "transfer_id": "TEST-001",
  "beneficiary_name": "PT Test Company",
  "beneficiary_account": "1234567890",
  "bank_name": "BCA",
  "amount": 10000000,
  "purpose": "Vendor payment",
  "requester_id": 5
}
```

---

#### TC-FIN-002: Transfer Bank - One Rejects

**Priority**: P0 (Critical)
**Type**: Negative Testing

**Test Steps**:
1-14. Same as TC-FIN-001 (Bu Dewi approves)
15. Login as Bu Melvin
16. Click "Reject"
17. Enter rejection reason: "Beneficiary not in approved vendor list"
18. Submit rejection
19. Verify success message
20. Verify overall request status = "rejected"
21. Verify webhook sent
22. Login to Finance app
23. Verify transfer status = "rejected"
24. Verify rejection reason displayed
25. Verify requester notified via email

**Expected Results**:
✓ Transfer rejected when one approver rejects
✓ Bu Dewi's approval doesn't matter
✓ Rejection reason captured
✓ Requester notified
✓ No money transferred

---

#### TC-FIN-003: Transfer Bank - Parallel Approval UI

**Priority**: P1 (High)
**Type**: UI/UX Testing

**Test Steps**:
1. Login as Bu Dewi
2. View transfer approval request
3. Verify parallel approval indicator shown
4. Verify list of all approvers displayed:
   - Bu Dewi (You) - Pending
   - Bu Melvin - Pending
5. Verify status icons are correct
6. Approve request
7. Refresh page
8. Verify updated status:
   - Bu Dewi (You) - Approved ✓
   - Bu Melvin - Pending
9. Verify waiting message: "Waiting for Bu Melvin to approve"
10. Login as Bu Melvin
11. Verify Bu Dewi's approval shown
12. Approve request
13. Verify both approved
14. Verify "Request Approved" message

**Expected Results**:
✓ Clear indication of parallel approval
✓ Real-time status updates
✓ User-friendly interface
✓ No confusion about workflow

---

### 4.2 Workflow Rules Engine

#### TC-RULE-001: TOP Approval - 30 Days (Auto Approve)

**Priority**: P0
**Type**: Functional

**Test Steps**:
1. Create quotation in CRM
2. Set TOP = 30 days
3. Request approval
4. Verify NO approval steps created
5. Verify status = "approved" immediately
6. Verify webhook sent to CRM
7. Verify quotation can proceed

**Expected Results**:
✓ Auto-approved within 30 days policy
✓ No manual approval needed
✓ Fast processing

---

#### TC-RULE-002: TOP Approval - 45 Days (Manager + Finance)

**Priority**: P0
**Type**: Functional

**Test Steps**:
1. Create quotation in CRM
2. Set TOP = 45 days
3. Request approval
4. Verify 2 approval steps created:
   - Step 1: Sales Manager
   - Step 2: Finance Manager (Bu Dewi)
5. Sales Manager approves
6. Verify step 2 activated
7. Bu Dewi approves
8. Verify request approved
9. Verify webhook sent

**Expected Results**:
✓ Correct workflow applied
✓ Sequential approval working
✓ 31-60 days rule matched

---

#### TC-RULE-003: TOP Approval - 90 Days (Manager + Finance + Director)

**Priority**: P0
**Type**: Functional

**Test Steps**:
1. Create quotation with TOP = 90 days
2. Request approval
3. Verify 3 steps created:
   - Step 1: Sales Manager
   - Step 2: Finance Manager
   - Step 3: Sales Director
4. All approve sequentially
5. Verify approved

**Expected Results**:
✓ Extended TOP rule applied
✓ All 3 approvals required
✓ >60 days rule matched

---

### 4.3 Webhook Integration

#### TC-WEBHOOK-001: Webhook Delivery Success

**Priority**: P0
**Type**: Integration

**Test Steps**:
1. Setup webhook endpoint (mock server)
2. Create approval request
3. Complete approval
4. Verify webhook POST sent
5. Verify headers include:
   - Content-Type: application/json
   - X-Matrix-Signature: [HMAC]
   - X-Matrix-Timestamp: [ISO 8601]
6. Verify payload structure correct
7. Verify signature valid
8. Return 200 OK
9. Check webhook log
10. Verify status = "success"
11. Verify response logged

**Expected Results**:
✓ Webhook delivered successfully
✓ Signature valid
✓ Payload complete
✓ Logged correctly

---

#### TC-WEBHOOK-002: Webhook Retry on Failure

**Priority**: P0
**Type**: Error Handling

**Test Steps**:
1. Setup webhook endpoint to fail (return 500)
2. Complete approval
3. Verify webhook attempt 1 fails
4. Verify system waits 2 seconds
5. Verify webhook attempt 2 fails
6. Verify system waits 4 seconds
7. Verify webhook attempt 3 fails
8. Check webhook logs
9. Verify 3 attempts logged
10. Verify all marked as failed

**Expected Results**:
✓ Retry mechanism works
✓ Exponential backoff applied
✓ All attempts logged
✓ Error handling correct

---

#### TC-WEBHOOK-003: Webhook Signature Verification

**Priority**: P0
**Type**: Security

**Test Steps**:
1. Send webhook with invalid signature
2. Verify receiver rejects (401)
3. Send webhook with valid signature
4. Verify receiver accepts (200)
5. Send webhook with expired timestamp
6. Verify receiver rejects (401)

**Expected Results**:
✓ Invalid signatures rejected
✓ Valid signatures accepted
✓ Timestamp validation works
✓ Security maintained

---

### 4.4 Email Notifications

#### TC-EMAIL-001: Approval Request Email

**Priority**: P1
**Type**: Functional

**Test Steps**:
1. Create approval request
2. Check approver's email
3. Verify email received within 1 minute
4. Verify email subject: "New Approval Request: [Title]"
5. Verify email body contains:
   - Request title
   - Requester name
   - Amount (if applicable)
   - Brief description
   - "Review Request" button/link
6. Click link
7. Verify redirects to Matrix Authority
8. Verify correct request opened

**Expected Results**:
✓ Email sent promptly
✓ All information present
✓ Link works correctly
✓ Professional formatting

---

#### TC-EMAIL-002: Approval Reminder Email

**Priority**: P2
**Type**: Functional (Future)

**Test Steps**:
1. Create approval request
2. Wait 24 hours (or mock time)
3. Verify reminder email sent
4. Check email content
5. Verify "Action Required" emphasis
6. Verify original request details

**Expected Results**:
✓ Reminder sent after timeout
✓ Clear call to action
✓ Not annoying (max 1 per day)

---

### 4.5 Performance Testing

#### TC-PERF-001: Concurrent Approval Requests

**Priority**: P1
**Type**: Performance

**Test Setup**:
- Load testing tool: k6 or JMeter
- Concurrent users: 50
- Duration: 5 minutes
- Ramp-up: 10 seconds

**Test Steps**:
1. Setup 50 virtual users
2. Each user creates 1 approval request per minute
3. Monitor response times
4. Monitor error rate
5. Monitor database connections
6. Monitor CPU/memory usage

**Success Criteria**:
- Average response time: < 500ms
- 95th percentile: < 1000ms
- 99th percentile: < 2000ms
- Error rate: < 1%
- No database deadlocks

---

#### TC-PERF-002: Webhook Delivery Performance

**Priority**: P1
**Type**: Performance

**Test Steps**:
1. Complete 100 approvals simultaneously
2. Measure webhook delivery time
3. Check all webhooks delivered
4. Verify no duplicates

**Success Criteria**:
- All webhooks delivered within 10 seconds
- No webhook lost
- No duplicates
- System stable

---

### 4.6 Security Testing

#### TC-SEC-001: SQL Injection

**Priority**: P0
**Type**: Security

**Test Steps**:
1. Try SQL injection in approval title
   - Input: `'; DROP TABLE Users; --`
2. Try SQL injection in comment
   - Input: `' OR '1'='1`
3. Try SQL injection in search
4. Verify no SQL error
5. Verify data not corrupted
6. Verify logs show attempted attack

**Expected Results**:
✓ All inputs sanitized
✓ No SQL injection possible
✓ Attacks logged

---

#### TC-SEC-002: XSS (Cross-Site Scripting)

**Priority**: P0
**Type**: Security

**Test Steps**:
1. Try XSS in approval title
   - Input: `<script>alert('XSS')</script>`
2. Try XSS in comment
3. View approval in UI
4. Verify script not executed
5. Verify HTML escaped

**Expected Results**:
✓ All outputs escaped
✓ No XSS possible
✓ User data safe

---

#### TC-SEC-003: Authorization Bypass

**Priority**: P0
**Type**: Security

**Test Steps**:
1. Login as User A
2. Get approval ID assigned to User B
3. Try to approve using API
4. Verify 403 Forbidden
5. Try to view details
6. Verify 403 Forbidden
7. Verify audit log recorded attempt

**Expected Results**:
✓ Authorization enforced
✓ No bypass possible
✓ Attempts logged

---

#### TC-SEC-004: JWT Token Security

**Priority**: P0
**Type**: Security

**Test Steps**:
1. Login and get JWT token
2. Try to modify token payload
3. Try to access API with modified token
4. Verify 401 Unauthorized
5. Try expired token
6. Verify 401 Unauthorized
7. Try token of different user
8. Verify 403 Forbidden

**Expected Results**:
✓ Token integrity verified
✓ Expiration enforced
✓ User isolation maintained

---

## 5. User Acceptance Testing (UAT)

### UAT Schedule

**Week 53 - Finance Pilot UAT**

| Date | Time | Participant | Role | Focus Area |
|------|------|-------------|------|------------|
| Mon 10:00 | 1h | Bu Dewi | Approver | Transfer Bank approval |
| Mon 14:00 | 1h | Bu Melvin | Approver | Transfer Bank approval |
| Tue 10:00 | 1h | Bu Selly | Approver | Buffer Journal approval |
| Tue 14:00 | 1.5h | Finance Staff (3) | Requester | Create & track requests |

### UAT Exit Criteria

- [ ] All P0 bugs fixed
- [ ] All P1 bugs have workaround
- [ ] User satisfaction score ≥ 4/5
- [ ] All participants signed off
- [ ] Training materials approved
- [ ] User manual approved

---

## 6. Test Execution Tracking

### Test Metrics

**Daily Tracking**:
```
Tests Planned:     150
Tests Executed:    120
Tests Passed:      110
Tests Failed:      8
Tests Blocked:     2
Pass Rate:         91.7%
```

**Defect Tracking**:
```
Bugs Found:        15
Critical (P0):     2  ← Must fix before release
High (P1):         5  ← Must fix before release
Medium (P2):       6  ← Fix if time allows
Low (P3):          2  ← Defer to next release
```

### Test Execution Report Template

```markdown
## Test Execution Report - [Date]

**Sprint**: Sprint 1 - Finance Pilot
**Environment**: Staging
**Tester**: QA Engineer Name

### Summary
- Tests Executed: 25
- Passed: 23 (92%)
- Failed: 2 (8%)
- Blocked: 0

### Failed Tests
1. TC-FIN-003: Parallel approval UI
   - Issue: Status not updating real-time
   - Bug ID: BUG-001
   - Severity: P1

2. TC-EMAIL-001: Approval request email
   - Issue: Email subject line truncated
   - Bug ID: BUG-002
   - Severity: P2

### Observations
- Performance is good (avg 300ms response time)
- UI is intuitive
- Need better error messages

### Recommendations
- Add loading indicators
- Improve email template
- Add more validation
```

---

## 7. Defect Management

### Bug Report Template

```markdown
## Bug Report

**Bug ID**: BUG-001
**Title**: Parallel approval status not updating in real-time
**Severity**: P1 (High)
**Priority**: High
**Status**: Open
**Found By**: QA Engineer
**Date**: 2025-12-20
**Environment**: Staging

### Description
When Bu Dewi approves a transfer, the UI doesn't update Bu Melvin's view to show Bu Dewi's approval without page refresh.

### Steps to Reproduce
1. Login as Bu Dewi
2. Approve transfer TEST-001
3. Keep Bu Melvin's browser open (don't refresh)
4. Bu Melvin's view still shows Bu Dewi as "Pending"

### Expected Behavior
Bu Melvin should see Bu Dewi's approval status update automatically (via WebSocket or polling).

### Actual Behavior
Status remains "Pending" until page refresh.

### Screenshots
[Attach screenshot]

### Workaround
Refresh page to see updated status.

### Impact
- Users may get confused
- May approve/reject without seeing others' decisions

### Suggested Fix
Implement SignalR real-time updates or add polling (30 seconds).
```

### Severity Definitions

| Severity | Description | Example | Fix Timeline |
|----------|-------------|---------|--------------|
| P0 - Critical | System crash, data loss, security breach | SQL injection vulnerability | Immediate (same day) |
| P1 - High | Major feature broken, blocking users | Can't approve requests | 1-2 days |
| P2 - Medium | Feature partially broken, workaround exists | UI formatting issue | 3-5 days |
| P3 - Low | Minor cosmetic issue, no impact | Typo in text | Next sprint |

---

## 8. Test Automation

### Automated Test Coverage

**Unit Tests (Backend)**:
```csharp
// File: backend/MatrixAuthority.Tests/BpmServiceTests.cs

[Fact]
public async Task StartWorkflow_ValidRequest_CreatesApprovalRequest()
{
    // Arrange
    var mockContext = CreateMockDbContext();
    var service = new BpmService(mockContext, ...);

    // Act
    var result = await service.StartWorkflowAsync(
        applicationId: 1,
        transactionType: "PR_APPROVAL",
        transactionId: "PR-001",
        requesterUserId: 5,
        payload: new Dictionary<string, object>
        {
            { "amount", 50000000 }
        }
    );

    // Assert
    Assert.NotNull(result);
    Assert.Equal("pending", result.Status);
    Assert.Equal("PR-001", result.RequestId);
}
```

**Integration Tests**:
```csharp
[Fact]
public async Task EndToEnd_FinanceTransferBank_BothApprove_Success()
{
    // Arrange: Create test data
    var app = await CreateTestApplication();
    var requester = await CreateTestUser("requester");
    var dewi = await CreateTestUser("dewi");
    var melvin = await CreateTestUser("melvin");

    // Act: Create approval request
    var createResponse = await _client.PostAsync("/api/Bpm/start-workflow", ...);
    var requestId = ...; // Extract from response

    // Act: Bu Dewi approves
    await _client.PostAsync($"/api/Bpm/steps/{dewiStepId}/submit", new {
        action = "approve",
        userId = dewi.Id
    });

    // Act: Bu Melvin approves
    await _client.PostAsync($"/api/Bpm/steps/{melvinStepId}/submit", new {
        action = "approve",
        userId = melvin.Id
    });

    // Assert: Request approved
    var statusResponse = await _client.GetAsync($"/api/approval/{requestId}");
    var status = await statusResponse.Content.ReadAsAsync<ApprovalRequest>();
    Assert.Equal("approved", status.Status);

    // Assert: Webhook sent
    var webhookLogs = await _context.WebhookLogs
        .Where(w => w.RequestId == requestId)
        .ToListAsync();
    Assert.Single(webhookLogs);
    Assert.True(webhookLogs[0].IsSuccess);
}
```

**API Tests (Postman Collection)**:
```json
{
  "name": "Matrix Authority API Tests",
  "item": [
    {
      "name": "Auth - Login",
      "request": {
        "method": "POST",
        "url": "{{baseUrl}}/api/User/login",
        "body": {
          "mode": "raw",
          "raw": "{\n  \"username\": \"admin\",\n  \"password\": \"test123\"\n}"
        }
      },
      "event": [
        {
          "listen": "test",
          "script": {
            "exec": [
              "pm.test(\"Status is 200\", () => {",
              "  pm.response.to.have.status(200);",
              "});",
              "",
              "pm.test(\"Token received\", () => {",
              "  const json = pm.response.json();",
              "  pm.expect(json).to.have.property('token');",
              "  pm.environment.set('token', json.token);",
              "});"
            ]
          }
        }
      ]
    }
  ]
}
```

---

## 9. Test Deliverables

### Documents to Deliver

1. **Test Plan** (this document) ✓
2. **Test Cases** (detailed in sections above) ✓
3. **Test Data** (CSV files with test scenarios)
4. **Test Execution Report** (daily/weekly)
5. **Bug Reports** (in Jira/Azure DevOps)
6. **UAT Sign-off** (signed by business users)
7. **Test Automation Suite** (code repository)
8. **Performance Test Results** (k6/JMeter reports)
9. **Security Test Results** (OWASP ZAP report)
10. **Go-Live Checklist** (final approval)

### Test Case Export Format

```csv
TestCaseID,Title,Priority,Type,Status,AssignedTo,LastRun,Result
TC-FIN-001,Transfer Bank Both Approve,P0,Functional,Executed,QA-001,2025-12-20,PASS
TC-FIN-002,Transfer Bank One Rejects,P0,Negative,Executed,QA-001,2025-12-20,PASS
TC-FIN-003,Parallel Approval UI,P1,UI/UX,Executed,QA-002,2025-12-20,FAIL
TC-RULE-001,TOP 30 Days Auto Approve,P0,Functional,Not Run,QA-003,N/A,N/A
```

---

## 10. Test Sign-off

### Sign-off Criteria

**Phase 1 - Finance Pilot**:
- [ ] All P0 test cases passed
- [ ] All P1 test cases passed or have accepted workarounds
- [ ] UAT completed with ≥ 4/5 satisfaction
- [ ] Performance tests passed
- [ ] Security tests passed
- [ ] No critical bugs open
- [ ] Test coverage ≥ 70% (unit tests)
- [ ] Integration tests passed
- [ ] Regression tests passed
- [ ] User training completed
- [ ] Documentation reviewed

### Sign-off Form

```
Project: Matrix Authority BPM - Phase 1 Finance Pilot
Test Phase: UAT
Date: _____________

I hereby certify that the testing for Phase 1 has been completed
and the system meets the acceptance criteria for production release.

Test Manager: _____________________ Date: __________

QA Lead: __________________________ Date: __________

Business Owner: ___________________ Date: __________

IT Manager: _______________________ Date: __________

Project Manager: __________________ Date: __________
```

---

## Document Version History

| Version | Date | Author | Changes |
|---------|------|--------|---------|
| 1.0 | 2025-11-18 | QA Lead | Initial version |

---

**Status**: Ready for Execution
**Next Review**: After Sprint 1
