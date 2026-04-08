OBJECTIVE:
Implement a complete SLA engine based on Priority (P1–P4), with Respond, Attend, and Resolve tracking, live timers, and breach detection.

====================================================
STEP 1: DATABASE DESIGN
====================================================

Create table: SLAPriorityConfig

Fields:
- Id (int)
- Priority (string)  // P1, P2, P3, P4
- RespondMinutes (int)
- AttendMinutes (int)
- ResolveMinutes (int, nullable for P4)
- IsActive (bool)

----------------------------------------------------

Seed Data:

P1:
Respond = 5
Attend = 10
Resolve = 60

P2:
Respond = 30
Attend = 60
Resolve = 180

P3:
Respond = 180
Attend = 360
Resolve = 1440

P4:
Respond = 1440
Attend = 2880
Resolve = NULL

====================================================
STEP 2: WORKORDER TABLE UPDATE
====================================================

Add fields:

- ReportedTime (DateTime)
- CreatedTime (DateTime)
- AssignedTime (DateTime)

-----------------------------

- RespondDueTime (DateTime)
- AttendDueTime (DateTime)
- ResolveDueTime (DateTime, nullable)

-----------------------------

- RespondActualTime (DateTime, nullable)
- AttendActualTime (already exists)
- ResolveActualTime (DateTime, nullable)

-----------------------------

- RespondStatus (string)
- AttendStatus (string)
- ResolveStatus (string)

====================================================
STEP 3: EVENT FLOW IMPLEMENTATION
====================================================

1. ON WINDOW OPEN:
- ReportedTime = NOW (frontend state)

2. ON WORKORDER CREATE:
- CreatedTime = NOW

3. ON ASSIGN RESOURCE:

- AssignedTime = NOW

Fetch SLA config based on Priority

SET:

RespondDueTime = AssignedTime + RespondMinutes
AttendDueTime  = AssignedTime + AttendMinutes

IF ResolveMinutes NOT NULL:
    ResolveDueTime = AssignedTime + ResolveMinutes

====================================================
STEP 4: RESPOND SLA (ACCEPT EVENT)
====================================================

Trigger: Resource clicks ACCEPT

IF RespondActualTime IS NULL:

    RespondActualTime = NOW

    IF RespondActualTime <= RespondDueTime:
        RespondStatus = "OK"
    ELSE:
        RespondStatus = "BREACHED"

====================================================
STEP 5: ATTEND SLA (LoC TRIGGER)
====================================================

Already implemented:

Trigger: LoC == "On Site"

IF AttendActualTime IS NULL:

    AttendActualTime = NOW

    IF AttendActualTime <= AttendDueTime:
        AttendStatus = "OK"
    ELSE:
        AttendStatus = "BREACHED"

====================================================
STEP 6: RESOLVE SLA (COMPLETION EVENT)
====================================================

Trigger: WorkOrder.Status == "Completed"

IF ResolveActualTime IS NULL:

    ResolveActualTime = NOW

    IF ResolveDueTime IS NOT NULL:

        IF ResolveActualTime <= ResolveDueTime:
            ResolveStatus = "OK"
        ELSE:
            ResolveStatus = "BREACHED"

====================================================
STEP 7: LIVE TIMER (FRONTEND)
====================================================

For each SLA:

RemainingTime = DueTime - CURRENT TIME

Update every second using timer

----------------------------------------------------

Display:

- Respond Timer
- Attend Timer
- Resolve Timer

----------------------------------------------------

Color Rules:

IF RemainingTime > 20% → Green
IF RemainingTime <= 20% → Orange
IF NOW > DueTime → Red

====================================================
STEP 8: RIGHT SIDEBAR UI
====================================================

SECTION 1: TIMES

- Reported Time
- Created Time
- Assigned Time
- Live System Clock

----------------------------------------------------

SECTION 2: SLA CONFIG

Display selected Priority SLA:

Respond / Attend / Resolve durations

----------------------------------------------------

SECTION 3: LIVE TIMERS

Countdown timers for:
- Respond
- Attend
- Resolve

----------------------------------------------------

SECTION 4: STATUS

- Respond → OK / BREACHED
- Attend → OK / BREACHED
- Resolve → OK / BREACHED

====================================================
STEP 9: VALIDATION
====================================================

- Priority must exist in SLA config
- AssignedTime must exist before SLA starts
- Prevent duplicate SLA triggers

====================================================
IMPORTANT RULES
====================================================

- SLA starts ONLY at AssignedTime
- SLA NEVER depends on ServiceType
- Each SLA triggers ONLY once
- Do NOT recalculate past SLA
- System must be idempotent

====================================================
GOAL
====================================================

Create a fully functional, real-time SLA engine with accurate tracking, clean UI, and enterprise-grade reliability.