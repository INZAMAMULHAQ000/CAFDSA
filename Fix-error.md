Fix role-based security for WorkOrder editing.

Current issue:
Resource users are able to edit full WorkOrder, which is NOT allowed.

Implement strict role-based control in 3 layers:
UI, Save Logic, and Data Access.

---------------------------------------
LAYER 1: UI LOCK (TaskDetail.razor)
---------------------------------------

1. Detect current user role:
   - Use existing AuthService.CurrentUser

2. Define:
   bool isAdmin = (CurrentUser.AccountProfile == "Admin" || CurrentUser.IntuitiveUserRole == "Admin");
   bool isResource = (CurrentUser.AccountProfile == "Resource" || CurrentUser.IntuitiveUserRole == "Resource");

3. Modify UI rendering:

IF isAdmin:
    - Show full EditForm (existing behavior)

IF isResource:
    - DO NOT render EditForm
    - Render READONLY view of fields (simple labels/text)

    ONLY ALLOW:
        - Level Of Completion (Dropdown)
        - Task Events tab (already implemented)

4. Assigned To field:

IF isAdmin:
    - Show searchable dropdown (existing)

IF isResource:
    - Show text only:
        AssignedUser.FullName
    - No dropdown

---------------------------------------
LAYER 2: SAVE LOGIC PROTECTION (CRITICAL)
---------------------------------------

In Save method (Submit handler):

1. Add role check:

IF isResource:

    - DO NOT update full WorkOrder

    - ONLY update:
        task.LevelOfCompletion

    - Ignore all other fields even if modified

    - Save only this field:
        context.WorkOrders
            .Where(w => w.Id == task.Id)
            .ExecuteUpdate(setters => setters
                .SetProperty(w => w.LevelOfCompletion, task.LevelOfCompletion)
            );

    - RETURN immediately after save

---------------------------------------
LAYER 3: DATA ACCESS GUARD (VERY IMPORTANT)
---------------------------------------

When loading TaskDetail:

1. After fetching task:

IF isResource AND task.AssignedUserId != CurrentUser.UserID:

    - Redirect to /mytasks
    - Do NOT allow access

---------------------------------------
LAYER 4: DISABLE FORM CONTROLS (EXTRA SAFETY)
---------------------------------------

Even in readonly mode:

- Ensure no input fields are editable
- Use disabled or plain text display

---------------------------------------
EXPECTED RESULT
---------------------------------------

ADMIN:
✔ Full control
✔ Can edit everything
✔ Can assign

RESOURCE:
✔ Can view assigned task
✔ Can update Level Of Completion
✔ Can add Task Events

❌ Cannot edit any other field
❌ Cannot assign task
❌ Cannot bypass restrictions

---------------------------------------
DO NOT:
---------------------------------------

- Do NOT remove existing logic
- Do NOT break Task Events
- Do NOT change database structure
- Keep changes minimal and safe