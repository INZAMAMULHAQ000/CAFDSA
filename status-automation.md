Implement Level Of Completion (LOC) driven Status Automation for WorkOrders.

---------------------------------------
OBJECTIVE
---------------------------------------

Convert WorkOrder into a process-driven entity where:

- LOC updates automatically control Status
- System updates key lifecycle dates
- System logs events automatically

---------------------------------------
PHASE 1: LOC → STATUS MAPPING
---------------------------------------

Define mapping logic:

- If LOC == 0 → Status = "New"
- If LOC > 0 AND LOC < 100 → Status = "In Progress"
- If LOC == 100 → Status = "Completed"

---------------------------------------
PHASE 2: UPDATE SAVE LOGIC
---------------------------------------

Inside WorkOrder save (especially Resource flow):

1. Fetch existing WorkOrder from DB

2. Compare:
    oldLOC vs newLOC

3. Apply:

- Update Status based on LOC mapping

---------------------------------------
PHASE 3: AUTO DATE MANAGEMENT
---------------------------------------

IF oldLOC == 0 AND newLOC > 0:
    Set RespondDate = NOW (if null)
    Set AttendDate = NOW (if null)

IF newLOC == 100:
    Set FinishedDate = NOW (if null)

---------------------------------------
PHASE 4: AUTO EVENT LOGGING
---------------------------------------

Insert into WorkOrderEvents:

1. LOC Change:
    "LOC updated from {oldLOC}% to {newLOC}%"

2. Status Change (only if changed):
    "Status changed from {oldStatus} to {newStatus}"

---------------------------------------
PHASE 5: ADMIN FLOW
---------------------------------------

Apply SAME automation when Admin updates LOC

---------------------------------------
RULES
---------------------------------------

- Do NOT break existing Task Events logic
- Do NOT duplicate events unnecessarily
- Only log when values actually change
- Keep logic centralized in save method

---------------------------------------
EXPECTED RESULT
---------------------------------------

- Resource updates LOC → system reacts automatically
- Status is no longer manual
- Dates are tracked automatically
- Full lifecycle visibility achieved

---------------------------------------
DO NOT
---------------------------------------

- Do NOT move logic to UI
- Do NOT hardcode values in multiple places
- Keep implementation clean and centralized