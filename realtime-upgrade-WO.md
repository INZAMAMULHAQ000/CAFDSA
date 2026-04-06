We are upgrading the WorkOrder module to enterprise-level dynamic behavior based on Service Type.

====================================================
GOAL
====================================================

1. Move "Service Type" to TOP of form
2. Make entire form dynamic based on Service Type
3. Control SLA + field visibility + workflow automatically

====================================================
BACKEND CHANGES
====================================================

In WorkOrder entity:

ADD:
- ServiceType (string) 
    Values:
    - Reactive (RM)
    - Corrective (CM)
    - Preventive (PPM)

- SLAStartTime (DateTime?)
- SLADueTime (DateTime?)

====================================================
FRONTEND CHANGES (TaskDetail.razor)
====================================================

STEP 1: MOVE FIELD

Place "Service Type" at the VERY TOP of the form (above all inputs)

Render as dropdown:
- Reactive (RM)
- Corrective (CM)
- Preventive (PPM)

Make it REQUIRED

----------------------------------------------------

STEP 2: DYNAMIC UI LOGIC

Create computed flags:

bool isReactive = ServiceType == "Reactive";
bool isCorrective = ServiceType == "Corrective";
bool isPPM = ServiceType == "Preventive";

----------------------------------------------------

STEP 3: FIELD VISIBILITY RULES

IF Reactive (RM):

HIDE:
- Scheduled Date
- Appointment
- Contract Status (optional)
- Non-critical planning fields

SHOW ONLY:
- Reporter
- Description
- Location
- Priority (auto-set)
- Assignment

UI STYLE:
- Add RED badge: "EMERGENCY MODE"

----------------------------------------------------

IF Corrective (CM):

SHOW:
- All standard fields
- Due Date
- Assignment

HIDE:
- Scheduling-only fields (optional)

----------------------------------------------------

IF Preventive (PPM):

SHOW:
- Scheduled Date
- Appointment
- Planning fields

HIDE:
- Emergency UI

----------------------------------------------------

STEP 4: AUTO FIELD BEHAVIOR

IF Reactive:

AUTO SET:
- Priority = "Critical"
- Status = "New"

OPTIONAL:
- Disable editing of Priority

----------------------------------------------------

STEP 5: SLA AUTOMATION (CRITICAL LOGIC)

Inside HandleSave():

IF ServiceType == "Reactive" AND AssignedUserId is NOT NULL:

IF SLAStartTime is NULL:
    SLAStartTime = DateTime.Now

    SLADueTime = DateTime.Now + 1 hour

    INSERT WorkOrderEvent:
    "SLA started (1 hour) for emergency ticket"

----------------------------------------------------

STEP 6: UI DISPLAY

In top bar:

SHOW:

"SLA: XX mins remaining" (if Reactive)

Color:
- Green → Safe
- Orange → Near breach (<15 mins)
- Red → Breached

----------------------------------------------------

STEP 7: VALIDATION

Before Save:

- ServiceType must be selected
- Reporter must be selected
- Description required

====================================================
EXPECTED RESULT
====================================================

Scenario: Water leak at midnight

- Security creates ticket
- Selects "Reactive"
- Only minimal fields shown
- Admin assigns technician
→ SLA starts instantly (1 hour)
→ UI shows countdown
→ System behaves like real CAFM

====================================================
IMPORTANT RULES

- DO NOT break existing modules
- DO NOT remove existing fields — only hide dynamically
- Keep logic inside TaskDetail.razor + WorkOrder model

====================================================