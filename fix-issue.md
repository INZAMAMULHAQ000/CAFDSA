TASK: Sync Assigned Leader with Resources Table (Fix Data Inconsistency)

====================================================

OBJECTIVE:
Ensure that whenever a WorkOrder has an AssignedUserId (Leader),
that user is automatically reflected in the WorkOrderResources table.

Currently:
- AssignedUserId (Leader) is stored in WorkOrder ✔
- Resources tab reads from WorkOrderResources ❌ (not synced)

This causes UI inconsistency.

====================================================

REQUIREMENTS:

1. AUTO-SYNC LEADER TO RESOURCES

When a WorkOrder is saved:

- If AssignedUserId is NOT NULL:
    Check if this user already exists in WorkOrderResources for this WorkOrder.

    IF NOT EXISTS:
        → Insert new WorkOrderResource:
            - WorkOrderId
            - UserId = AssignedUserId
            - Role = "Lead"

----------------------------------------------------

2. HANDLE LEADER CHANGE

If AssignedUserId changes:

- Find previous Leader in WorkOrderResources (Role = "Lead")
- Update that record:
    → Change Role = "Support"

- Then:
    → Ensure new AssignedUserId exists as:
        Role = "Lead"

----------------------------------------------------

3. PREVENT DUPLICATES

Ensure:
- A user cannot exist twice for same WorkOrder
- Use unique check on (WorkOrderId, UserId)

----------------------------------------------------

4. DO NOT BREAK EXISTING LOGIC

- Keep AssignmentHistory working
- Keep Task Events logging intact
- Do NOT modify UI structure
- Only enhance backend sync logic

----------------------------------------------------

5. IMPLEMENTATION LOCATION

Update logic inside:

TaskDetail.razor → HandleSave()

OR create a helper method:

SyncLeaderWithResources(WorkOrder task)

----------------------------------------------------

6. OPTIONAL (CLEANUP)

If AssignedUserId becomes NULL:
→ Remove any "Lead" role entries from WorkOrderResources

====================================================

EXPECTED RESULT:

- Assign Leader → instantly visible in Resources tab ✅
- Change Leader → old becomes Support, new becomes Lead ✅
- No duplicate entries ✅
- UI consistency achieved ✅

====================================================

Do NOT modify UI.
Focus only on backend synchronization logic.