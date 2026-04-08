# LoC (Location of Work) SLA Fix Implementation

## Overview
This document describes the implementation of the LoC behavior fix to ensure SLA triggers correctly and ONLY once per stage, as specified in Error-prior.md.

## Changes Made

### 1. Database Schema Changes

#### Added Fields to WorkOrder Model
- `AttendActualTime` (DateTime, nullable) - Triggered when LoC = "On Site"
- `RespondActualTime` (DateTime, nullable) - For future response SLA tracking
- `ResolveActualTime` (DateTime, nullable) - For future resolution SLA tracking

#### Migration Script
- Created: `BlazorApp1/migration_add_sla_actual_times.sql`
- Adds the three new nullable DateTime columns to `work_orders` table
- Includes index on `AttendActualTime` for performance
- Safe to run multiple times (checks if columns exist)

### 2. Standardized LoC Values

#### Fixed LoC Dropdown Values
The system now ONLY uses these standardized values:
- **Assigned** (0% - Initial state)
- **In Route** (25% - Resource traveling to site)
- **On Site** (50% - Resource arrived, triggers Attend SLA)
- **Work Started** (75% - Work in progress)
- **Work Completed** (100% - Work finished)

#### Implementation Locations
1. **Resource View** (`TaskDetail.razor` line ~548)
   - Dropdown with fixed values
   - Bound to `@bind:after="OnLocChanged"` for immediate trigger

2. **Admin View** (`TaskDetail.razor` line ~370)
   - Same standardized dropdown
   - Admins can also update LoC

3. **New Work Order Initialization**
   - Default LoC: "Assigned"
   - Changed from "New Work Order" to standardized value

### 3. SLA Trigger Logic

#### OnLocChanged Method
```csharp
private void OnLocChanged()
{
    // Trigger Attend SLA ONLY when LoC changes to "On Site" AND AttendActualTime is NULL
    if (task.LevelOfCompletion == "On Site" && task.AttendActualTime == null)
    {
        task.AttendActualTime = DateTime.UtcNow;
        hasUnsavedChanges = true;
    }
    // STEP 4: Prevent multiple triggers - if AttendActualTime is already set, do nothing
}
```

#### Key Features
- **Idempotent**: Only triggers once per work order
- **Event-Driven**: Triggers on LoC change, not on every save
- **Protected**: Checks if `AttendActualTime` is NULL before setting

### 4. Save Logic Updates

#### Resource Save Flow
When resources update LoC:
```csharp
if (isResource)
{
    existing.LevelOfCompletion = task.LevelOfCompletion;
    existing.Status = task.Status;
    existing.RespondDate = task.RespondDate;
    existing.AttendDate = task.AttendDate;
    existing.FinishedDate = task.FinishedDate;
    existing.AttendActualTime = task.AttendActualTime;  // NEW
}
```

#### Event Logging
When AttendActualTime is set, a new event is logged:
```csharp
if (task.LevelOfCompletion == "On Site" && task.AttendActualTime.HasValue && existing.AttendActualTime == null)
{
    context.WorkOrderEvents.Add(new WorkOrderEvent {
        WorkOrderId = task.Id,
        EventType = "SLA Event",
        Description = $"Attend SLA triggered: Resource arrived on site at {task.AttendActualTime.Value.ToLocalTime():yyyy-MM-dd h:mm:ss tt}",
        CreatedDate = DateTime.UtcNow
    });
}
```

### 5. GetLocValue Function Update

Updated to handle standardized LoC values:
```csharp
private int GetLocValue(string? loc)
{
    return loc switch
    {
        "Assigned" => 0,
        "In Route" => 25,
        "On Site" => 50,
        "Work Started" => 75,
        "Work Completed" => 100,
        // Legacy support
        "New Work Order" => 0,
        "Completed" => 100,
        _ => TryExtractPercentage(loc)
    };
}
```

## Important Rules

### DO NOT
- ❌ Link resolution SLA to "Work Completed" LoC
- ❌ Allow free text input for LoC
- ❌ Trigger SLA on every save/update
- ❌ Overwrite existing AttendActualTime
- ❌ Drop or reseed database tables

### DO
- ✅ Use ONLY the 5 standardized LoC values
- ✅ Trigger Attend SLA ONLY when LoC = "On Site"
- ✅ Check if AttendActualTime is NULL before setting
- ✅ Keep existing database intact
- ✅ Handle resolution SLA via WorkOrder.Status = "Completed"

## Testing Checklist

### Test Case 1: First-Time Attend Trigger
1. Create or assign a work order
2. Login as Resource
3. Change LoC: Assigned → In Route → On Site
4. **Expected**: AttendActualTime is set to current time
5. **Expected**: Event logged: "Attend SLA triggered..."
6. Save the work order

### Test Case 2: Prevent Duplicate Triggers
1. Open work order from Test Case 1
2. Change LoC: On Site → Work Started → On Site (back)
3. **Expected**: AttendActualTime remains unchanged
4. **Expected**: No duplicate event logged

### Test Case 3: Admin Can Update LoC
1. Login as Admin
2. Open any work order
3. Change LoC using dropdown
4. **Expected**: LoC updates successfully
5. **Expected**: No errors or free text allowed

### Test Case 4: New Work Order Default
1. Create new work order
2. **Expected**: LoC defaults to "Assigned"
3. **Expected**: AttendActualTime is NULL

### Test Case 5: Status Mapping
1. Set LoC to "Assigned" (0%)
2. **Expected**: Status = "New"
3. Set LoC to "Work Started" (75%)
4. **Expected**: Status = "In Progress"
5. Set LoC to "Work Completed" (100%)
6. **Expected**: Status = "Completed"

## Database Migration Instructions

### Option 1: Run SQL Script Directly
```sql
-- Execute in SQL Server Management Studio or Azure Data Studio
-- File: BlazorApp1/migration_add_sla_actual_times.sql
```

### Option 2: Entity Framework Migration (if using EF migrations)
```bash
# From BlazorApp1 directory
dotnet ef migrations add AddSlaActualTimes
dotnet ef database update
```

## Future Enhancements

### Respond SLA Trigger
- Could be triggered when LoC = "In Route" or when resource first accepts
- Use `RespondActualTime` field

### Resolve SLA Trigger
- Should be triggered when WorkOrder.Status = "Completed"
- Use `ResolveActualTime` field
- NOT linked to LoC = "Work Completed"

## Files Modified

1. `BlazorApp1/Models/WorkOrder.cs`
   - Added 3 new nullable DateTime fields

2. `BlazorApp1/Components/Pages/TaskDetail.razor`
   - Standardized LoC dropdown (Resource view)
   - Standardized LoC dropdown (Admin view)
   - Added `OnLocChanged()` method
   - Updated `HandleSave()` to save AttendActualTime
   - Updated event logging for Attend SLA
   - Updated `GetLocValue()` for standardized values
   - Changed default LoC to "Assigned"

3. `BlazorApp1/migration_add_sla_actual_times.sql` (NEW)
   - Database migration script

4. `LOC_SLA_FIX_IMPLEMENTATION.md` (NEW)
   - This documentation file

## Rollback Plan

If issues occur:
1. The new fields are nullable, so they won't break existing functionality
2. Legacy LoC values are still supported in `GetLocValue()`
3. To rollback database changes:
```sql
ALTER TABLE dbo.work_orders DROP COLUMN AttendActualTime;
ALTER TABLE dbo.work_orders DROP COLUMN RespondActualTime;
ALTER TABLE dbo.work_orders DROP COLUMN ResolveActualTime;
```

## Summary

The LoC behavior has been standardized to use 5 fixed values, and the Attend SLA trigger now fires ONLY when a resource changes LoC to "On Site" for the first time. The system is idempotent and event-driven, preventing duplicate triggers and ensuring accurate SLA tracking.
