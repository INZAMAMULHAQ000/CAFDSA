# Corrective Maintenance (CM) - Quick Start Guide

## What is Corrective Maintenance?

Corrective Maintenance (CM) work orders are raised by **technicians** when they discover issues during their work that need attention. Unlike Reactive Maintenance (RM) which is raised by clients or admins, CM is internally initiated and requires admin approval before work can begin.

## For Technicians

### How to Raise a CM Work Order

1. **Navigate** to `/cm/create` or click "Raise Corrective Work Order" button
2. **Select Asset** - Choose the asset with the issue
3. **Describe Issue** - Provide clear description of the problem
4. **Set Priority** - P1 (Critical) to P4 (Low)
5. **Mark Non-Contract** - Toggle if work is outside contract scope
6. **Add Remarks** - Optional additional notes
7. **Submit** - Work order goes to admin for review

### What Happens Next?

1. **Pending Review** - Admin reviews your CM
2. **Approved/Rejected** - You'll be notified of the decision
3. **Assigned** - Admin assigns the work (may be you or another technician)
4. **Work** - Complete the assigned work
5. **Verification** - Admin verifies completion
6. **Closed** - Work order is closed

### Your CM Work Orders

**View at**: `/cm/my-work-orders`

**Actions You Can Take**:
- **Start** - Begin work on assigned CM (Status: Assigned → In Progress)
- **Complete** - Mark work as done (Status: In Progress → Pending Verification)

**What You See**:
- Task number and status
- Asset and location details
- Priority level
- SLA status (Respond, Attend, Resolve)
- Completion actions

### Important Notes for Technicians

✅ **You CAN**:
- Raise CM work orders
- Execute assigned CM work
- Update job status
- Add completion notes

❌ **You CANNOT**:
- Approve your own CM
- Assign CM to others
- Create variation work orders
- Access financial/billing fields

## For Admins/Managers

### Review Pending CMs

**Navigate to**: `/cm/review`

**You'll See**:
- All CMs pending your review
- Technician who raised it
- Asset and location
- Priority and work type (Contract/NC)
- Issue description

**Your Actions**:
1. **Approve** - Move to assignment queue
2. **Reject** - Close with rejection reason

### Manage Approved CMs

**Navigate to**: `/cm/manage`

**Tabs Available**:
- **Approved** - Awaiting assignment
- **Assigned** - Assigned to technicians
- **In Progress** - Work underway
- **Pending Verification** - Awaiting your verification
- **Verified** - Ready to close

**Your Actions**:
1. **Assign** - Assign technician (SLA starts here!)
2. **Verify** - Verify completed work
3. **Close** - Close verified CM

### Critical Admin Rules

⚠️ **SLA Starts at Assignment**
- NOT when CM is created
- NOT when CM is approved
- ONLY when you assign a technician

⚠️ **Cannot Close with Open Variation**
- If CM has a variation work order
- Must close variation first
- Then close the CM

⚠️ **Non-Contract (NC) Work**
- Can create Variation Work Order
- Use existing variation workflow
- Billing handled in variation

## Status Flow Diagram

```
┌─────────────────┐
│ Pending Review  │ ← Technician creates CM
└────────┬────────┘
         │
    ┌────▼────┐
    │ Approve │ Admin decision
    └────┬────┘
         │
┌────────▼────────┐
│    Approved     │ Awaiting assignment
└────────┬────────┘
         │
┌────────▼────────┐
│    Assigned     │ ← SLA STARTS HERE
└────────┬────────┘
         │
┌────────▼────────┐
│  In Progress    │ Technician working
└────────┬────────┘
         │
┌────────▼────────┐
│    Completed    │ Work done
└────────┬────────┘
         │
┌────────▼────────────┐
│ Pending Verification│ Awaiting admin check
└────────┬────────────┘
         │
┌────────▼────────┐
│    Verified     │ Admin verified
└────────┬────────┘
         │
┌────────▼────────┐
│     Closed      │ Complete
└─────────────────┘
```

## Priority Levels

| Priority | Description | Response Time | Use Case |
|----------|-------------|---------------|----------|
| **P1** | Critical | Fastest | Safety hazard, system down |
| **P2** | High | Fast | Major impact, urgent |
| **P3** | Medium | Standard | Normal issues |
| **P4** | Low | Flexible | Minor issues, cosmetic |

## Non-Contract (NC) Work

### What is NC Work?

Work that falls **outside** the scope of the existing maintenance contract. May require:
- Additional materials
- Specialized skills
- Client approval
- Separate billing

### NC Workflow

1. Technician flags CM as "Non-Contract"
2. Admin reviews and approves CM
3. Admin creates **Variation Work Order** (VWO)
4. VWO follows quote → approval → execution → billing
5. CM stays open until VWO completes
6. Both CM and VWO must close

## SLA Tracking

### Three-Tier SLA

1. **Respond** - Technician accepts/starts work
2. **Attend** - Technician arrives on site
3. **Resolve** - Work completed

### SLA Status

- 🟢 **OK** - Within SLA
- 🟡 **PENDING** - Not yet recorded
- 🔴 **BREACHED** - Exceeded SLA time

### When SLA Starts

❌ NOT at CM creation  
❌ NOT at CM approval  
✅ ONLY at assignment (approval + assignment)

## Notifications

You'll receive notifications for:

**Technicians**:
- CM approved/rejected
- CM assigned to you
- CM verified
- CM closed

**Admins/Managers**:
- New CM raised
- CM started
- CM completed (needs verification)
- Variation created

## Common Questions

### Q: Can I assign a CM to myself?
**A**: No, only admins/managers can assign CMs. Raise the CM and wait for admin assignment.

### Q: What if I discover non-contract work?
**A**: Toggle "Non-Contract" when creating the CM. Admin will handle variation creation.

### Q: Can I edit a CM after submission?
**A**: No, but you can add remarks when completing. Contact admin for major changes.

### Q: What if my CM is rejected?
**A**: You'll receive a notification with the rejection reason. Discuss with admin if needed.

### Q: How do I track SLA?
**A**: View "My Work Orders" - SLA status shows for each assigned CM.

### Q: Can I close a CM?
**A**: No, only admins can close CMs after verification.

## Navigation Quick Links

### Technician Portal
- Create CM: `/cm/create`
- My Work Orders: `/cm/my-work-orders`

### Admin Portal
- Review Queue: `/cm/review`
- Manage CMs: `/cm/manage`

## Need Help?

Contact your system administrator or refer to the full implementation guide:
`CORRECTIVE_MAINTENANCE_IMPLEMENTATION.md`
