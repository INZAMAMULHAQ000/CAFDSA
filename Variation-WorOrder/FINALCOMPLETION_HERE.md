OBJECTIVE:
Implement a complete Variation Work Order (VWO) system under RM Work Orders with strict workflow control, verification stage, controlled automation, SLA safety, and financial governance.

====================================================
CORE PRINCIPLE
====================================================

- RM Work Order = Parent (Owns SLA, Report, Closure)
- Variation WO = Child (Financial + Scope Extension)
- Variation has NO SLA
- Final Report & Closure ONLY from RM WO

====================================================
DATABASE RULES
====================================================

WorkOrders Table:

- ParentWorkOrderId (nullable)
- IsVariation (bit)

CONSTRAINTS:

- Variation MUST have ParentWorkOrderId
- Variation CANNOT have another variation as parent
- Only RM Work Orders can have variations

====================================================
WORKFLOW (APPROVED FLOW)
====================================================

1. RM WO CREATED

→ Standard Reactive Maintenance Work Order

----------------------------------------------------

2. VARIATION WO CREATED (NC CASE)

Trigger:
- Issue not covered in contract

System:
- Create child WO
- IsVariation = true
- Link ParentWorkOrderId

UI:
- Label: "RM Variation Work Order"
- Slight visual difference

----------------------------------------------------

3. QUOTE STAGE (ADMIN)

Fields:
- Quote Amount
- Quote Description
- Quote Status:
  (Awaiting Quote, Awaiting Approval, Approved)

RULES:
- Job execution NOT allowed unless QuoteStatus = Approved
- Assignment NOT allowed before approval

----------------------------------------------------

4. SYSTEM CONTROL

IF QuoteStatus = Approved:
→ Enable Technician Assignment

----------------------------------------------------

5. TECHNICIAN ASSIGNMENT (ADMIN)

- Assign technician ONLY after approval

----------------------------------------------------

6. JOB EXECUTION (TECHNICIAN)

Technician CAN:
- View job
- Update Job Status:
  (In Progress → Completed)
- Upload LoC / completion proof

Technician CANNOT:
- View Quote
- View Billing
- Modify financial data

----------------------------------------------------

7. COMPLETION HANDLING (SYSTEM)

IF JobStatus = Completed:

SYSTEM MUST:
→ Set InternalStatus = "Pending Verification"
→ DO NOT unlock billing

----------------------------------------------------

8. VERIFICATION (ADMIN)

Admin MUST:
- Review job completion
- Approve completion

ONLY AFTER approval:
→ Billing section unlocks

----------------------------------------------------

9. BILLING (ADMIN ONLY)

Fields:
- Invoice No
- Payment Status:
  (Pending, Partially Paid, Paid)

RULES:
- Hidden from Technician
- Accessible only after verification

----------------------------------------------------

10. CONTROLLED AUTO STATUS TRANSITIONS

SYSTEM SHOULD AUTO UPDATE:

IF Quote Approved:
→ Status = Ready for Execution

IF Job Completed:
→ Status = Pending Verification

IF Verified:
→ Status = Ready for Billing

IF Invoice + Payment Completed:
→ Status = Closed

NOTE:
- NO blind automation
- ONLY condition-based transitions

----------------------------------------------------

11. VARIATION WO LIFECYCLE

Quote → Approved → Assigned → In Progress → Completed → Verified → Invoiced → Paid → Closed

----------------------------------------------------

12. RM WO BEHAVIOR

RM WO MUST:

SHOW:
- List of Variation WOs
- Financial Summary:
  - Total Variations
  - Total Amount
  - Paid
  - Pending

RULES:
- RM WO cannot close if variations are not completed (recommended)

----------------------------------------------------

13. REPORTING

Report generated ONLY from RM WO

INCLUDES:
1. RM Work Details
2. All Variation WOs
3. Financial Summary

Variation WO:
- NO final report button
- Optional: View Details only

----------------------------------------------------

14. SLA HANDLING

- SLA applies ONLY to RM WO
- Variation WO has NO SLA

OPTIONAL:
- Manual SLA Pause toggle (Admin only)
- Must be audit logged

----------------------------------------------------

15. NOTIFICATIONS (REAL-TIME)

Trigger notifications for:

- Quote submitted
- Quote approved
- Technician assigned
- Job completed
- Verification pending
- Verified
- Invoice generated
- Payment received

----------------------------------------------------

16. PERMISSIONS

ADMIN / MANAGER:
- Full access
- Quote, Assign, Verify, Billing, Close

TECHNICIAN:
- Execution only
- No financial access

----------------------------------------------------

17. EDGE CASE BLOCKING

System MUST BLOCK:

- Creating variation from PPM
- Creating variation from variation
- Assignment before quote approval
- Job execution before approval
- Billing before verification

====================================================
EXPECTED RESULT
====================================================

✔ Strict workflow control  
✔ SLA integrity preserved  
✔ Financial governance enforced  
✔ Role-based access clarity  
✔ Parent-child traceability  
✔ Real-world contract compliance  

====================================================
DO NOT
====================================================

❌ Do NOT auto-complete billing  
❌ Do NOT auto-close without conditions  
❌ Do NOT assign SLA to variation  
❌ Do NOT expose financials to technician  