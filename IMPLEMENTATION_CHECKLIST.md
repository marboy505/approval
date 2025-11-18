# Matrix Authority BPM - Implementation Checklist

**Purpose**: Practical checklist untuk track progress implementation
**How to Use**: Copy checklist ini ke project management tool atau print untuk track manual

---

## 🗓️ WEEK 48-49: PHASE 0 - PREPARATION

### Requirements Gathering
- [ ] **Meeting with HR** (1 jam)
  - [ ] Dapatkan daftar lengkap users (Excel)
  - [ ] Email, nama lengkap, jabatan setiap user
  - [ ] Struktur organisasi IOTech
  - [ ] Contact info untuk Bu Dewi, Bu Melvin, Bu Selly

- [ ] **Meeting with Warehouse Team** (2 jam)
  - [ ] Dokumentasi approval apa saja yang dibutuhkan
  - [ ] Siapa yang approve untuk setiap jenis
  - [ ] Threshold/kondisi approval
  - [ ] Urgency level & SLA

- [ ] **Meeting with Marketing/Social Media** (2 jam)
  - [ ] Approval apa yang dibutuhkan
  - [ ] Workflow approval
  - [ ] Siapa yang approve
  - [ ] Urgency level

- [ ] **Meeting with Finance (Bu Dewi/Melvin)** (1 jam)
  - [ ] Confirm TOP approval workflow
  - [ ] Confirm PO approval workflow
  - [ ] Clarify: DJO vs PO - apakah sama?
  - [ ] Threshold approval
  - [ ] Special cases

### Environment Setup
- [ ] **Production Server**
  - [ ] Provision server (AWS/Azure/On-premise)
  - [ ] Install Ubuntu 22.04 LTS
  - [ ] Install Docker & Docker Compose
  - [ ] Install MySQL 8.0
  - [ ] Configure firewall rules
  - [ ] Setup domain: approval.iotech.my.id
  - [ ] Setup SSL certificate (Let's Encrypt)
  - [ ] Test server accessibility

- [ ] **Database Setup**
  - [ ] Create database: db_matrix_prod
  - [ ] Run migrations: `mysql < db-migrations.sql`
  - [ ] Verify tables created (8 tables)
  - [ ] Setup backup script
  - [ ] Test backup & restore

- [ ] **Monitoring Setup**
  - [ ] Install Prometheus
  - [ ] Install Grafana
  - [ ] Install Loki (logs)
  - [ ] Configure dashboards
  - [ ] Setup alert rules
  - [ ] Test alerting

### User Accounts
- [ ] **Create Real Users** (setelah data dari HR)
  - [ ] Write SQL script: db-seed-real-users-production.sql
  - [ ] Generate secure passwords (BCrypt)
  - [ ] Execute SQL script
  - [ ] Test login untuk setiap user
  - [ ] Send welcome email dengan credentials
  - [ ] Document user list

- [ ] **Assign Roles**
  - [ ] Bu Dewi → Finance Manager role
  - [ ] Bu Melvin → Finance Director role
  - [ ] Bu Selly → Accountant role
  - [ ] All managers → Manager role
  - [ ] All directors → Director role
  - [ ] Test role-based access

### Team Setup
- [ ] **Development Environment**
  - [ ] Setup Git repository access (all developers)
  - [ ] Setup VS Code/IDE configurations
  - [ ] Setup local Docker Compose
  - [ ] Create .env.example files
  - [ ] Document setup in README
  - [ ] All developers can run locally

- [ ] **Project Management**
  - [ ] Create Jira/Azure DevOps project
  - [ ] Import user stories dari docs/USER_STORIES.md
  - [ ] Setup sprints (Sprint 0, 1, 2, 3, 4)
  - [ ] Allocate stories to team members
  - [ ] Setup workflow (To Do, In Progress, Code Review, Testing, Done)

- [ ] **Communication**
  - [ ] Create Slack/Teams channels
  - [ ] Setup daily standup schedule (9 AM)
  - [ ] Setup weekly review schedule (Friday 2 PM)
  - [ ] Setup retrospective schedule (Friday 3 PM)
  - [ ] Document communication guidelines

### Kickoff
- [ ] **Kickoff Meeting** (2 jam)
  - [ ] Present project plan
  - [ ] Present user stories
  - [ ] Assign roles & responsibilities
  - [ ] Q&A session
  - [ ] Next steps clear

---

## 🗓️ WEEK 50-51: SPRINT 1 - FINANCE DEVELOPMENT

### Backend Development
- [ ] **Finance Templates**
  - [ ] Verify Transfer Bank template exists
  - [ ] Verify Bu Dewi & Bu Melvin as parallel approvers
  - [ ] Verify Buffer Journal template exists
  - [ ] Verify Bu Selly as approver
  - [ ] Test templates manually

- [ ] **Parallel Approval Logic**
  - [ ] Implement ALL_REQUIRED logic
  - [ ] Test: Both approve → Success
  - [ ] Test: One rejects → Failed
  - [ ] Test: Parallel status tracking
  - [ ] Unit tests (coverage > 70%)

- [ ] **Webhook Service**
  - [ ] Implement HMAC-SHA256 signature
  - [ ] Implement retry logic (exponential backoff)
  - [ ] Implement webhook logging
  - [ ] Test webhook delivery
  - [ ] Test retry mechanism
  - [ ] Unit tests

### Integration Development
- [ ] **Finance App Integration**
  - [ ] Install Matrix Authority SDK
  - [ ] Create MatrixApprovalService.js
  - [ ] Implement requestTransferBankApproval()
  - [ ] Add "Request Approval" button to UI
  - [ ] Update Transfer model (add matrix_request_id field)
  - [ ] Run database migration
  - [ ] Test API call to Matrix Authority

- [ ] **Webhook Receiver**
  - [ ] Create webhook endpoint: POST /api/webhook/approval-callback
  - [ ] Implement signature verification
  - [ ] Implement timestamp verification
  - [ ] Implement status processing (approved/rejected)
  - [ ] Update transfer status
  - [ ] Send email notification
  - [ ] Log webhook
  - [ ] Test webhook locally (curl)

### Testing
- [ ] **Unit Tests**
  - [ ] BpmService tests
  - [ ] WebhookService tests
  - [ ] Parallel approval logic tests
  - [ ] Coverage > 70%
  - [ ] All tests passing

- [ ] **Integration Tests**
  - [ ] Test: Create transfer → Request approval → API called
  - [ ] Test: Bu Dewi approves → Status updated
  - [ ] Test: Bu Melvin approves → Webhook sent
  - [ ] Test: Webhook received → Status updated in Finance app
  - [ ] End-to-end test passing

---

## 🗓️ WEEK 52-53: SPRINT 2 - FINANCE TESTING & LAUNCH

### QA Testing
- [ ] **Test Cases Execution**
  - [ ] TC-FIN-001: Transfer Bank - Both Approve (PASS/FAIL)
  - [ ] TC-FIN-002: Transfer Bank - One Rejects (PASS/FAIL)
  - [ ] TC-FIN-003: Parallel Approval UI (PASS/FAIL)
  - [ ] TC-FIN-004: Buffer Journal Approval (PASS/FAIL)
  - [ ] TC-WEBHOOK-001: Webhook Delivery Success (PASS/FAIL)
  - [ ] TC-WEBHOOK-002: Webhook Retry (PASS/FAIL)
  - [ ] TC-EMAIL-001: Email Notifications (PASS/FAIL)
  - [ ] All P0 test cases passed
  - [ ] All P1 test cases passed or have workaround

- [ ] **Bug Fixes**
  - [ ] Fix all P0 bugs (critical)
  - [ ] Fix all P1 bugs (high)
  - [ ] Document P2/P3 bugs (defer to backlog)
  - [ ] Retest after fixes
  - [ ] No critical bugs open

### UAT (User Acceptance Testing)
- [ ] **Prepare UAT**
  - [ ] Create test accounts on UAT environment
  - [ ] Prepare test data
  - [ ] Create UAT checklist
  - [ ] Schedule UAT sessions

- [ ] **UAT Session 1: Bu Dewi** (Monday 10:00-11:00)
  - [ ] Login training
  - [ ] View pending approvals
  - [ ] Approve 2 transfers
  - [ ] Reject 1 transfer
  - [ ] View history
  - [ ] Collect feedback
  - [ ] Satisfaction score: ___/5

- [ ] **UAT Session 2: Bu Melvin** (Monday 14:00-15:00)
  - [ ] Same as Session 1
  - [ ] Collect feedback
  - [ ] Satisfaction score: ___/5

- [ ] **UAT Session 3: Bu Selly** (Tuesday 10:00-11:00)
  - [ ] Buffer Journal approval testing
  - [ ] Collect feedback
  - [ ] Satisfaction score: ___/5

- [ ] **UAT Session 4: Finance Staff** (Tuesday 14:00-15:30)
  - [ ] Create transfer requests
  - [ ] Request approvals
  - [ ] Check status
  - [ ] Collect feedback
  - [ ] Satisfaction score: ___/5

- [ ] **UAT Sign-off**
  - [ ] All participants satisfied (≥ 4/5)
  - [ ] All UAT issues resolved
  - [ ] Sign-off form completed

### Training
- [ ] **Training Materials**
  - [ ] User manual (PDF) - 10 pages
  - [ ] Quick reference card (1 page)
  - [ ] Video tutorial 1: Approver walkthrough (5 min)
  - [ ] Video tutorial 2: Requester walkthrough (5 min)
  - [ ] Video tutorial 3: Common scenarios (5 min)

- [ ] **Training Sessions**
  - [ ] Session 1: Approvers (Bu Dewi, Melvin, Selly) - 2 hours
  - [ ] Session 2: Requesters (Finance Staff) - 1 hour
  - [ ] All participants trained
  - [ ] Training feedback collected

### Deployment
- [ ] **Pre-Deployment Checklist**
  - [ ] All UAT issues resolved
  - [ ] All test cases passed
  - [ ] Code reviewed and approved
  - [ ] Database backup completed
  - [ ] Rollback plan documented
  - [ ] Monitoring alerts configured
  - [ ] Support team briefed
  - [ ] Go-live communication sent

- [ ] **Deployment (Friday Morning)**
  - [ ] 09:00 - Deploy Finance app updates
  - [ ] 09:30 - Verify webhook endpoint responding
  - [ ] 10:00 - Test end-to-end flow
  - [ ] 10:30 - Monitor logs for errors
  - [ ] 11:00 - Announce go-live to Finance team
  - [ ] 11:30 - Standby for support requests

- [ ] **Post-Deployment**
  - [ ] 14:00 - Review logs and metrics
  - [ ] 15:00 - Check user feedback
  - [ ] 16:00 - Sprint review meeting
  - [ ] 17:00 - Sprint retrospective
  - [ ] Document lessons learned

---

## 🗓️ WEEK 01-02 (Jan): SPRINT 3 - CRM REQUIREMENTS

### Requirements Documentation
- [ ] **TOP Approval Workflow**
  - [ ] Document workflow rules (≤30, 31-60, >60 days)
  - [ ] Create workflow diagram
  - [ ] Get stakeholder approval
  - [ ] Write SQL: db-seed-workflow-rules-crm-top.sql

- [ ] **PO Approval Workflow**
  - [ ] Document workflow rules (amount-based)
  - [ ] Create workflow diagram
  - [ ] Get stakeholder approval
  - [ ] Write SQL: db-seed-workflow-rules-crm-po.sql

- [ ] **Margin Approval Workflow**
  - [ ] Document workflow rules (margin-based)
  - [ ] Create workflow diagram
  - [ ] Get stakeholder approval
  - [ ] Write SQL: db-seed-workflow-rules-crm-margin.sql

### Database Setup
- [ ] **Create Workflow Rules**
  - [ ] Execute db-seed-workflow-rules-crm-top.sql
  - [ ] Execute db-seed-workflow-rules-crm-po.sql
  - [ ] Execute db-seed-workflow-rules-crm-margin.sql
  - [ ] Verify rules in database
  - [ ] Test rule evaluation manually

### Design
- [ ] **UI Mockups**
  - [ ] TOP approval request UI
  - [ ] PO approval request UI
  - [ ] Margin approval request UI
  - [ ] Approval status display
  - [ ] Get design approval

---

## 🗓️ WEEK 03-04 (Jan): SPRINT 4 - CRM DEVELOPMENT

### Backend Development
- [ ] **Rule Engine Testing**
  - [ ] Test TOP 30 days → Auto-approve
  - [ ] Test TOP 45 days → Manager + Finance
  - [ ] Test TOP 90 days → Manager + Finance + Director
  - [ ] Test PO amount rules
  - [ ] Test Margin rules
  - [ ] All rules working correctly

### CRM Integration
- [ ] **TOP Approval Integration**
  - [ ] Modify CRM quotation module
  - [ ] Add "Request TOP Approval" button
  - [ ] Implement API call to Matrix Authority
  - [ ] Update quotation status
  - [ ] Webhook receiver
  - [ ] Test end-to-end

- [ ] **PO Approval Integration**
  - [ ] Similar to TOP integration
  - [ ] Test end-to-end

- [ ] **Margin Approval Integration**
  - [ ] Similar to TOP integration
  - [ ] Test end-to-end

### Testing & Deployment
- [ ] **QA Testing**
  - [ ] Test all CRM approval types
  - [ ] Test all workflow rules
  - [ ] All tests passed

- [ ] **UAT with Sales Team**
  - [ ] UAT sessions scheduled
  - [ ] UAT completed
  - [ ] Sign-off received

- [ ] **Deployment**
  - [ ] Deploy to production
  - [ ] Monitor for issues
  - [ ] Support team ready

---

## 📊 PROGRESS TRACKING

### Overall Progress
```
Phase 0 (Preparation):        [ ] 0%  [ ] 25%  [ ] 50%  [ ] 75%  [ ] 100%
Phase 1 (Finance Pilot):      [ ] 0%  [ ] 25%  [ ] 50%  [ ] 75%  [ ] 100%
Phase 2 (CRM Integration):    [ ] 0%  [ ] 25%  [ ] 50%  [ ] 75%  [ ] 100%
Phase 3 (PPC & Engineer):     [ ] 0%  [ ] 25%  [ ] 50%  [ ] 75%  [ ] 100%
Phase 4 (Warehouse & SM):     [ ] 0%  [ ] 25%  [ ] 50%  [ ] 75%  [ ] 100%
Phase 5 (Enhancement):        [ ] 0%  [ ] 25%  [ ] 50%  [ ] 75%  [ ] 100%
```

### Milestone Tracking
- [ ] M1: Environment Ready (Week 49)
- [ ] M2: Finance Pilot Live (Week 53)
- [ ] M3: CRM Integrated (Week 04)
- [ ] M4: Core Apps Integrated (Week 10)
- [ ] M5: All Apps Integrated (Week 14)
- [ ] M6: Project Complete (Week 22)

### Team Health
```
Morale:              😊 😐 😞
Velocity:            _____ points/week (target: 32)
Blockers:            _____ (target: 0)
Bug Count:           _____ (target: < 5)
Technical Debt:      Low / Medium / High
```

---

## 🚨 RISKS & ISSUES LOG

### Active Risks
| Risk | Impact | Probability | Mitigation | Owner | Status |
|------|--------|-------------|------------|-------|--------|
| User data delayed | High | Medium | Follow up HR daily | PM | Open |
| Finance app access | High | Low | Contact IT admin | Integration Dev | Open |
| ... | ... | ... | ... | ... | ... |

### Open Issues
| Issue | Severity | Description | Assigned To | Target Date | Status |
|-------|----------|-------------|-------------|-------------|--------|
| BUG-001 | P1 | UI not updating real-time | Frontend Dev | 2025-12-22 | In Progress |
| ... | ... | ... | ... | ... | ... |

---

## 📞 CONTACT LIST

### Stakeholders
- **Bu Dewi**: dewi@iotech.my.id | +62 xxx | Finance Manager
- **Bu Melvin**: melvin@iotech.my.id | +62 xxx | Finance Director
- **Bu Selly**: selly@iotech.my.id | +62 xxx | Accountant
- **HR Contact**: hr@iotech.my.id | +62 xxx
- **Warehouse Manager**: warehouse@iotech.my.id | +62 xxx
- **Marketing Manager**: marketing@iotech.my.id | +62 xxx

### Team
- **Project Manager**: pm@iotech.my.id | +62 xxx
- **Backend Developer**: backend@iotech.my.id | +62 xxx
- **Frontend Developer**: frontend@iotech.my.id | +62 xxx
- **Integration Developer**: integration@iotech.my.id | +62 xxx
- **QA Engineer**: qa@iotech.my.id | +62 xxx
- **DevOps Engineer**: devops@iotech.my.id | +62 xxx

---

## 📝 NOTES & LEARNINGS

### Week 48-49 Notes:
```
[Space for notes]
```

### Week 50-51 Notes:
```
[Space for notes]
```

### Week 52-53 Notes:
```
[Space for notes]
```

---

**Last Updated**: [Date]
**Updated By**: [Name]
**Next Review**: [Date]
