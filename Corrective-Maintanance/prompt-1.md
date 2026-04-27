OBJECTIVE:
Implement a Corrective Work Order (CM) system initiated from the Technician Portal, with admin-controlled approval, optional variation handling, SLA alignment, and full lifecycle governance.

====================================================
CORE PRINCIPLE
====================================================

- CM WO = Technician-initiated issue (internal discovery)
- Must go through Admin Review before execution
- Can optionally lead to Variation WO (if non-contract work)
- Follows controlled lifecycle similar to RM but with approval gate

====================================================
WORK ORDER TYPES ALIGNMENT
====================================================

PPM → Planned Maintenance
RM  → Reactive Maintenance (Admin/Client raised)
CM  → Corrective Maintenance (Technician raised)
VWO → Variation (Child of RM or CM)

====================================================
DATABASE RULES
====================================================

WorkOrders Table must support:

- ServiceType = 'CM'
- RaisedByUserId
- IsVariation (false for CM)
- ParentWorkOrderId (nullable, only used if CM has VWO child)

OPTIONAL:
- IsTechnicianRaised (bit)

====================================================
STAGE 1 — TECHNICIAN CREATION
====================================================

Technician Portal:

Add button:
[ Raise Corrective Work Order ]

Form Fields:

- Asset (required)
- Location (auto from Asset)
- Issue Description
- Non-Contract (NC) toggle (Yes/No)
- Priority
- Remarks
- Photo upload (optional)

AUTO SET:

- ServiceType = CM
- RaisedBy = Technician
- Status = Pending Review

RULES:

- No Client/Contract fields
- No SLA at this stage
- No assignment at this stage

====================================================
STAGE 2 — ADMIN REVIEW
====================================================

Admin Portal:

CM WO Queue (Pending Review)

Admin Actions:

- Approve
- Reject

IF Rejected:
→ Status = Rejected (closed loop)

IF Approved:
→ Move to next stage

OPTIONAL:
- Edit Issue Description / Priority

====================================================
STAGE 3 — SLA ACTIVATION
====================================================

SLA must NOT start at creation

SLA STARTS ONLY WHEN:

→ Admin Approves AND Assigns Technician

====================================================
STAGE 4 — ASSIGNMENT (ADMIN)
====================================================

After approval:

Admin can:

- Assign Technician
- Set Priority
- Confirm schedule

SYSTEM:

→ Status = Assigned
→ SLA starts

RULE:

❌ No assignment before approval

====================================================
STAGE 5 — JOB EXECUTION (TECHNICIAN)
====================================================

Technician CAN:

- View assigned CM WO
- Update Job Status:
  (In Progress → Completed)
- Upload LoC / proof

Technician CANNOT:

- Modify financial fields
- Create variation

====================================================
STAGE 6 — NC HANDLING (CRITICAL)
====================================================

IF NC = YES:

Admin can:

→ Create Variation WO (VWO) under CM

RELATION:

CM WO (Parent)
   ↓
VWO (Child)

RULES:

- CM stays active
- VWO handles financial workflow
- Same VWO logic as RM applies

====================================================
STAGE 7 — COMPLETION FLOW
====================================================

When Technician marks:

JobStatus = Completed

SYSTEM:

→ Move to "Pending Verification"

----------------------------------------------------

ADMIN:

→ Verifies completion

ONLY AFTER verification:

→ CM WO can proceed to closure

====================================================
STAGE 8 — BILLING (IF NO VARIATION)
====================================================

CASE 1 — No VWO:

→ CM can close after verification

CASE 2 — With VWO:

→ Billing handled in VWO
→ CM closes after VWO completion

====================================================
STAGE 9 — STATUS FLOW
====================================================

Pending Review
→ Approved
→ Assigned
→ In Progress
→ Completed
→ Pending Verification
→ Verified
→ Closed

(Rejected path available)

====================================================
STAGE 10 — NOTIFICATIONS
====================================================

Trigger:

- CM Created
- Approved / Rejected
- Assigned
- Job Started
- Job Completed
- Verification Pending
- Verified
- Variation Created (if any)

====================================================
STAGE 11 — PERMISSIONS
====================================================

TECHNICIAN:

- Create CM
- Execute assigned CM
- Update job status
- Upload proof

CANNOT:

- Approve CM
- Assign CM
- Access billing
- Create VWO

----------------------------------------------------

ADMIN / MANAGER:

- Approve / Reject
- Assign
- Verify
- Create VWO
- Close CM

====================================================
STAGE 12 — UI REQUIREMENTS
====================================================

Technician Portal:

- "Raise Corrective WO" button
- Simple form
- Status tracking

----------------------------------------------------

Admin Portal:

- CM Queue (Pending Review)
- CM Detail View
- Action buttons:
  Approve / Reject / Assign / Create VWO

====================================================
STAGE 13 — EDGE CASE BLOCKING
====================================================

System MUST BLOCK:

- Assignment before approval
- SLA start before approval
- Technician creating variation
- CM without Asset
- Closing CM if VWO still open

====================================================
EXPECTED RESULT
====================================================

✔ Structured technician-driven issue reporting  
✔ Admin-controlled workflow  
✔ SLA integrity maintained  
✔ Seamless integration with VWO  
✔ Clean separation of responsibilities  
✔ Enterprise-grade CM lifecycle  

====================================================
DO NOT
====================================================

❌ Do NOT start SLA on creation  
❌ Do NOT allow technician assignment bypass  
❌ Do NOT allow technician financial access  
❌ Do NOT auto-close without verification  