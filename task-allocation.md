Implement WorkOrder Assignment and Resource "My Tasks" module.

Follow clean architecture. Do NOT overcomplicate. Reuse existing patterns.

---------------------------------------
PHASE 1: WORKORDER ASSIGNMENT
---------------------------------------

1. MODEL UPDATE

Update WorkOrder entity:

- Add:
    int? AssignedUserId
    UserAccount? AssignedUser

- Configure relationship in DbContext:
    WorkOrder → UserAccount (Many-to-One)
    ForeignKey: AssignedUserId
    OnDelete: Restrict

- Create migration and update database

---------------------------------------
2. WORKORDER UI (TaskDetail.razor)
---------------------------------------

Add "Assigned To" field inside Details tab.

UI Behavior:

- Use Searchable Dropdown
- Source: user_accounts
- Filter:
    AccountDisabled = false
    AND (AccountProfile == "Resource" OR IntuitiveUserRole == "Resource")

Display:
    FullName (visible)
    UserID (value)

---------------------------------------
ROLE-BASED BEHAVIOR:

IF Admin:
    - Dropdown is editable

IF Resource:
    - Show as READONLY text (AssignedUser.FullName)
    - Do NOT allow editing

---------------------------------------
SAVE LOGIC:

- Persist AssignedUserId when saving WorkOrder
- Ensure no crash if null

---------------------------------------

---------------------------------------
PHASE 2: CREATE "MY TASKS" PAGE
---------------------------------------

Create new page: /mytasks

---------------------------------------
1. DATA LOADING
---------------------------------------

Load WorkOrders with:

- Include Building
- Include Location
- Include AssignedUser

FILTER (CRITICAL):

WHERE AssignedUserId == AuthService.CurrentUser.UserID

---------------------------------------
2. UI TABLE
---------------------------------------

Display columns:

- Task Number
- Description
- Building Name
- Location Name
- Priority
- Status
- Level Of Completion
- Due Date

Features:
- Sorting (basic)
- Clean table UI (reuse existing grid style if possible)

---------------------------------------
3. EMPTY STATE
---------------------------------------

If no tasks:
    Show message: "No tasks assigned"

---------------------------------------

---------------------------------------
PHASE 3: RESTRICTED TASK VIEW (RESOURCE)
---------------------------------------

When Resource clicks a task:

- Navigate to TaskDetail page

BUT enforce:

---------------------------------------
ROLE CHECK:

IF Resource:

    - Disable full EditForm
    - Show READONLY fields

    ONLY ALLOW:

        ✔ Level Of Completion (Dropdown)
            Source: dbo.LevelOfCompletions

        ✔ Task Events tab (already implemented)

---------------------------------------

IF Admin:

    - No restriction (full edit access)

---------------------------------------

---------------------------------------
PHASE 4: SECURITY RULES (VERY IMPORTANT)
---------------------------------------

1. NEVER show all WorkOrders to Resource
2. ALWAYS filter by AssignedUserId
3. DO NOT trust UI alone — enforce in queries

---------------------------------------

---------------------------------------
PHASE 5: NAVIGATION
---------------------------------------

After login:

IF Resource:
    Redirect → /mytasks

Ensure Resource can access ONLY:
    /mytasks
    /taskdetail (restricted view)

---------------------------------------

---------------------------------------
EXPECTED RESULT
---------------------------------------

- Admin can assign WorkOrders to Resources
- Resource logs in and sees ONLY their tasks
- Resource cannot edit full task
- Resource can update LOC + add events
- Data is secure and role-based

---------------------------------------
DO NOT:
---------------------------------------

- Do NOT modify existing tables except WorkOrder
- Do NOT introduce complex frameworks
- Do NOT break existing TaskDetail logic
- Keep it simple, clean, and scalable