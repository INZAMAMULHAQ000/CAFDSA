Implement a Notification System for WorkOrders.

---------------------------------------
OBJECTIVE
---------------------------------------

Notify users about important WorkOrder events:

- Assignment
- SLA Breach
- Completion

---------------------------------------
PHASE 1: CREATE ENTITY
---------------------------------------

Create Notification entity:

Fields:

- Id (int, PK)
- UserId (int, FK to UserAccount)
- Title (string)
- Message (string)
- IsRead (bool)
- CreatedDate (DateTime)
- WorkOrderId (int, optional FK)

---------------------------------------
PHASE 2: DB CONFIGURATION
---------------------------------------

- Add DbSet<Notification>
- Configure FK with UserAccount
- No cascade delete

---------------------------------------
PHASE 3: CREATE NOTIFICATION SERVICE
---------------------------------------

Create helper/service:

Method:

CreateNotification(userId, title, message, workOrderId)

---------------------------------------
PHASE 4: TRIGGER EVENTS
---------------------------------------

1. On Assignment:

When AssignedUserId changes:

→ Notify assigned user:

Title: "New Task Assigned"
Message: "You have been assigned WorkOrder #{TaskNumber}"

---------------------------------------

2. On SLA Breach:

When SLA breached:

→ Notify Admin:

Title: "SLA Breach"
Message: "WorkOrder #{TaskNumber} has breached SLA"

---------------------------------------

3. On Completion:

When Status = Completed:

→ Notify Admin:

Title: "Task Completed"
Message: "WorkOrder #{TaskNumber} is completed"

---------------------------------------
PHASE 5: UI (SIMPLE)
---------------------------------------

Add notification bell/icon in header:

- Show unread count
- Dropdown list:
    - Title
    - Message
    - Time

Click → mark as read

---------------------------------------
RULES
---------------------------------------

- Do NOT duplicate notifications
- Keep logic centralized
- Keep UI simple (no overdesign)

---------------------------------------
EXPECTED RESULT
---------------------------------------

- Users get real-time awareness
- System becomes proactive
- Foundation ready for future real-time (SignalR)