# Notification System Fix Plan

## Issues Summary

### Issue 1: Dropdown Filters Not Working
**Problem**: The Type and Read Status dropdown filters in the notification panel fetch nothing when changed, while the search bar works fine.

**Root Cause**: The `<select>` elements use `value="@filterType" @onchange="OnTypeChanged"` pattern. In Blazor Server, this can cause issues where the `ChangeEventArgs.Value` doesn't properly bind to the string field before `ApplyFilters()` is called, resulting in empty filter values being sent to the backend.

**Fix**: Change from `value` + `@onchange` to `@bind` with `@bind:after` (or `@bind:event="oninput"`) to ensure the field is updated before applying filters.

**File**: `MainLayout.razor` lines 124 and 133

---

### Issue 2: Additional Resources Not Receiving Notifications
**Problem**: Only the primary Assignee and Admin receive notifications. Additional resources selected from the Resources tab sidebar don't receive any notification updates.

**Root Cause Analysis**:
The `NotificationDispatcher.GetAllInvolvedUserIds()` method DOES include resources from `WorkOrderResources` table. However, several notification paths bypass this method and only notify the assigned user or admins:

1. **Completion notification** - `NotifyAdminsOfCompletion()` only notifies admins, missing resources
2. **Completion direct notification** - TaskDetail.razor line 2102 only notifies `task.AssignedUserId`
3. **SLA breach/warning** - `SlaService.BroadcastToAssignedAndAdmins()` only notifies assigned user + admins
4. **Document uploaded** - `NotifyDocumentUploaded()` only notifies assigned user
5. **Requirement added** - `NotifyRequirementAdded()` only notifies assigned user
6. **Timer started/stopped** - Only notifies assigned user
7. **Description changed** - Only notifies assigned user

**Note**: LOC changes, priority changes, due date changes, assignment changes, and location changes DO properly notify all resources via `NotifyAllParties()` → `NotifyAllOfWOUpdate()` → `NotifyAllInvolved()` → `GetAllInvolvedUserIds()`.

---

## Implementation Plan

### Phase 1: Fix Dropdown Filters (MainLayout.razor)

**Changes**:
1. Replace `value="@filterType" @onchange="OnTypeChanged"` with `@bind="filterType" @bind:after="OnTypeFilterApplied"`
2. Replace `value="@filterReadStatus" @onchange="OnReadStatusChanged"` with `@bind="filterReadStatus" @bind:after="OnReadStatusFilterApplied"`
3. Add new handler methods that reset page and apply filters after the bind completes
4. Change search input from `@oninput` to `@bind` with `@bind:event="oninput"` for consistency

### Phase 2: Wire Up Additional Resources to All Notifications

#### 2a. NotificationDispatcher.cs - Add new helper method
Add `NotifyAllResourcesOfEvent()` method that notifies assigned user + all resources (but NOT admins) for events where admin notification is handled separately.

#### 2b. NotificationDispatcher.cs - Update `NotifyAdminsOfCompletion()`
Change to `NotifyAllOfCompletion()` that notifies assigned user + all resources + all admins.

#### 2c. NotificationDispatcher.cs - Update `NotifyDocumentUploaded()`
Change signature to accept `workOrderId` and notify all resources, not just assigned user.

#### 2d. NotificationDispatcher.cs - Update `NotifyRequirementAdded()`
Change signature to accept `workOrderId` and notify all resources, not just assigned user.

#### 2e. NotificationDispatcher.cs - Add `NotifyAllResourcesOfTimerStart()` and `NotifyAllResourcesOfTimerStop()`
New methods to notify all resources when timers start/stop.

#### 2f. SlaService.cs - Update `BroadcastToAssignedAndAdmins()`
Add query for `WorkOrderResources` and notify each resource user in addition to assigned user and admins.

#### 2g. TaskDetail.razor - Update completion notification
Replace direct `CreateNotification` call to only assigned user with a call that includes all resources.

#### 2h. TaskDetail.razor - Update timer notifications
Update timer start/stop calls to notify all resources.

#### 2i. WorkOrderDocuments.razor - Update document upload notification
Update to pass workOrderId for resource notification.

#### 2j. WorkOrderRequirements.razor - Update requirement notification
Update to pass workOrderId for resource notification.

---

## Files to Modify

1. `BlazorApp1/Components/Layout/MainLayout.razor` - Fix dropdown filters
2. `BlazorApp1/Services/NotificationDispatcher.cs` - Add resource notification methods
3. `BlazorApp1/Services/SlaService.cs` - Include resources in SLA notifications
4. `BlazorApp1/Components/Pages/TaskDetail.razor` - Update notification calls
5. `BlazorApp1/Components/WorkOrderDocuments.razor` - Update document notification calls
6. `BlazorApp1/Components/WorkOrderRequirements.razor` - Update requirement notification calls

---

## Risk Assessment

- **Low Risk**: Filter fix is purely UI change, no data impact
- **Medium Risk**: Adding more notification recipients will increase notification volume. Users with notification preferences disabled for certain types will still be respected (preference check happens in `CreateNotification`).
- **Database**: No schema changes required. All changes use existing `WorkOrderResources` table.

---

## Testing Approach

1. Verify dropdown filters return results when Type or Read Status is selected
2. Verify search still works after filter fix
3. Create a work order with additional resources, then:
   - Change LOC and verify all resources receive notification
   - Change priority and verify all resources receive notification
   - Mark as completed and verify all resources receive notification
   - Upload document and verify all resources receive notification
   - Add requirement and verify all resources receive notification
   - Trigger SLA breach and verify all resources receive notification
