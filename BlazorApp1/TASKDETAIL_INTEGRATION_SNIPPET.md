# TaskDetail.razor Integration Snippets

## Quick Copy-Paste Integration Guide

### 1. Add Inject Statement (Top of File)
```razor
@inject BlazorApp1.Services.SLAService SLAService
```

### 2. Add SLA Sidebar to Layout (After Main Content)
Find the main content area and add the sidebar:

```razor
<div class="d-flex flex-grow-1 overflow-hidden">
    <!-- Existing inner sidebar -->
    <div class="inner-sidebar bg-light border-end" id="task-inner-sidebar">
        <!-- ... existing sidebar content ... -->
    </div>
    
    <div class="resizer resizer-left" id="inner-resizer"></div>

    <!-- Main Content Area -->
    <div class="flex-grow-1 overflow-auto p-0 bg-white">
        <!-- ... existing main content ... -->
    </div>

    <!-- NEW: SLA Sidebar -->
    <SLASidebar WorkOrder="@task" SLAConfig="@currentSLAConfig" />
</div>
```

### 3. Add State Variables (@code section)
```csharp
// SLA Engine Variables
private SLAPriorityConfig? currentSLAConfig;
private System.Threading.Timer? _slaTimer;
```

### 4. Update OnInitializedAsync()
Add this at the end of the method:

```csharp
protected override async Task OnInitializedAsync()
{
    // ... existing initialization code ...

    // Initialize SLA Timer (updates every 1 second)
    _slaTimer = new System.Threading.Timer(async _ => 
    {
        await InvokeAsync(StateHasChanged);
    }, null, 1000, 1000);

    // Load SLA config if priority is set
    if (!string.IsNullOrEmpty(task.Priority))
    {
        currentSLAConfig = await SLAService.GetSLAConfig(task.Priority);
    }
}
```

### 5. Update SelectAssignee() Method
Replace or update the existing method:

```csharp
private async Task SelectAssignee(int? userId)
{
    var previousUserId = task.AssignedUserId;
    task.AssignedUserId = userId;
    
    // Update navigation object for UI
    if (userId.HasValue)
    {
        var user = resourceUsers.FirstOrDefault(u => u.UserID == userId);
        if (user != null) task.AssignedUser = user;
    }
    else
    {
        task.AssignedUser = null;
    }
    
    // Initialize SLA on first assignment
    if (!previousUserId.HasValue && userId.HasValue && task.Id != 0 && !string.IsNullOrEmpty(task.Priority))
    {
        var success = await SLAService.InitializeSLAOnAssignment(task.Id, task.Priority);
        
        if (success)
        {
            // Reload task to get updated SLA fields
            using var context = DbFactory.CreateDbContext();
            task = await context.WorkOrders
                .Include(w => w.AssignedUser)
                .FirstOrDefaultAsync(w => w.Id == task.Id) ?? task;
            
            // Load SLA config
            currentSLAConfig = await SLAService.GetSLAConfig(task.Priority);
            
            NotificationService.ShowSuccess("Resource assigned and SLA tracking started!");
        }
    }
    
    showAssignDropdown = false;
    StateHasChanged();
}
```

### 6. Add Accept Button (For Resources)
Add this button in the toolbar section:

```razor
@if (isResource && task.AssignedUserId == AuthService.CurrentUser?.UserID && !task.RespondActualTime.HasValue && task.Id != 0)
{
    <button class="btn btn-success btn-sm" @onclick="HandleAccept">
        <i class="bi bi-check-circle me-1"></i> Accept Work Order
    </button>
}
```

### 7. Add HandleAccept() Method
```csharp
private async Task HandleAccept()
{
    if (task.Id == 0) return;
    
    var success = await SLAService.RecordRespondEvent(task.Id);
    
    if (success)
    {
        // Reload task to get updated SLA fields
        using var context = DbFactory.CreateDbContext();
        task = await context.WorkOrders
            .Include(w => w.AssignedUser)
            .FirstOrDefaultAsync(w => w.Id == task.Id) ?? task;
        
        NotificationService.ShowSuccess("Work order accepted! Respond SLA recorded.");
        StateHasChanged();
    }
}
```

### 8. Update Level of Completion Change Handler
Find where LoC is changed and add:

```csharp
private async Task OnLevelOfCompletionChanged(string newLoC)
{
    var previousLoC = task.LevelOfCompletion;
    task.LevelOfCompletion = newLoC;
    
    // Trigger ATTEND SLA when LoC changes to "On Site"
    if (newLoC == "On Site" && previousLoC != "On Site" && task.Id != 0 && !task.AttendActualTime.HasValue)
    {
        var success = await SLAService.RecordAttendEvent(task.Id);
        
        if (success)
        {
            // Reload task
            using var context = DbFactory.CreateDbContext();
            task = await context.WorkOrders
                .Include(w => w.AssignedUser)
                .FirstOrDefaultAsync(w => w.Id == task.Id) ?? task;
            
            NotificationService.ShowSuccess("Attend SLA recorded!");
        }
    }
    
    StateHasChanged();
}
```

If you have a dropdown for LoC, update it:

```razor
<select @bind="task.LevelOfCompletion" @bind:after="() => OnLevelOfCompletionChanged(task.LevelOfCompletion)" class="form-select form-select-sm">
    <option value="Assigned">Assigned</option>
    <option value="On Site">On Site</option>
    <option value="In Progress">In Progress</option>
    <option value="Completed">Completed</option>
</select>
```

### 9. Update HandleMarkCompleted() Method
Find or create the completion handler:

```csharp
private async Task HandleMarkCompleted()
{
    task.Status = "Completed";
    
    // Trigger RESOLVE SLA
    if (task.Id != 0 && !task.ResolveActualTime.HasValue)
    {
        var success = await SLAService.RecordResolveEvent(task.Id);
        
        if (success)
        {
            NotificationService.ShowSuccess("Work order completed! Resolve SLA recorded.");
        }
    }
    
    await HandleSave(false);
}
```

### 10. Update DisposeAsync()
Add timer disposal:

```csharp
public async ValueTask DisposeAsync()
{
    // Dispose SLA timer
    _slaTimer?.Dispose();
    
    // ... existing disposal code ...
    
    if (editContext != null)
    {
        editContext.OnFieldChanged -= OnFieldChanged;
    }
    
    if (resizerModule != null)
    {
        try
        {
            await resizerModule.DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
            // Ignore disconnection errors during disposal
        }
    }
    
    objRef?.Dispose();
    objRef = null;
}
```

### 11. Add Priority Change Handler (Optional)
If priority can be changed after creation:

```csharp
private async Task OnPriorityChanged(string newPriority)
{
    task.Priority = newPriority;
    
    // Reload SLA config
    if (!string.IsNullOrEmpty(newPriority))
    {
        currentSLAConfig = await SLAService.GetSLAConfig(newPriority);
    }
    else
    {
        currentSLAConfig = null;
    }
    
    StateHasChanged();
}
```

---

## Complete Integration Checklist

- [ ] Add `@inject BlazorApp1.Services.SLAService SLAService`
- [ ] Add `<SLASidebar>` component to layout
- [ ] Add `currentSLAConfig` and `_slaTimer` variables
- [ ] Update `OnInitializedAsync()` with timer and config loading
- [ ] Update `SelectAssignee()` to initialize SLA
- [ ] Add "Accept" button for resources
- [ ] Add `HandleAccept()` method
- [ ] Update LoC change handler for ATTEND event
- [ ] Update completion handler for RESOLVE event
- [ ] Update `DisposeAsync()` to dispose timer
- [ ] Test with P1 priority work order

---

## Minimal Integration (Just Display)

If you only want to display SLA info without event handling:

```razor
<!-- Add to layout -->
<SLASidebar WorkOrder="@task" SLAConfig="@currentSLAConfig" />
```

```csharp
// Add to @code
private SLAPriorityConfig? currentSLAConfig;
private System.Threading.Timer? _slaTimer;

// Add to OnInitializedAsync()
_slaTimer = new System.Threading.Timer(async _ => await InvokeAsync(StateHasChanged), null, 1000, 1000);
if (!string.IsNullOrEmpty(task.Priority))
{
    currentSLAConfig = await SLAService.GetSLAConfig(task.Priority);
}

// Add to DisposeAsync()
_slaTimer?.Dispose();
```

This will show the SLA sidebar with live timers, but won't trigger SLA events automatically.

---

## Testing After Integration

1. Run application
2. Create work order with Priority = "P1"
3. Assign resource
4. Verify SLA sidebar appears on right
5. Verify timers are counting down
6. Click "Accept" button
7. Change LoC to "On Site"
8. Mark as "Completed"
9. Check database for SLA fields populated

---

**Ready to integrate! Copy the snippets above into your TaskDetail.razor file.**
