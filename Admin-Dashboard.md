Implement an Admin Dashboard for WorkOrder system.

---------------------------------------
OBJECTIVE
---------------------------------------

Provide a high-level operational overview for Admin users.

---------------------------------------
PHASE 1: CREATE DASHBOARD PAGE
---------------------------------------

Create new page:

AdminDashboard.razor

Accessible only for Admin users.

---------------------------------------
PHASE 2: CORE METRICS
---------------------------------------

Display cards:

- Total WorkOrders
- Open (Status = New)
- In Progress
- Completed
- SLA Breached (Response OR Resolution)

---------------------------------------
PHASE 3: OVERDUE TASKS TABLE
---------------------------------------

Show table:

Columns:
- TaskNumber
- Building
- Assigned To
- Due Date
- Status

Filter:
- Only tasks where SLA breached OR overdue

---------------------------------------
PHASE 4: RESOURCE PERFORMANCE
---------------------------------------

Group WorkOrders by AssignedUserId:

Show:

- Resource Name
- Total Tasks
- Completed Tasks
- Pending Tasks

---------------------------------------
PHASE 5: VISUAL UI
---------------------------------------

- Use simple cards (top section)
- Tables below
- No heavy charts (keep it clean)

---------------------------------------
PHASE 6: DATA QUERY OPTIMIZATION
---------------------------------------

IMPORTANT:

- DO NOT load all WorkOrders into memory
- Use EF queries with Count(), GroupBy()

---------------------------------------
RULES
---------------------------------------

- Admin only access
- Keep queries efficient
- No duplicate calculations

---------------------------------------
EXPECTED RESULT
---------------------------------------

- Admin sees full system health
- Can identify bottlenecks instantly
- Foundation for future analytics