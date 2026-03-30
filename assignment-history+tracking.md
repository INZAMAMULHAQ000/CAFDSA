Implement WorkOrder Assignment History tracking.

---------------------------------------
OBJECTIVE
---------------------------------------

Track every assignment change for WorkOrders with full audit history.

---------------------------------------
PHASE 1: CREATE ENTITY
---------------------------------------

Create new entity:

WorkOrderAssignmentHistory

Fields:

- Id (int, PK)
- WorkOrderId (int, FK)
- FromUserId (int, nullable)
- ToUserId (int, nullable)
- ChangedByUserId (int)
- ChangedDate (DateTime)

Navigation:

- WorkOrder
- FromUser (UserAccount)
- ToUser (UserAccount)

---------------------------------------
PHASE 2: DB CONFIGURATION
---------------------------------------

1. Add DbSet:
    DbSet<WorkOrderAssignmentHistory>

2. Configure relationships:

- WorkOrder → Many histories
- UserAccount → optional relations (no cascade delete)

---------------------------------------
PHASE 3: HOOK INTO SAVE LOGIC
---------------------------------------

Inside HandleSave:

1. Fetch existing WorkOrder (tracked or fresh)

2. Compare:

    oldAssignedUserId vs newAssignedUserId

3. IF changed:

    Insert new record:

    WorkOrderAssignmentHistory:
        WorkOrderId = task.Id
        FromUserId = oldAssignedUserId
        ToUserId = newAssignedUserId
        ChangedByUserId = CurrentUser.UserID
        ChangedDate = NOW

---------------------------------------
PHASE 4: EVENT LOG (KEEP CONSISTENT)
---------------------------------------

Also ensure Task Events logs:

"Assignment changed from X to Y"

(This already exists — DO NOT duplicate)

---------------------------------------
PHASE 5: UI (READ ONLY)
---------------------------------------

Add new sidebar tab:

"Assignment History"

Display table:

Columns:
- From User
- To User
- Changed By
- Date

Order by newest first

READ ONLY (no inputs)

---------------------------------------
RULES
---------------------------------------

- Only log when assignment actually changes
- Do NOT log on every save
- Keep consistent with existing audit pattern
- Do NOT break current assignment feature

---------------------------------------
EXPECTED RESULT
---------------------------------------

- Every assignment tracked
- Full audit trail visible
- Enterprise-grade traceability