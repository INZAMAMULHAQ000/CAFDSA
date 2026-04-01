Enhance Resource Performance section in AdminDashboard with advanced metrics.

---------------------------------------
OBJECTIVE
---------------------------------------

Provide deeper insights into resource performance.

---------------------------------------
PHASE 1: COMPLETION RATE
---------------------------------------

For each resource:

CompletionRate = (CompletedTasks / TotalTasks) * 100

Display as percentage (e.g., 75%)

---------------------------------------
PHASE 2: AVG COMPLETION TIME
---------------------------------------

Calculate:

AvgCompletionTime = Average(FinishedDate - ReportedDate)

Only include completed tasks.

Display in hours.

---------------------------------------
PHASE 3: SLA BREACH COUNT
---------------------------------------

Count tasks per resource where:

IsResponseBreached == true OR
IsResolutionBreached == true

---------------------------------------
PHASE 4: UI UPDATE
---------------------------------------

Update Resource Performance table:

Columns:

- Resource Name
- Total Tasks
- Completed
- Pending
- Completion Rate (%)
- Avg Completion Time (hrs)
- SLA Breaches

---------------------------------------
PHASE 5: VISUAL INDICATORS
---------------------------------------

Optional but recommended:

- Completion Rate:
    Green (>80%)
    Yellow (50–80%)
    Red (<50%)

- SLA Breach:
    Highlight high numbers

---------------------------------------
PHASE 6: QUERY OPTIMIZATION
---------------------------------------

IMPORTANT:

- Use EF Core GroupBy
- Avoid loading full dataset
- Perform calculations in SQL as much as possible

---------------------------------------
EXPECTED RESULT
---------------------------------------

- Admin can evaluate performance instantly
- Poor performers become visible
- System becomes decision-making tool