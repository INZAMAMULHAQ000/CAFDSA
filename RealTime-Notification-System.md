OBJECTIVE:
Implement a real-time in-app notification system for the WorkOrder module using SignalR (Blazor Server compatible), with database-backed persistence and role-based delivery.

---

PHASE 1: DATABASE DESIGN

Create a new entity: Notification

Table: notifications

Columns:
- Id (int, PK, identity)
- UserId (int, FK -> user_accounts.UserID)
- Title (nvarchar(200))
- Message (nvarchar(500))
- Type (nvarchar(50)) -- e.g., "Assignment", "SLA", "Document", "General"
- RelatedWorkOrderId (int, nullable)
- IsRead (bit, default 0)
- CreatedDate (datetime)

Indexes:
- IX_notifications_UserId
- IX_notifications_IsRead

Add DbSet<Notification> in CafmDbContext.

---

PHASE 2: SIGNALR HUB

Create NotificationHub.cs

Features:
- Users join group based on UserId
- On connection:
    Groups.AddToGroupAsync(connectionId, $"user-{UserId}")

Methods:
- SendNotificationToUser(userId, notificationDto)

---

PHASE 3: NOTIFICATION SERVICE

Create NotificationService.cs

Responsibilities:
1. Save notification to DB
2. Send real-time update via SignalR

Method:
CreateNotification(int userId, string title, string message, string type, int? workOrderId)

Steps:
- Insert into DB
- Use IHubContext<NotificationHub> to push:
  Clients.Group($"user-{userId}").SendAsync("ReceiveNotification", notification)

---

PHASE 4: TRIGGER POINTS (CRITICAL)

Integrate into existing WorkOrder logic:

1. ASSIGNMENT:
When AssignedUserId changes:
→ Notify NEW user:
   Title: "New Task Assigned"
   Message: "You have been assigned to WorkOrder {TaskNumber}"

2. REASSIGNMENT:
→ Notify OLD user:
   "You have been unassigned from WorkOrder {TaskNumber}"

3. SLA BREACH:
→ Notify Assigned User:
   "SLA breached for WorkOrder {TaskNumber}"

4. DOCUMENT UPLOAD:
→ Notify Assigned User:
   "New document added to WorkOrder {TaskNumber}"

5. REQUIREMENT ADDED:
→ Notify Assigned User:
   "New requirement added to WorkOrder {TaskNumber}"

---

PHASE 5: UI IMPLEMENTATION

Add Notification Bell 🔔 in MainLayout.razor

Features:
- Icon with unread count badge
- Dropdown panel showing latest 10 notifications
- Mark as Read on click
- Navigate to WorkOrder on click

Fields to display:
- Title
- Message
- Time (e.g., "2 mins ago")

---

PHASE 6: REAL-TIME CLIENT

In MainLayout.razor:

- Establish SignalR connection
- Listen:
  connection.On<Notification>("ReceiveNotification", ...)

- Update UI instantly (no refresh)

---

PHASE 7: SECURITY

- Only authenticated users receive notifications
- Users only receive their own notifications
- Validate UserId before sending

---

PHASE 8: TESTING CHECKLIST

1. Assign task → notification appears instantly (no refresh)
2. Reassign → old + new users notified
3. Upload document → notification triggered
4. Refresh page → notifications persist (DB-backed)
5. Click notification → navigates to WorkOrder

---

NOTES:
- Use lightweight DTO for SignalR (avoid sending EF entities directly)
- Ensure async/await properly used
- Follow existing DbFactory pattern for DB calls
- Keep UI clean and minimal (enterprise style)

EXPECTED RESULT:
A fully functional real-time notification system similar to IBM Maximo / enterprise CAFM systems.