Perform final hardening and cleanup of WorkOrder module.

---------------------------------------
OBJECTIVE
---------------------------------------

Ensure WorkOrder module is clean, consistent, and production-ready.

---------------------------------------
PHASE 1: REMOVE UNUSED / DUPLICATE LOGIC
---------------------------------------

- Remove any old mock UI components
- Remove unused fields or duplicate logic
- Ensure no conflicting assignment systems (keep both but clearly separated)

---------------------------------------
PHASE 2: STANDARDIZE STATUS + LOC
---------------------------------------

Ensure:

- Status is ONLY controlled by LOC logic
- No manual overrides breaking consistency

---------------------------------------
PHASE 3: VALIDATION CHECKS
---------------------------------------

Ensure:

- WorkOrder cannot be saved without:
    - TaskNumber
    - Building (if required)
- Prevent invalid dates
- Prevent null critical fields

---------------------------------------
PHASE 4: PERFORMANCE CHECK
---------------------------------------

- Ensure NO `.ToList()` loading all WorkOrders unnecessarily
- Use pagination where needed (especially Tasks list)

---------------------------------------
PHASE 5: UI CONSISTENCY
---------------------------------------

- Sidebar tabs consistent naming
- No broken links (#)
- All tabs either:
    - Fully working
    OR
    - Hidden (no placeholders)

---------------------------------------
PHASE 6: SECURITY REVIEW
---------------------------------------

Verify:

Admin:
    Full control

Resource:
    - Only assigned tasks
    - Only allowed fields editable (LOC, Time, Events, Requirement status)

---------------------------------------
PHASE 7: FINAL TEST FLOW
---------------------------------------

Test full lifecycle:

1. Create WorkOrder
2. Assign resource
3. Add multiple resources
4. Resource logs time
5. Update LOC → Status auto changes
6. Add requirements
7. Upload documents
8. Complete task

Ensure everything flows without errors.

---------------------------------------
EXPECTED RESULT
---------------------------------------

- Clean, stable WorkOrder module
- No broken flows
- Production-ready behavior