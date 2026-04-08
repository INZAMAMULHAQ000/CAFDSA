# SLA ENGINE IMPLEMENTATION GUIDE

## Overview
Complete Priority-based SLA engine with Respond, Attend, and Resolve tracking, live timers, and breach detection.

---

## DATABASE SETUP

### Step 1: Create SLA Configuration Table
Run the SQL script:
```bash
BlazorApp1/create_sla_priority_config.sql
```

This creates:
- `SLAPriorityConfig` table
- Seeds P1-P4 configurations with appropriate timeframes

### Step 2: Alter WorkOrder Table
Run the SQL script:
```bash
BlazorApp1/alter_workorder_add_sla_fields.sql
```

This adds:
- Time tracking fields (ReportedTime, CreatedTime, AssignedTime)
- SLA due times (RespondDueTime, AttendDueTime, ResolveDueTime)
- SLA actual times (RespondActualTime, AttendActualTime, ResolveActualTime)
- SLA status fields (RespondStatus, AttendStatus, ResolveStatus)

---

## CODE COMPONENTS

### 1. Models
- **SLAPriorityConfig.cs**: Configuration model for P1-P4 SLA rules
- **WorkOrder.cs**: Updated with new SLA tracking fields

### 2. Services
- **SLAService.cs**: Core SLA engine logic
  - `InitializeSLAOnAssignment()`: Start SLA when resource assigned
  - `RecordRespondEvent()`: Record when resource accepts
  - `RecordAttendEvent()`: Record when LoC = "On Site"
  - `RecordResolveEvent()`: Record when work order completed
  - Timer and color calculation utilities

### 3. UI Components
- **SLASidebar.razor**: Right sidebar showing:
  - Timeline (Reported, Created, Assigned, Current Time)
  - SLA Configuration for selected priority
  - Live countdown timers (Respond, Attend, Resolve)
  - SLA status indicators (OK, BREACHED, PENDING)

---

## INTEGRATION POINTS

### TaskDetail.razor Integration

#### 1. Add SLA Sidebar to Layout
Add the SLA sidebar to the right side of the task detail page:

```razor
<div class="d-flex flex-grow-1 overflow-hidden">
    <!-- Existing content -->
    <div class="flex-grow-1 overflow-auto p-0 bg-white">
        <!-- Main content -->
    </div>
    
    <!-- NEW: SLA Sidebar -->
    <SLASidebar WorkOrder="@task" SLAConfig="@currentSLAConfig" />
</div>
```

#### 2. Add SLA State Variables
In the `@code` section:

```csharp
@inject BlazorApp1.Services.SLAService SLAService
private SLAPriorityConfig? currentSLAConfig;
private System.Threading.Timer? _slaTimer;
```

#### 3. Initialize SLA Timer
In `OnInitializedAsync()`:

```csharp
// Start SLA timer for live updates (every 1 second)
_slaTimer = new System.Threading.Timer(async _ => 
{
    await InvokeAsync(StateHasChanged);
}, null, 1000, 1000);

// Load SLA config
if (!string.IsNullOrEmpty(task.Priority))
{
    currentSLAConfig = await SLAService.GetSLAConfig(task.Priority);
}
```

#### 4. Handle Assignment Event
When a resource is assigned:

```csharp
private async Task SelectAssignee(int? userId)
{
    var previousUserId = task.AssignedUserId;
    task.AssignedUserId = userId;
    
    // Initialize SLA if first assignment
    if (!previousUserId.HasValue && userId.HasValue && !string.IsNullOrEmpty(task.Priority))
    {
        await SLAService.InitializeSLAOnAssignment(task.Id, task.Priority);
        
        // Reload task to get updated SLA fields
        using var context = DbFactory.CreateDbContext();
        task = await context.WorkOrders.FindAsync(task.Id) ?? task;
        
        // Load SLA config
        currentSLAConfig = await SLAService.GetSLAConfig(task.Priority);
    }
    
    showAssignDropdown = false;
    StateHasChanged();
}
```

#### 5. Handle RESPOND Event (Accept Button)
Add an "Accept" button for resources:

```razor
@if (isResource && task.AssignedUserId == AuthService.CurrentUser?.UserID && !task.RespondActualTime.HasValue)
{
    <button class="btn btn-success" @onclick="HandleAccept">
        <i class="bi bi-check-circle me-1"></i> Accept Work Order
    </button>
}
```

```csharp
private async Task HandleAccept()
{
    if (task.Id == 0) return;
    
    var success = await SLAService.RecordRespondEvent(task.Id);
    if (success)
    {
        // Reload task
        using var context = DbFactory.CreateDbContext();
        task = await context.WorkOrders.FindAsync(task.Id) ?? task;
        
        NotificationService.ShowSuccess("Work order accepted!");
        StateHasChanged();
    }
}
```

#### 6. Handle ATTEND Event (LoC Change)
When Level of Completion changes to "On Site":

```csharp
private async Task OnLevelOfCompletionChanged(string newLoC)
{
    task.LevelOfCompletion = newLoC;
    
    // Trigger ATTEND SLA if LoC is "On Site"
    if (newLoC == "On Site" && task.Id != 0 && !task.AttendActualTime.HasValue)
    {
        await SLAService.RecordAttendEvent(task.Id);
        
        // Reload task
        using var context = DbFactory.CreateDbContext();
        task = await context.WorkOrders.FindAsync(task.Id) ?? task;
    }
    
    StateHasChanged();
}
```

#### 7. Handle RESOLVE Event (Completion)
When work order is marked as completed:

```csharp
private async Task HandleMarkCompleted()
{
    task.Status = "Completed";
    
    // Trigger RESOLVE SLA
    if (task.Id != 0 && !task.ResolveActualTime.HasValue)
    {
        await SLAService.RecordResolveEvent(task.Id);
    }
    
    await HandleSave(false);
    NotificationService.ShowSuccess("Work order completed!");
}
```

#### 8. Dispose Timer
In `DisposeAsync()`:

```csharp
public async ValueTask DisposeAsync()
{
    _slaTimer?.Dispose();
    // ... existing disposal code
}
```

---

## TESTING GUIDE

### Test Scenario 1: P1 Critical Priority (5min/10min/60min)

1. **Create Work Order**
   - Open HelpDesk
   - Create new work order
   - Set Priority = "P1"
   - Set ReportedTime = NOW (automatically set on window open)
   - Save work order (CreatedTime = NOW)

2. **Assign Resource**
   - Assign a resource to the work order
   - Verify AssignedTime is set
   - Verify SLA sidebar shows:
     - RespondDueTime = AssignedTime + 5 minutes
     - AttendDueTime = AssignedTime + 10 minutes
     - ResolveDueTime = AssignedTime + 60 minutes
   - Verify all timers are counting down
   - Verify all statuses = "PENDING"

3. **Test RESPOND SLA**
   - Wait 3 minutes (within SLA)
   - Resource clicks "Accept" button
   - Verify RespondActualTime is recorded
   - Verify RespondStatus = "OK" (green)
   
   OR
   
   - Wait 6 minutes (breach)
   - Resource clicks "Accept" button
   - Verify RespondStatus = "BREACHED" (red)

4. **Test ATTEND SLA**
   - Change Level of Completion to "On Site"
   - Verify AttendActualTime is recorded
   - Verify AttendStatus = "OK" or "BREACHED" based on timing

5. **Test RESOLVE SLA**
   - Mark work order as "Completed"
   - Verify ResolveActualTime is recorded
   - Verify ResolveStatus = "OK" or "BREACHED" based on timing

### Test Scenario 2: P4 Low Priority (24hr/48hr/NO RESOLVE)

1. Create work order with Priority = "P4"
2. Assign resource
3. Verify ResolveDueTime is NULL
4. Verify only Respond and Attend timers are shown
5. Complete work order
6. Verify ResolveStatus remains NULL

### Test Scenario 3: Live Timer Colors

1. Create P1 work order and assign
2. Watch Respond timer:
   - First 4 minutes: GREEN background
   - Last 1 minute (20% remaining): ORANGE background
   - After 5 minutes: RED background, shows negative time

### Test Scenario 4: Idempotency

1. Create and assign work order
2. Click "Accept" button multiple times
3. Verify RespondActualTime is only recorded once
4. Verify RespondStatus doesn't change after first record

### Test Scenario 5: No Assignment = No SLA

1. Create work order
2. Do NOT assign resource
3. Verify SLA sidebar shows "SLA Not Started" message
4. Verify no timers are displayed

---

## VALIDATION CHECKLIST

- [ ] Database tables created successfully
- [ ] SLA configurations seeded (P1-P4)
- [ ] WorkOrder model updated with new fields
- [ ] SLAService registered in Program.cs
- [ ] SLA sidebar displays correctly
- [ ] Live timers update every second
- [ ] Timer colors change based on remaining time
- [ ] RESPOND event triggers on Accept
- [ ] ATTEND event triggers on LoC = "On Site"
- [ ] RESOLVE event triggers on Status = "Completed"
- [ ] SLA status shows OK/BREACHED correctly
- [ ] P4 priority has no Resolve SLA
- [ ] Idempotency: Events only trigger once
- [ ] No SLA tracking before assignment

---

## TROUBLESHOOTING

### Issue: Timers not updating
**Solution**: Verify `_slaTimer` is initialized in `OnInitializedAsync()` and disposed in `DisposeAsync()`

### Issue: SLA not starting on assignment
**Solution**: Check that `InitializeSLAOnAssignment()` is called in `SelectAssignee()` method

### Issue: ATTEND event not triggering
**Solution**: Verify LoC dropdown has `@onchange` event handler that calls `OnLevelOfCompletionChanged()`

### Issue: Database fields not found
**Solution**: Run both SQL scripts and restart application to apply EF Core model changes

### Issue: SLA config not loading
**Solution**: Verify Priority value matches exactly (case-sensitive): "P1", "P2", "P3", "P4"

---

## FUTURE ENHANCEMENTS

1. **SLA Pause/Resume**: Pause SLA during business hours only
2. **SLA Notifications**: Email/SMS alerts at 75%, 90%, and breach
3. **SLA Reports**: Dashboard showing breach statistics
4. **Custom SLA Rules**: Per-contract or per-building SLA configurations
5. **SLA Escalation**: Auto-escalate to manager on breach
6. **SLA History**: Track SLA changes and adjustments

---

## ARCHITECTURE NOTES

### Why Priority-Based?
- ServiceType is informational only
- Priority (P1-P4) drives all SLA calculations
- Consistent with enterprise CAFM systems

### Why Three SLAs?
- **Respond**: Resource acknowledges work order
- **Attend**: Resource arrives on site
- **Resolve**: Work order completed
- Provides granular tracking of service delivery

### Why Idempotent?
- Prevents duplicate SLA records
- Ensures accurate breach detection
- Maintains data integrity

### Why Live Timers?
- Real-time visibility for resources
- Proactive breach prevention
- Enhanced user experience

---

## SUPPORT

For issues or questions:
1. Check this implementation guide
2. Review SQL scripts for database schema
3. Inspect SLAService.cs for business logic
4. Verify TaskDetail.razor integration points
