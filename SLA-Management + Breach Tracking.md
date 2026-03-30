Implement SLA (Service Level Agreement) tracking and breach detection for WorkOrders.

---------------------------------------
OBJECTIVE
---------------------------------------

Introduce time-based control to WorkOrders:

- Define SLA response and resolution deadlines
- Automatically detect breaches
- Log SLA events

---------------------------------------
PHASE 1: MODEL UPDATE
---------------------------------------

Update WorkOrder model:

Add fields:

- ResponseDueDate (DateTime?)
- ResolutionDueDate (DateTime?)
- IsResponseBreached (bool)
- IsResolutionBreached (bool)

---------------------------------------
PHASE 2: SLA CONFIG (SIMPLE VERSION)
---------------------------------------

Define default SLA rules (hardcoded for now):

- Response SLA = 2 hours from ReportedDate
- Resolution SLA = 24 hours from ReportedDate

---------------------------------------
PHASE 3: SET SLA DATES ON CREATE
---------------------------------------

When WorkOrder is created:

- ResponseDueDate = ReportedDate + 2 hours
- ResolutionDueDate = ReportedDate + 24 hours

---------------------------------------
PHASE 4: BREACH DETECTION LOGIC
---------------------------------------

Whenever WorkOrder is loaded OR saved:

Check:

IF current time > ResponseDueDate AND RespondDate is NULL:
    IsResponseBreached = true

IF current time > ResolutionDueDate AND FinishedDate is NULL:
    IsResolutionBreached = true

---------------------------------------
PHASE 5: EVENT LOGGING
---------------------------------------

When breach first occurs:

Insert into WorkOrderEvents:

- "Response SLA breached"
- "Resolution SLA breached"

IMPORTANT:
Only log ONCE (avoid duplicates)

---------------------------------------
PHASE 6: UI DISPLAY
---------------------------------------

In Task Detail:

- Show SLA Status:

    Response SLA:
        ✔ On Time
        ❌ Breached

    Resolution SLA:
        ✔ On Time
        ❌ Breached

Use simple color indicators if possible.

---------------------------------------
RULES
---------------------------------------

- Do NOT break existing logic
- Keep SLA logic centralized
- Do NOT hardcode in multiple places
- Avoid duplicate event logs

---------------------------------------
EXPECTED RESULT
---------------------------------------

- Every task has deadlines
- System detects delays automatically
- SLA breaches are visible and logged