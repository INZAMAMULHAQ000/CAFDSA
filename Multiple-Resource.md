Implement Multi-Resource Assignment for WorkOrders.

---------------------------------------
OBJECTIVE
---------------------------------------

Allow assigning multiple resources (users) to a single WorkOrder.

Replace current single-resource limitation with scalable structure.

---------------------------------------
PHASE 1: CREATE ENTITY
---------------------------------------

Create new entity:

WorkOrderResource

Fields:

- Id (int, PK)
- WorkOrderId (int, FK)
- UserId (int, FK)
- AssignedDate (DateTime)
- Role (string, optional: "Lead", "Support")

---------------------------------------
PHASE 2: RELATIONSHIPS
---------------------------------------

Configure:

- WorkOrder → Many WorkOrderResources
- UserAccount → Many WorkOrderResources

Fluent API:

- Foreign keys required
- OnDelete: Restrict (prevent cascade delete)

---------------------------------------
PHASE 3: DB CONTEXT
---------------------------------------

- Add DbSet<WorkOrderResource> to DbContext
- Create migration
- Update database

---------------------------------------
PHASE 4: UI (RESOURCES TAB)
---------------------------------------

Replace existing read-only Resources tab with:

1. TABLE:

Columns:
- Resource Name (User.FullName)
- Role
- Assigned Date

2. BUTTON:

"Add Resource"

3. ADD FORM (simple inline or modal):

- Dropdown:
    Source: user_accounts
    Filter:
        AccountDisabled = false
        AND (AccountProfile == "Resource" OR IntuitiveUserRole == "Resource")

- Role (optional dropdown or text)

- Button: Add

---------------------------------------
PHASE 5: FUNCTIONALITY
---------------------------------------

- Add resource to WorkOrder
- Remove resource from WorkOrder
- Prevent duplicate assignment:
    (same UserId + WorkOrderId)

- Auto set:
    AssignedDate = NOW

---------------------------------------
PHASE 6: SECURITY
---------------------------------------

IF Admin:
    - Can Add / Remove resources

IF Resource:
    - Read-only view
    - No buttons visible

---------------------------------------
PHASE 7: DATA LOADING
---------------------------------------

When loading WorkOrder:

- Include WorkOrderResources
- Include UserAccount (for names)

---------------------------------------
EXPECTED RESULT
---------------------------------------

- WorkOrder supports multiple resources
- Clean UI for managing assignments
- No duplicates
- Role-based control enforced

---------------------------------------
DO NOT
---------------------------------------

- Do NOT remove existing AssignedUserId (keep it for now)
- Do NOT break existing assignment logic
- Do NOT overcomplicate UI