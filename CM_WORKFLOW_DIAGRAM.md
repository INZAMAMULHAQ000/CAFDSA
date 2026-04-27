# Corrective Maintenance (CM) - Workflow Diagram

## Complete Lifecycle Flow

```
┌─────────────────────────────────────────────────────────────────────┐
│                    CORRECTIVE MAINTENANCE WORKFLOW                   │
└─────────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────────┐
│ STAGE 1: TECHNICIAN CREATION                                         │
│ Page: /cm/create                                                     │
└─────────────────────────────────────────────────────────────────────┘
                              │
                              │ Technician discovers issue
                              │ Fills form: Asset, Description, Priority, NC toggle
                              │
                              ▼
                    ┌──────────────────┐
                    │  Pending Review  │ ← Status
                    │  ServiceType=CM  │
                    │  SLA = null      │
                    └──────────────────┘
                              │
                              │ Notification → All Admins/Managers
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────────┐
│ STAGE 2: ADMIN REVIEW                                                │
│ Page: /cm/review                                                     │
└─────────────────────────────────────────────────────────────────────┘
                              │
                    ┌─────────┴─────────┐
                    │                   │
              ┌─────▼─────┐       ┌────▼────┐
              │  APPROVE  │       │ REJECT  │
              └─────┬─────┘       └────┬────┘
                    │                  │
                    │                  │ Notification → Technician (with reason)
                    │                  │
                    │                  ▼
                    │            ┌──────────┐
                    │            │ REJECTED │ → CLOSED (End)
                    │            └──────────┘
                    │
                    │ Notification → Technician
                    │
                    ▼
              ┌──────────┐
              │ APPROVED │
              └─────┬────┘
                    │
                    ▼
┌─────────────────────────────────────────────────────────────────────┐
│ STAGE 3: ADMIN ASSIGNMENT                                            │
│ Page: /cm/manage (Approved tab)                                     │
└─────────────────────────────────────────────────────────────────────┘
                    │
                    │ Admin selects technician
                    │
                    ▼
              ┌──────────┐
              │ ASSIGNED │
              └─────┬────┘
                    │
                    │ ⚠️ SLA STARTS HERE ⚠️
                    │ • RespondDueTime calculated
                    │ • AttendDueTime calculated
                    │ • ResolveDueTime calculated
                    │ • Status = PENDING for all
                    │
                    │ Notification → Assigned Technician
                    │
                    ▼
┌─────────────────────────────────────────────────────────────────────┐
│ STAGE 4: TECHNICIAN EXECUTION                                        │
│ Page: /cm/my-work-orders                                            │
└─────────────────────────────────────────────────────────────────────┘
                    │
                    │ Technician clicks "Start"
                    │
                    ▼
              ┌─────────────┐
              │ IN PROGRESS │
              └──────┬──────┘
                     │
                     │ • RespondActualTime recorded
                     │ • RespondStatus = OK or BREACHED
                     │
                     │ Notification → Admins/Managers
                     │
                     │ Technician performs work...
                     │
                     │ Technician clicks "Complete"
                     │
                     ▼
              ┌───────────┐
              │ COMPLETED │
              └─────┬─────┘
                    │
                    │ • ResolveActualTime recorded
                    │ • ResolveStatus = OK or BREACHED
                    │ • JobCompletionDate = Now
                    │
                    ▼
              ┌──────────────────────┐
              │ PENDING VERIFICATION │
              └──────────┬───────────┘
                         │
                         │ Notification → Admins/Managers
                         │
                         ▼
┌─────────────────────────────────────────────────────────────────────┐
│ STAGE 5: ADMIN VERIFICATION                                          │
│ Page: /cm/manage (Pending Verification tab)                         │
└─────────────────────────────────────────────────────────────────────┘
                         │
                         │ Admin reviews work
                         │ Admin clicks "Verify"
                         │
                         ▼
                   ┌──────────┐
                   │ VERIFIED │
                   └─────┬────┘
                         │
                         │ Notification → Technician
                         │
                         ▼
┌─────────────────────────────────────────────────────────────────────┐
│ STAGE 6: CLOSURE                                                     │
│ Page: /cm/manage (Verified tab)                                     │
└─────────────────────────────────────────────────────────────────────┘
                         │
                         │ Admin clicks "Close"
                         │ ✅ Validates no open VWO
                         │
                         ▼
                   ┌────────┐
                   │ CLOSED │ → END
                   └────────┘
                         │
                         │ • FinishedDate = Now
                         │ Notification → Technician
                         │
                         ▼
                    [Complete]
```

## Non-Contract (NC) Workflow

```
┌─────────────────────────────────────────────────────────────────────┐
│ NON-CONTRACT WORK VARIATION FLOW                                     │
└─────────────────────────────────────────────────────────────────────┘

              ┌──────────────────┐
              │ CM (NC flagged)  │
              │ Status: Any      │
              └────────┬─────────┘
                       │
                       │ Admin identifies need for VWO
                       │
                       ▼
              ┌──────────────────┐
              │ Create Variation │ ← Admin action
              │ POST /api/       │
              │ workorders/{id}/ │
              │ create-variation │
              └────────┬─────────┘
                       │
                       ▼
              ┌──────────────────┐
              │ Variation WO     │
              │ (Child of CM)    │
              └────────┬─────────┘
                       │
                       │ VWO Workflow:
                       │ Quote → Approval → Assignment →
                       │ Execution → Billing → Closed
                       │
                       ▼
              ┌──────────────────┐
              │ VWO Closed       │
              └────────┬─────────┘
                       │
                       │ Now CM can be closed
                       │
                       ▼
              ┌──────────────────┐
              │ CM Closed        │
              └──────────────────┘

⚠️ RULE: Cannot close CM if VWO is still open
```

## SLA Timeline

```
┌─────────────────────────────────────────────────────────────────────┐
│ SLA TRACKING TIMELINE                                                │
└─────────────────────────────────────────────────────────────────────┘

Time →

[CM Created]
    │
    │ ❌ SLA NOT STARTED
    │
[CM Approved]
    │
    │ ❌ SLA NOT STARTED
    │
[CM Assigned] ← ⚠️ SLA STARTS HERE
    │
    │ ✅ RespondDueTime = Now + X minutes (based on priority)
    │ ✅ AttendDueTime = Now + Y minutes
    │ ✅ ResolveDueTime = Now + Z minutes (if applicable)
    │
    ├─────────────────────────────────────────────────────────────────
    │ RESPOND SLA WINDOW
    ├─────────────────────────────────────────────────────────────────
    │
[Technician Starts Work]
    │
    │ ✅ RespondActualTime recorded
    │ ✅ RespondStatus = OK or BREACHED
    │
    ├─────────────────────────────────────────────────────────────────
    │ ATTEND SLA WINDOW
    ├─────────────────────────────────────────────────────────────────
    │
[Technician On Site] (if applicable)
    │
    │ ✅ AttendActualTime recorded
    │ ✅ AttendStatus = OK or BREACHED
    │
    ├─────────────────────────────────────────────────────────────────
    │ RESOLVE SLA WINDOW
    ├─────────────────────────────────────────────────────────────────
    │
[Technician Completes Work]
    │
    │ ✅ ResolveActualTime recorded
    │ ✅ ResolveStatus = OK or BREACHED
    │
[Work Verified & Closed]

SLA Status Values:
• PENDING - Event not yet recorded
• OK - Event recorded within SLA time
• BREACHED - Event recorded after SLA time
```

## Permission Matrix

```
┌─────────────────────────────────────────────────────────────────────┐
│ PERMISSION MATRIX                                                    │
└─────────────────────────────────────────────────────────────────────┘

Action                  │ Technician │ Manager │ Admin │
────────────────────────┼────────────┼─────────┼───────┤
Create CM               │     ✅     │   ✅    │  ✅   │
View Own CMs            │     ✅     │   ✅    │  ✅   │
View All CMs            │     ❌     │   ✅    │  ✅   │
Approve CM              │     ❌     │   ✅    │  ✅   │
Reject CM               │     ❌     │   ✅    │  ✅   │
Assign CM               │     ❌     │   ✅    │  ✅   │
Start Assigned CM       │     ✅     │   ✅    │  ✅   │
Complete Assigned CM    │     ✅     │   ✅    │  ✅   │
Verify CM               │     ❌     │   ✅    │  ✅   │
Close CM                │     ❌     │   ✅    │  ✅   │
Create Variation        │     ❌     │   ✅    │  ✅   │
View Financial Fields   │     ❌     │   ✅    │  ✅   │
Edit Financial Fields   │     ❌     │   ✅    │  ✅   │
```

## Notification Flow

```
┌─────────────────────────────────────────────────────────────────────┐
│ NOTIFICATION TRIGGERS                                                │
└─────────────────────────────────────────────────────────────────────┘

Event                    │ Recipient(s)           │ Message
─────────────────────────┼────────────────────────┼─────────────────────
CM Created               │ All Admins/Managers    │ "New CM for review"
CM Approved              │ Raising Technician     │ "CM approved"
CM Rejected              │ Raising Technician     │ "CM rejected: reason"
CM Assigned              │ Assigned Technician    │ "CM assigned to you"
CM Started               │ All Admins/Managers    │ "CM started"
CM Completed             │ All Admins/Managers    │ "CM needs verification"
CM Verified              │ Assigned Technician    │ "CM verified"
CM Closed                │ Assigned Technician    │ "CM closed"
Variation Created        │ Relevant parties       │ "VWO created"

Delivery Method: SignalR (real-time) + Database (persistent)
```

## Status Transition Rules

```
┌─────────────────────────────────────────────────────────────────────┐
│ VALID STATUS TRANSITIONS                                             │
└─────────────────────────────────────────────────────────────────────┘

From Status          │ To Status            │ Trigger
─────────────────────┼──────────────────────┼─────────────────────────
Pending Review       │ Approved             │ Admin approves
Pending Review       │ Rejected             │ Admin rejects
Approved             │ Assigned             │ Admin assigns technician
Assigned             │ In Progress          │ Technician starts
In Progress          │ Completed            │ Technician completes
Completed            │ Pending Verification │ Auto (on complete)
Pending Verification │ Verified             │ Admin verifies
Verified             │ Closed               │ Admin closes

❌ BLOCKED TRANSITIONS:
• Pending Review → Assigned (must approve first)
• Approved → In Progress (must assign first)
• Any → Closed (must verify first, unless rejected)
```

## Priority-Based SLA Configuration

```
┌─────────────────────────────────────────────────────────────────────┐
│ SLA TIMES BY PRIORITY                                                │
└─────────────────────────────────────────────────────────────────────┘

Priority │ Respond │ Attend │ Resolve │ Description
─────────┼─────────┼────────┼─────────┼──────────────────────────
P1       │ 15 min  │ 30 min │ 2 hours │ Critical - Safety/System Down
P2       │ 30 min  │ 1 hour │ 4 hours │ High - Major Impact
P3       │ 1 hour  │ 2 hours│ 8 hours │ Medium - Normal Issues
P4       │ 2 hours │ 4 hours│ N/A     │ Low - Minor/Cosmetic

Note: Actual times configured in SLAPriorityConfig table
```

## Edge Case Handling

```
┌─────────────────────────────────────────────────────────────────────┐
│ EDGE CASES & VALIDATIONS                                             │
└─────────────────────────────────────────────────────────────────────┘

Scenario                          │ System Behavior
──────────────────────────────────┼─────────────────────────────────────
Assign before approval            │ ❌ BLOCKED - Must approve first
Start before assignment           │ ❌ BLOCKED - Must be assigned
Close with open VWO               │ ❌ BLOCKED - Close VWO first
CM without asset                  │ ❌ BLOCKED - Asset required
Technician creates VWO            │ ❌ BLOCKED - Admin/Manager only
Technician approves own CM        │ ❌ BLOCKED - Admin/Manager only
Duplicate CM creation             │ ✅ ALLOWED - With warning
Re-assign already assigned CM     │ ✅ ALLOWED - Creates new history
Verify without completion         │ ❌ BLOCKED - Must complete first
```

---

**Legend:**
- ✅ = Allowed/Enabled
- ❌ = Blocked/Disabled
- ⚠️ = Important/Warning
- → = Flow direction
- │ = Timeline/Sequence
