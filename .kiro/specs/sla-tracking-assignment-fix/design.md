# SLA Tracking Assignment Fix - Bugfix Design

## Overview

The SLA tracking system has the infrastructure in place (database fields, SlaService, SLASidebar component) but fails to properly initialize, display, and update SLA metrics when work orders are assigned. This bugfix addresses 8 defect conditions that prevent the system from capturing assignment timestamps, calculating SLA due times, displaying live countdown timers, loading SLA configurations, recording attend events, detecting breaches, and auto-refreshing timers. The fix ensures the SLA tracking system functions as designed without modifying the underlying architecture.

## Glossary

- **Bug_Condition (C)**: The condition that triggers the bug - when a work order is assigned with a priority but SLA tracking fails to initialize or display correctly
- **Property (P)**: The desired behavior when SLA tracking is properly initialized - timestamps captured, timers displayed, configurations loaded, events recorded, breaches detected
- **Preservation**: Existing behaviors that must remain unchanged - unassigned work orders show "SLA Not Started", completed events show "✓ DONE", P4 has no resolve SLA, prevent re-initialization
- **SlaService**: The service class in `BlazorApp1/Services/SlaService.cs` that handles SLA initialization, event recording, and calculations
- **SLASidebar**: The Blazor component in `BlazorApp1/Components/Controls/SLASidebar.razor` that displays SLA information in the right sidebar
- **TaskDetail**: The main work order detail page in `BlazorApp1/Components/Pages/TaskDetail.razor` where assignment and LOC updates occur
- **AssignedTime**: The timestamp when a resource is first assigned to a work order, triggering SLA tracking initialization
- **RespondDueTime**: The calculated deadline for responding to the work order (AssignedTime + RespondMinutes)
- **AttendDueTime**: The calculated deadline for attending the work order (AssignedTime + AttendMinutes)
- **ResolveDueTime**: The calculated deadline for resolving the work order (AssignedTime + ResolveMinutes), null for P4
- **SLAPriorityConfig**: Database table containing SLA time limits for each priority (P1-P4)
- **LOC (Level of Completion)**: The status field that when set to "On Site" should trigger the attend event

## Bug Details

### Bug Condition

The bug manifests when a resource is assigned to a work order with a priority, but the SLA tracking system fails to properly initialize, display, or update. The system has all the necessary infrastructure but lacks proper integration between components, resulting in "N/A" displays, missing timestamps, non-functional timers, and unrecorded events.

**Formal Specification:**
```
FUNCTION isBugCondition(input)
  INPUT: input of type WorkOrderAssignmentEvent OR WorkOrderPageLoad OR LOCUpdateEvent
  OUTPUT: boolean
  
  RETURN (input.type == "assignment" AND input.workOrder.AssignedUserId IS NOT NULL AND input.workOrder.Priority IS NOT NULL)
         OR (input.type == "pageLoad" AND input.workOrder.AssignedTime IS NOT NULL)
         OR (input.type == "locUpdate" AND input.newLOC == "On Site" AND input.workOrder.AssignedTime IS NOT NULL)
         AND (
           input.workOrder.AssignedTime IS NULL  // Defect 1: timestamp not captured
           OR input.workOrder.RespondDueTime IS NULL  // Defect 2: SLA times not calculated
           OR slaConfigNotLoaded(input.workOrder.Priority)  // Defect 4 & 7: config not loaded
           OR (input.type == "locUpdate" AND input.workOrder.AttendActualTime IS NULL)  // Defect 5: attend event not recorded
           OR (DateTime.Now > input.workOrder.RespondDueTime AND input.workOrder.RespondStatus != "BREACHED")  // Defect 6: breach not detected
           OR timersNotRefreshing()  // Defect 8: timers static
         )
END FUNCTION
```

### Examples

- **Defect 1**: User assigns "John Smith" to work order #WO-12345 with priority P1. The sidebar shows "Assigned: N/A" instead of "Assigned: 15/01/2025 14:30:00"

- **Defect 2**: Work order #WO-12346 is assigned at 14:30 with priority P2 (30min respond, 60min attend). The header bar shows "RESPONSE SLA: N/A (N/A)" instead of "RESPONSE SLA: 00:29:45 (3:00 PM)"

- **Defect 3**: Work order #WO-12347 is assigned with priority P1. The sidebar displays "SLA Not Started" message instead of showing the SLA configuration table (Respond: 5 min, Attend: 10 min, Resolve: 60 min) and live countdown timers

- **Defect 4**: User clicks on Priority dropdown and selects "P3". The sidebar does not display the SLA timing table showing Response: 180 min, Attend: 360 min, Resolve: 1440 min

- **Defect 5**: Resource updates LOC from "Travelling" to "On Site" at 14:45. The system does not call `SlaService.RecordAttendEvent()`, leaving AttendActualTime null and the attend timer continuing to count down

- **Defect 6**: Work order #WO-12348 has RespondDueTime of 14:30, current time is 14:35. The timer shows "-00:05:00" but RespondStatus remains "PENDING" instead of changing to "BREACHED" with red display

- **Defect 7**: User navigates to work order detail page for an already-assigned work order with priority P2. The page loads but does not call `SlaService.GetSLAConfig("P2")`, so the sidebar cannot display SLA configuration

- **Defect 8**: User views work order with active SLA timers. The countdown displays "00:15:30" but remains static, not updating every second to show "00:15:29", "00:15:28", etc.

## Expected Behavior

### Preservation Requirements

**Unchanged Behaviors:**
- Unassigned work orders must continue to display "SLA Not Started" message in the sidebar
- Work orders assigned without a priority must continue to prevent SLA initialization
- Re-assignment of an already-assigned work order must continue to preserve the original AssignedTime
- Completed SLA events (RespondActualTime, AttendActualTime, ResolveActualTime set) must continue to display "✓ DONE" instead of countdown timers
- Priority P4 work orders must continue to not display a Resolution SLA timer (ResolveDueTime remains null)
- Work order status change to "Closed" must continue to trigger resolve event recording
- Admin users must continue to view SLA information in read-only format without manual field editing capability
- ReportedTime and CreatedTime fields must continue to display correctly without modification

**Scope:**
All inputs that do NOT involve work order assignment with a priority, page loads with assigned work orders, or LOC updates to "On Site" should be completely unaffected by this fix. This includes:
- Creating new unassigned work orders
- Editing work order fields other than assignment and LOC
- Viewing work orders without SLA tracking active
- All other work order operations (documents, resources, time records, etc.)

## Hypothesized Root Cause

Based on the bug description and code analysis, the most likely issues are:

1. **Missing SLA Initialization Call**: The `SelectAssignee` method in TaskDetail.razor calls `SlaService.InitializeSLAOnAssignment` but may not be properly awaiting the result or reloading the work order with updated SLA fields

2. **SLA Config Not Loaded on Page Load**: The `OnInitializedAsync` or `OnParametersSetAsync` method in TaskDetail.razor does not call `SlaService.GetSLAConfig` when loading an already-assigned work order, so `currentSLAConfig` remains null

3. **Missing Attend Event Trigger**: The `SetLocFromLookup` method updates `task.LevelOfCompletion` but does not check if the new value is "On Site" and call `SlaService.RecordAttendEvent`

4. **No Breach Detection Logic**: The TaskDetail page does not periodically check if current time exceeds SLA due times and update status fields from "PENDING" to "BREACHED"

5. **No Timer Refresh Mechanism**: The SLASidebar component does not implement a timer (using `System.Threading.Timer` or JavaScript `setInterval`) to call `StateHasChanged()` every second for live countdown updates

6. **Header Bar Using Wrong Fields**: The header bar displays `task.ResponseDueDate` and `task.ResolutionDueDate` (old SLA engine fields) instead of `task.RespondDueTime` and `task.ResolveDueTime` (new SLA engine fields)

7. **Priority Selection Not Loading Config**: When a user selects a priority, the system does not immediately load and display the SLA configuration for that priority

8. **Missing SLA Config Parameter**: The SLASidebar component is instantiated but not passed the `currentSLAConfig` parameter, so it cannot display the configuration table

## Correctness Properties

Property 1: Bug Condition - SLA Tracking Initialization and Display

_For any_ work order assignment event where a resource is assigned to a work order with a priority, OR page load event where the work order is already assigned, OR LOC update event where LOC changes to "On Site", the fixed system SHALL capture timestamps, calculate SLA due times, load SLA configurations, display live countdown timers, record attend events, detect breaches, and auto-refresh displays.

**Validates: Requirements 2.1, 2.2, 2.3, 2.4, 2.5, 2.6, 2.7, 2.8**

Property 2: Preservation - Non-SLA Tracking Behavior

_For any_ work order operation that does NOT involve assignment with priority, page loads of assigned work orders, or LOC updates to "On Site", the fixed code SHALL produce exactly the same behavior as the original code, preserving all existing functionality for unassigned work orders, work orders without priority, completed SLA events, P4 resolve SLA handling, and all other work order operations.

**Validates: Requirements 3.1, 3.2, 3.3, 3.4, 3.5, 3.6, 3.7, 3.8**

## Fix Implementation

### Changes Required

Assuming our root cause analysis is correct:

**File**: `BlazorApp1/Components/Pages/TaskDetail.razor`

**Function**: `SelectAssignee`, `OnInitializedAsync`, `SetLocFromLookup`, `OnAfterRenderAsync`

**Specific Changes**:

1. **Fix SelectAssignee Method** (Defect 1, 2, 3):
   - Ensure `await SlaService.InitializeSLAOnAssignment(task.Id, task.Priority)` is properly awaited
   - After successful initialization, reload the work order from database to get updated SLA fields
   - Load SLA configuration: `currentSLAConfig = await SlaService.GetSLAConfig(task.Priority)`
   - Call `StateHasChanged()` to trigger UI update
   - Verify the SLASidebar component receives the `currentSLAConfig` parameter

2. **Add SLA Config Loading on Page Load** (Defect 7):
   - In `OnInitializedAsync` or `OnParametersSetAsync`, after loading the work order, check if `task.AssignedTime.HasValue && !string.IsNullOrEmpty(task.Priority)`
   - If true, call `currentSLAConfig = await SlaService.GetSLAConfig(task.Priority)`
   - This ensures SLA configuration is available when viewing already-assigned work orders

3. **Add Attend Event Recording** (Defect 5):
   - Modify `SetLocFromLookup` method to check if `name == "On Site"`
   - If true and `task.Id != 0 && task.AssignedTime.HasValue && !task.AttendActualTime.HasValue`, call `await SlaService.RecordAttendEvent(task.Id)`
   - Reload work order to get updated AttendActualTime and AttendStatus
   - Call `StateHasChanged()`

4. **Add Priority Selection Handler** (Defect 4):
   - Modify `SetPriorityFromLookup` method to load SLA configuration when priority is selected
   - After setting `task.Priority = code`, call `currentSLAConfig = await SlaService.GetSLAConfig(code)`
   - Call `StateHasChanged()` to update sidebar display

5. **Implement Breach Detection Timer** (Defect 6):
   - Add a `System.Threading.Timer` field: `private Timer? _slaMonitorTimer`
   - In `OnAfterRenderAsync` (firstRender), if `task.AssignedTime.HasValue`, start a timer that fires every 10 seconds
   - Timer callback should call `await SlaService.MonitorSla(task)` which checks for breaches and updates status fields
   - If `MonitorSla` returns true (changes detected), reload work order and call `InvokeAsync(StateHasChanged)`
   - Dispose timer in `IAsyncDisposable.DisposeAsync`

6. **Fix Header Bar SLA Display** (Defect 2):
   - Replace references to `task.ResponseDueDate` with `task.RespondDueTime`
   - Replace references to `task.ResolutionDueDate` with `task.ResolveDueTime`
   - Update `GetSlaColor` and `GetTimeLeft` methods to use new SLA engine fields
   - Ensure header bar displays calculated times from `RespondDueTime` and `ResolveDueTime`

**File**: `BlazorApp1/Components/Controls/SLASidebar.razor`

**Function**: `OnAfterRenderAsync`, component lifecycle

**Specific Changes**:

7. **Implement Auto-Refresh Timer** (Defect 8):
   - Add a `System.Threading.Timer` field: `private Timer? _refreshTimer`
   - In `OnAfterRenderAsync` (firstRender), if `WorkOrder.AssignedTime.HasValue`, start a timer that fires every 1 second
   - Timer callback should call `InvokeAsync(StateHasChanged)` to trigger re-render and update countdown displays
   - Dispose timer in `IAsyncDisposable.DisposeAsync` (implement IAsyncDisposable)
   - This ensures countdown timers update live every second

8. **Verify Parameter Binding**:
   - Ensure the SLASidebar component in TaskDetail.razor is instantiated with: `<SLASidebar WorkOrder="@task" SLAConfig="@currentSLAConfig" />`
   - Verify `currentSLAConfig` variable is declared in TaskDetail.razor code section

**File**: `BlazorApp1/Services/SlaService.cs`

**Function**: `MonitorSla`

**Specific Changes**:

9. **Enhance MonitorSla Method** (Defect 6):
   - The existing `MonitorSla` method already checks for breaches and updates status fields
   - Verify it properly detects when `DateTime.Now > RespondDueTime` and sets `RespondStatus = "BREACHED"`
   - Verify it properly detects when `DateTime.Now > AttendDueTime` and sets `AttendStatus = "BREACHED"`
   - Verify it properly detects when `DateTime.Now > ResolveDueTime` and sets `ResolveStatus = "BREACHED"`
   - Ensure it saves changes to database: `await _context.SaveChangesAsync()`
   - Return true if any status was changed, false otherwise

## Testing Strategy

### Validation Approach

The testing strategy follows a two-phase approach: first, surface counterexamples that demonstrate the bugs on unfixed code, then verify the fixes work correctly and preserve existing behavior.

### Exploratory Bug Condition Checking

**Goal**: Surface counterexamples that demonstrate the bugs BEFORE implementing the fix. Confirm or refute the root cause analysis. If we refute, we will need to re-hypothesize.

**Test Plan**: Write tests that simulate work order assignment, page loads, and LOC updates. Run these tests on the UNFIXED code to observe failures and understand the root causes.

**Test Cases**:
1. **Assignment Timestamp Test**: Create work order, assign resource with priority P1, verify AssignedTime is captured (will fail on unfixed code - shows N/A)
2. **SLA Calculation Test**: Assign resource at known time, verify RespondDueTime and AttendDueTime are calculated correctly (will fail - shows N/A)
3. **Sidebar Display Test**: Assign resource, verify sidebar shows SLA config table and timers (will fail - shows "SLA Not Started")
4. **Priority Selection Test**: Select priority P2, verify sidebar displays SLA timings (will fail - no display)
5. **Attend Event Test**: Update LOC to "On Site", verify AttendActualTime is recorded (will fail - remains null)
6. **Breach Detection Test**: Create work order with past RespondDueTime, verify status shows "BREACHED" in red (will fail - shows "PENDING")
7. **Page Load Test**: Navigate to already-assigned work order, verify SLA config is loaded (will fail - config null)
8. **Timer Refresh Test**: View work order with active timer, wait 5 seconds, verify countdown decrements (will fail - static display)

**Expected Counterexamples**:
- AssignedTime remains null after assignment
- RespondDueTime and AttendDueTime remain null after assignment
- Sidebar displays "SLA Not Started" even when assigned
- Priority selection does not trigger SLA config display
- LOC update to "On Site" does not record attend event
- Overdue timers show negative time but status remains "PENDING"
- Page load does not populate SLA configuration
- Countdown timers display static values

### Fix Checking

**Goal**: Verify that for all inputs where the bug condition holds, the fixed function produces the expected behavior.

**Pseudocode:**
```
FOR ALL input WHERE isBugCondition(input) DO
  result := handleWorkOrderOperation_fixed(input)
  ASSERT expectedBehavior(result)
END FOR

FUNCTION expectedBehavior(result)
  IF input.type == "assignment" THEN
    RETURN result.workOrder.AssignedTime IS NOT NULL
           AND result.workOrder.RespondDueTime IS NOT NULL
           AND result.workOrder.AttendDueTime IS NOT NULL
           AND result.slaConfig IS NOT NULL
           AND result.sidebarDisplaysTimers == true
  ELSE IF input.type == "pageLoad" THEN
    RETURN result.slaConfig IS NOT NULL
           AND result.sidebarDisplaysConfig == true
  ELSE IF input.type == "locUpdate" AND input.newLOC == "On Site" THEN
    RETURN result.workOrder.AttendActualTime IS NOT NULL
           AND result.workOrder.AttendStatus IN ["OK", "BREACHED"]
  END IF
END FUNCTION
```

### Preservation Checking

**Goal**: Verify that for all inputs where the bug condition does NOT hold, the fixed function produces the same result as the original function.

**Pseudocode:**
```
FOR ALL input WHERE NOT isBugCondition(input) DO
  ASSERT handleWorkOrderOperation_original(input) = handleWorkOrderOperation_fixed(input)
END FOR
```

**Testing Approach**: Property-based testing is recommended for preservation checking because:
- It generates many test cases automatically across the input domain
- It catches edge cases that manual unit tests might miss
- It provides strong guarantees that behavior is unchanged for all non-buggy inputs

**Test Plan**: Observe behavior on UNFIXED code first for non-SLA operations, then write property-based tests capturing that behavior.

**Test Cases**:
1. **Unassigned Work Order Preservation**: Observe that unassigned work orders display "SLA Not Started" on unfixed code, verify this continues after fix
2. **No Priority Preservation**: Observe that work orders without priority do not initialize SLA on unfixed code, verify this continues after fix
3. **Re-assignment Preservation**: Observe that re-assigning a work order preserves original AssignedTime on unfixed code, verify this continues after fix
4. **Completed Event Preservation**: Observe that completed SLA events show "✓ DONE" on unfixed code, verify this continues after fix
5. **P4 Resolve Preservation**: Observe that P4 work orders do not display resolve timer on unfixed code, verify this continues after fix
6. **Other Operations Preservation**: Observe that document uploads, time record entries, and other operations work correctly on unfixed code, verify this continues after fix

### Unit Tests

- Test `SelectAssignee` method with various scenarios (first assignment, re-assignment, with/without priority)
- Test `SetLocFromLookup` method with "On Site" and other LOC values
- Test `SlaService.InitializeSLAOnAssignment` with different priorities (P1-P4)
- Test `SlaService.RecordAttendEvent` with various timing scenarios
- Test `SlaService.MonitorSla` with overdue and on-time scenarios
- Test SLASidebar rendering with assigned and unassigned work orders
- Test header bar SLA display with calculated times
- Test timer refresh mechanism updates countdown displays

### Property-Based Tests

- Generate random work order states and verify SLA initialization works correctly for all assigned work orders with priority
- Generate random LOC values and verify attend event is only recorded for "On Site"
- Generate random time offsets and verify breach detection correctly identifies overdue SLAs
- Generate random priority values (P1-P4) and verify correct SLA configuration is loaded
- Test that all non-SLA operations continue to work across many scenarios

### Integration Tests

- Test full assignment flow: create work order → assign resource → verify sidebar displays timers → wait for timer update → verify countdown decrements
- Test attend event flow: assign work order → update LOC to "On Site" → verify attend event recorded → verify timer stops
- Test breach detection flow: assign work order with short SLA → wait for SLA to expire → verify status changes to "BREACHED" → verify red display
- Test page load flow: create and assign work order → navigate away → navigate back → verify SLA config and timers display correctly
- Test priority change flow: create work order → select priority → verify SLA config displays → assign resource → verify timers start
