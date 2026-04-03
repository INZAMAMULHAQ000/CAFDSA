We are upgrading the Time Records module to enterprise-level real-time tracking.

IMPORTANT:
Convert manual time entry into Start/Stop timer-based system.

====================================================

DATABASE UPDATE:

Update WorkOrderTimeRecord:

Add field:
- IsActive (bit, default false)

====================================================

BUSINESS LOGIC:

1. START WORK:

When user clicks "Start Work":
- Check if an active record already exists for this user and workorder
- If not:
    Create new WorkOrderTimeRecord:
        WorkOrderId
        UserId
        DateStarted = current UTC time
        IsActive = true

2. STOP WORK:

When user clicks "Stop Work":
- Find active record:
    WHERE WorkOrderId + UserId + IsActive = true

- Update:
    DateFinished = current UTC time
    TotalHours = DateFinished - DateStarted
    IsActive = false

3. VALIDATION:
- Prevent multiple active timers per user per workorder

====================================================

UI REQUIREMENTS (Time Records Tab):

1. Show button:

IF no active record:
    Show "Start Work"

IF active record exists:
    Show "Stop Work"

2. Keep existing table view below (history)

====================================================

EVENT LOGGING:

On STOP:
Create WorkOrderEvent:
- EventType: "Time Logged"
- Description: "{UserName} logged {X} hours"

====================================================

SECURITY:

- Only Resource/Admin can start/stop
- Resource can only control their own timer

====================================================

IMPORTANT:

Do NOT remove existing time records table.
Enhance it with timer-based workflow.