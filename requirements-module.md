Implement Requirements module for WorkOrders.

---------------------------------------
OBJECTIVE
---------------------------------------

Allow defining what is required to complete a WorkOrder.

---------------------------------------
PHASE 1: ENTITY
---------------------------------------

Create:

WorkOrderRequirement

Fields:

- Id (int, PK)
- WorkOrderId (int, FK)
- Description (string)
- RequiredQuantity (decimal, optional)
- Status (string: "Pending", "Ready", "Completed")
- CreatedDate (DateTime)

---------------------------------------
PHASE 2: RELATIONSHIP
---------------------------------------

- WorkOrder → Many Requirements
- OnDelete: Cascade or Restrict (safe handling)

---------------------------------------
PHASE 3: UI (REQUIREMENTS TAB)
---------------------------------------

TABLE:

Columns:
- Description
- Quantity
- Status
- Created Date

---------------------------------------
PHASE 4: ADD REQUIREMENT
---------------------------------------

Button: "Add Requirement"

Form:
- Description (required)
- Quantity (optional)
- Status (default = "Pending")

---------------------------------------
PHASE 5: FUNCTIONALITY
---------------------------------------

- Add requirement
- Update status
- Delete requirement

---------------------------------------
PHASE 6: SECURITY
---------------------------------------

Admin:
    Full control

Resource:
    - View only
    - (optional later: update status)

---------------------------------------
EXPECTED RESULT
---------------------------------------

- WorkOrder has structured requirements
- Clear visibility of what is needed
- Prepares system for inventory integration later