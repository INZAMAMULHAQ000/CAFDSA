Implement full Time Records system for WorkOrders.

---------------------------------------
OBJECTIVE
---------------------------------------

Allow resources to log actual work time against WorkOrders.

---------------------------------------
PHASE 1: ENTITY
---------------------------------------

Create:

WorkOrderTimeRecord

Fields:

- Id (int, PK)
- WorkOrderId (int, FK)
- UserId (int, FK)
- DateStarted (DateTime)
- DateFinished (DateTime)
- TotalHours (decimal)

---------------------------------------
PHASE 2: RELATIONSHIPS
---------------------------------------

- WorkOrder → Many TimeRecords
- UserAccount → Many TimeRecords

OnDelete: Restrict

---------------------------------------
PHASE 3: UI (TIME RECORDS TAB)
---------------------------------------

Replace read-only view with:

TABLE:

Columns:
- Resource Name
- Date Started
- Date Finished
- Total Hours

---------------------------------------
PHASE 4: ADD ENTRY
---------------------------------------

Button: "Log Time"

Form:

- Resource (auto = current user if Resource role)
- Date Started
- Date Finished

Auto calculate:
    TotalHours = DateFinished - DateStarted

---------------------------------------
PHASE 5: RULES
---------------------------------------

- Only assigned resources can log time
- Admin can log for anyone
- Resource can log ONLY their own time

---------------------------------------
PHASE 6: VALIDATION
---------------------------------------

- DateFinished > DateStarted
- No negative hours
- Max reasonable hours (e.g. < 24)

---------------------------------------
PHASE 7: SECURITY
---------------------------------------

Admin:
    Full access

Resource:
    - Add only their records
    - View all records
    - Cannot edit others

---------------------------------------
EXPECTED RESULT
---------------------------------------

- Real work tracking implemented
- Hours captured per resource
- Foundation for cost + performance