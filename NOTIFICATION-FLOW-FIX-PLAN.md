# Comprehensive Notification Flow Fix Plan

## Root Causes Identified

### Problem 1: Resource doesn't see "New WO Assigned" notification
- Notification IS created at TaskDetail.razor:1910-1918 when admin creates + assigns
- BUT: User preferences check in NotificationService.CreateNotification may silently skip it
- AND: Resource may be viewing MyTasks page, not the page with SignalR connection active
- AND: SignalR connection uses userId from AuthService.CurrentUser which may be null during initial load

### Problem 2: Admin doesn't see "Resource accepted/updated WO" notification
- NotifyCounterparty() uses hardcoded userId=1 (TaskDetail.razor:1835)
- If admin is not userId=1, notification goes to wrong person
- Only fires on LOC change, not on "acceptance" (0→>0 transition specifically)

### Problem 3: Missing notifications for critical actions
- Priority change: no notification
- Due date change: no notification
- Description/title change: no notification
- Resource added/removed: no notification
- Timer started/stopped: no notification
- Assignment history change: only notifies new/old assignee, not admins

## Fix Strategy

### Fix 1: Replace hardcoded admin userId with dynamic lookup
- Create helper method to find all admin users or WO creator
- Notify ALL admins on resource actions
- Notify specific admin who created the WO

### Fix 2: Add comprehensive notification triggers for EVERY action
- Priority changed → notify assigned user + admins
- Due date changed → notify assigned user
- Status changed → notify assigned user + admins
- Resource added → notify new resource
- Resource removed → notify removed resource
- Timer started/stopped → notify admins
- Any field change → notify relevant parties

### Fix 3: Ensure notification preferences don't silently block critical notifications
- Always send "Assignment" notifications regardless of preference (they're critical)
- Log when a notification is skipped due to preferences

### Fix 4: Fix SignalR delivery reliability
- Ensure SignalR connection is established before notifications are sent
- Add reconnection handler that reloads notifications from DB
- Add fallback: if SignalR fails, notification still exists in DB for next page load

## Execution Order
1. Create NotificationDispatcher service (centralized, smart routing)
2. Fix hardcoded admin userId in TaskDetail.razor
3. Add missing notification triggers in TaskDetail.razor
4. Add missing notification triggers in WorkOrderTimeRecords.razor
5. Add missing notification triggers in WorkOrderResources.razor
6. Fix SignalR reconnect recovery in MainLayout.razor
7. Build and verify
