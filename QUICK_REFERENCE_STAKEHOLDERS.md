# Matrix Authority BPM - Quick Reference for Stakeholders

**Meeting Preparation Guide**

---

## What is Matrix Authority BPM?

**Centralized approval system** untuk semua aplikasi IOTech yang akan menggantikan sistem approval yang saat ini terpisah-pisah.

### Current Problem
- ❌ Approval PR di https://lite.iotech.my.id/#/approval-pr/
- ❌ Approval BOM di https://eng-app.iotech.my.id/#/bomapproval
- ❌ Approval DJO masih manual
- ❌ Approval transfer bank tidak terintegrasi
- ❌ Tidak ada audit trail terpusat

### Solution: Matrix Authority BPM
- ✅ **Satu sistem** untuk semua approval
- ✅ **Terintegrasi** dengan semua aplikasi existing
- ✅ **User-friendly** web interface
- ✅ **Complete audit trail** untuk semua approval
- ✅ **Email notifications** otomatis
- ✅ **Mobile-friendly** UI

---

## Applications to Connect

1. **Lite PPC** - Purchase Request (PR)
2. **Engineer App** - BOM Approval
3. **Finance** - Transfer Bank, Journal, Invoice
4. **CRM** - Margin, Quotation, BPO
5. **Estimator** - BOQ
6. **Warehouse** - TBD
7. **Social Media** - TBD

---

## Approval Types Needed (12 Types)

### Finance (5 types)
1. ✅ **Transfer Bank** - Bu Dewi + Bu Melvin
2. ✅ **Buffer Journal HPP** - Bu Selly
3. ✅ **Invoice Date Change** - Finance Manager → Director
4. ❓ **TOP** - NEW, need clarification
5. ❓ **PO** - NEW, need clarification

### Procurement (2 types)
6. ✅ **PR (Purchase Request)** - Manager → Finance Director → CEO
7. ❓ **DJO** - Manual → Digital (sama dengan PO?)

### Engineering (2 types)
8. ✅ **BOM Approval** - Engineer Manager → Production Manager
9. ✅ **BOQ Approval** - Pre-PO stage

### Sales (3 types)
10. ✅ **Margin Approval** - Conditional based on %
11. ✅ **Quotation Approval** - Conditional based on amount
12. ✅ **BPO Approval**

---

## Questions to Answer

### Question 1: DJO vs PO
**Question**: Apakah DJO sama dengan PO?

**Why Important**:
- If same → Only need 1 approval template
- If different → Need 2 different templates

**Who Should Answer**: Procurement/Operations team

---

### Question 2: TOP Approval
**Question**:
- Siapa yang approve TOP (Terms of Payment)?
- Apakah approval berbeda untuk TOP 30 hari vs 60 hari?

**Why Important**: Need to design approval workflow

**Who Should Answer**: Sales Director & Finance Director

---

### Question 3: PO Approval
**Question**:
- PO dari mana yang perlu approval?
- PO dari PR vs PO dari Sales, approval sama?
- Ada threshold amount?

**Why Important**: Need to define when PO needs approval

**Who Should Answer**: Procurement Manager & Finance Director

---

### Question 4: Warehouse Approvals
**Question**:
- Approval apa yang dibutuhkan Warehouse?
- Stock adjustment? Transfer gudang? Stock opname?

**Why Important**: Additional features to build

**Who Should Answer**: Warehouse Manager

---

### Question 5: Social Media Approvals
**Question**:
- Approval apa yang dibutuhkan?
- Content? Budget ads? Campaign?

**Why Important**: Additional features to build

**Who Should Answer**: Marketing/Social Media Manager

---

### Question 6: Key Approvers
**Need Details For**:
- **Bu Dewi** (Transfer Bank)
  - Full name:
  - Email:
  - Position:

- **Bu Melvin** (Transfer Bank)
  - Full name:
  - Email:
  - Position:

- **Bu Selly** (Buffer Journal HPP)
  - Full name:
  - Email:
  - Position:

**Why Important**: Need to create user accounts

---

## How It Works (Simple Flow)

```
Step 1: User creates request in their app
        (Example: Create PR in Lite PPC)
        ↓
Step 2: App sends to Matrix Authority
        (Automatic via API)
        ↓
Step 3: Matrix Authority creates workflow
        (Based on template & rules)
        ↓
Step 4: Approvers receive notification
        (Email + can login to UI)
        ↓
Step 5: Approvers approve/reject
        (In Matrix Authority UI or via email)
        ↓
Step 6: Matrix Authority updates app
        (Automatic callback via webhook)
        ↓
Step 7: Original app continues process
        (Example: Convert approved PR to PO)
```

---

## Benefits

### For Approvers
- ✅ Satu tempat untuk semua approval (tidak perlu login ke banyak sistem)
- ✅ Dapat approve via web atau mobile
- ✅ Email notification otomatis
- ✅ Lihat history approval lengkap

### For Requesters
- ✅ Tahu real-time status approval
- ✅ Tahu siapa yang sudah/belum approve
- ✅ Dapat add comment/attachment

### For Management
- ✅ Complete audit trail
- ✅ Report & analytics terpusat
- ✅ Identifikasi bottleneck approval
- ✅ Track approval performance

### For IT
- ✅ Easier maintenance (1 sistem vs many)
- ✅ Consistent approval logic
- ✅ Easier to add new approval types
- ✅ Better security & control

---

## Timeline Estimate

### Phase 1: Pilot (1-2 Months)
- Setup Matrix Authority
- Integrate Lite PPC (PR Approval)
- User training
- Testing & feedback

### Phase 2: Expand (1-2 Months)
- Engineer App (BOM)
- Finance (Transfer, Journal)
- Testing

### Phase 3: Full Rollout (2-3 Months)
- CRM/Estimator
- Warehouse
- Social Media
- Complete migration

**Total: 4-7 Months** for full implementation

---

## Resources Needed

### Team
- 1 Backend Developer (integration code)
- 1 Matrix Authority Admin (configuration)
- 1 Business Analyst (requirements & testing)
- 1 Project Manager (coordination)

### Budget
- Development: ~X hours
- Testing: ~Y hours
- Training: ~Z hours

**Note**: Most work is integration, not building from scratch.
Matrix Authority BPM already built and ready!

---

## Current Status

### System Status: ✅ READY
- Backend API: Running & tested
- Frontend UI: Running & user-friendly
- Database: Configured
- Documentation: Complete
- Code examples: Provided for all languages

### What's Needed:
1. ❓ Answer questions above
2. 👥 Provide user list & details
3. 🎯 Confirm pilot application
4. 📅 Schedule kickoff

---

## Demo Access

**Try it yourself**:
- **URL**: http://localhost:8082
- **Username**: `ops_manager`
- **Password**: `password123`

**What you can see**:
- Dashboard with statistics
- My Tasks (1 pending approval)
- Approve/Reject with comments
- Approval history

---

## Risks & Mitigation

### Risk 1: User Adoption
**Mitigation**:
- User training sessions
- User manual in Bahasa Indonesia
- Support team ready

### Risk 2: Integration Issues
**Mitigation**:
- Start with 1 app (pilot)
- Complete testing before rollout
- Rollback plan available

### Risk 3: Data Migration
**Mitigation**:
- Run both systems in parallel initially
- Gradual migration
- Data verification

---

## Success Criteria

✅ All approval types configured
✅ All applications integrated
✅ 80%+ user satisfaction
✅ Average approval time < 24 hours
✅ 99%+ system uptime
✅ Complete audit trail for all approvals

---

## Decision Needed Today

1. ✅ **Approve** to proceed with Matrix Authority BPM?
2. ✅ **Confirm** pilot application (recommended: Lite PPC)?
3. ✅ **Assign** resources (developers, BA, PM)?
4. ✅ **Schedule** kickoff meeting?
5. ✅ **Commit** to answer questions by [DATE]?

---

## Next Meeting Agenda

1. Review answers to questions
2. Review user list
3. Confirm implementation plan
4. Assign responsibilities
5. Set milestones
6. Schedule training sessions

---

## Contact

**For Questions**:
- Technical: [Developer Lead]
- Business: [Business Analyst]
- Project: [Project Manager]

**Documentation**:
- Business Requirements: `BUSINESS_REQUIREMENTS_IOTECH.md`
- Integration Guide: `INTEGRATION_GUIDE.md`
- Implementation Summary: `IOTECH_IMPLEMENTATION_SUMMARY.md`

---

**Prepared For**: IOTech Stakeholder Meeting
**Date**: 2025-11-14
**Version**: 1.0
