OBJECTIVE:
Generate Work Orders from validated PPM Plans with SLA and scheduling.

====================================================
STEP 1 — CREATE INPUT MODAL (UI)
====================================================

Before WO creation, show modal:

Fields:

- Schedule Time (default: 12:00 AM)
- Respond Time (default: 10:00 AM Day 1)
- Attend Time (default: 5:00 AM Day 1)
- Resolve Time (default: End of Day 3)

Buttons:
[Confirm] [Cancel]

====================================================
STEP 2 — FETCH PPM PLANS
====================================================

Get:

All ACTIVE PpmPlans (or selected ones)

Fields needed:

- AssetId
- NextRunDate
- Frequency
- Location hierarchy

====================================================
STEP 3 — CREATE WORK ORDER MODEL
====================================================

For each PPM Plan:

Create WorkOrder:

- Title → "PPM - {AssetName}"
- AssetId
- LocationId / BuildingId / FloorId / RoomId
- ScheduledDateTime
- CreatedDateTime (Now)
- Status = "Open"
- ServiceType = "PPM"

====================================================
STEP 4 — APPLY SCHEDULE TIME
====================================================

ScheduledDateTime =

NextRunDate (date) + Selected Time (from modal)

====================================================
STEP 5 — SLA CALCULATION
====================================================

Based on ScheduledDateTime:

- RespondBy = ScheduledDate + Respond Time
- AttendBy = ScheduledDate + Attend Time
- ResolveBy = ScheduledDate + 3 Days (default)

Store:

- SLA_RespondBy
- SLA_AttendBy
- SLA_ResolveBy

====================================================
STEP 6 — TRANSACTION (CRITICAL)
====================================================

Wrap entire process:

BEGIN TRANSACTION

For each PPM:
    Insert WorkOrder

IF any fail:
    ROLLBACK

ELSE:
    COMMIT

====================================================
STEP 7 — UPDATE PPM PLAN
====================================================

After WO creation:

Update:

- LastRunDate = NextRunDate
- NextRunDate = Recalculate (based on frequency)

====================================================
STEP 8 — UI DISPLAY (WO SECTION)
====================================================

Show below PPM grid:

WO Cards:

Each card shows:

- Asset Name
- Status
- Scheduled Date
- SLA countdown

On click:
→ Navigate to Work Order Details page

====================================================
STEP 9 — NAVIGATION
====================================================

On WO click:

Redirect:

/workorder/{id}

Load full details:

- SLA timers
- Status
- Asset hierarchy
- Task logs

====================================================
EXPECTED RESULT
====================================================

Click "Create WO" →

✔ All WOs created
✔ Each has SLA
✔ Each linked to asset
✔ Visible immediately
✔ Click → opens full details