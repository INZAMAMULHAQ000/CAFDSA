We are upgrading the WorkOrder module to implement a SYSTEM-DRIVEN SLA ENGINE (enterprise-grade, no user dependency).

====================================================

GOAL:
SLA must START automatically when a WorkOrder is ASSIGNED.
No manual triggers. No UI buttons.

====================================================

STEP 1: DATABASE CHANGES

Update WorkOrder entity:

Add fields:

- AssignedDate (DateTime?)
- RespondBy (DateTime?)
- ResolveBy (DateTime?)
- SLAStatus (string) // "Within SLA", "Response Breached", "Resolution Breached"

====================================================

STEP 2: SLA CONFIG (HARDCODED FOR NOW)

Inside code:

Response SLA = 1 hour
Resolution SLA = 24 hours

====================================================

STEP 3: ASSIGNMENT TRIGGER LOGIC

Inside HandleSave (TaskDetail.razor):

WHEN:
AssignedUserId changes

DO:

1. Set AssignedDate = DateTime.UtcNow

2. Set:
   RespondBy = AssignedDate + 1 hour
   ResolveBy = AssignedDate + 24 hours

3. Insert WorkOrderEvent:
   "SLA Started: Response due at {RespondBy}, Resolution due at {ResolveBy}"

IMPORTANT:
Only trigger when assignment actually changes (not every save)

====================================================

STEP 4: SLA STATUS ENGINE (CORE LOGIC)

Create helper method:

UpdateSLAStatus()

Logic:

IF Now > ResolveBy:
    SLAStatus = "Resolution Breached"

ELSE IF Now > RespondBy:
    SLAStatus = "Response Breached"

ELSE:
    SLAStatus = "Within SLA"

====================================================

STEP 5: INTEGRATE SLA CHECK

Call UpdateSLAStatus():

- On every save
- On page load (OnInitializedAsync)

====================================================

STEP 6: UI DISPLAY (TaskDetail.razor)

In top header section:

Display:

- Respond By (datetime)
- Resolve By (datetime)
- SLA Status (colored badge)

Colors:
- Green → Within SLA
- Orange → Response Breached
- Red → Resolution Breached

====================================================

STEP 7: EVENT LOGGING

WHEN SLA status changes:

Insert WorkOrderEvent:

- "SLA Response Breached"
- "SLA Resolution Breached"

Avoid duplicate logs (log only on change)

====================================================

STEP 8: SAFETY RULE

If AssignedUserId is NULL:

- SLA should NOT start
- SLA fields remain NULL

====================================================

IMPORTANT RULES:

- SLA must NEVER depend on Start Work button
- SLA must ALWAYS be system-controlled
- Keep logic clean and centralized

====================================================