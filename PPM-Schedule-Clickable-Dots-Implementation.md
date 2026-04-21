# PPM Year Schedule - Clickable Dots Implementation

## Overview
Implemented clickable dots in the PPM Year Schedule matrix that open the corresponding Work Order in a new window.

## Changes Made

### 1. Model Enhancement (`BlazorApp1/Models/WeekCellDto.cs`)
Added two new properties to track work order information:
- `WorkOrderId` (int?) - Stores the work order ID if one exists for this scheduled date
- `WorkOrderNumber` (string?) - Stores the work order number for display purposes

### 2. Service Enhancement (`BlazorApp1/Services/PpmScheduleMatrixService.cs`)
Updated `GenerateYearMatrixAsync` method to:
- Fetch all PPM work orders for the fiscal year period
- Link work orders to schedule cells based on:
  - Asset ID match
  - Scheduled date match (comparing dates only)
- Populate `WorkOrderId` and `WorkOrderNumber` in cells that have associated work orders

### 3. UI Enhancement (`BlazorApp1/Components/Pages/PpmYearMatrix.razor`)

#### HTML Changes:
- Updated cell rendering to check if a work order exists
- Made dots clickable when `WorkOrderId` is present
- Added work order information to the tooltip
- Added click handler with `@onclick:stopPropagation` to prevent event bubbling

#### CSS Changes:
Added new styles for clickable cells:
- `.cell-clickable` - Cursor pointer and positioning
- Hover effects with scale transformation (1.3x)
- Pulse animation effect on hover using pseudo-element
- Active state with reduced scale (1.15x)
- Enhanced shadow on hover for better visual feedback

#### C# Code:
Added `OpenWorkOrder` method:
```csharp
private async Task OpenWorkOrder(int workOrderId)
{
    try
    {
        var url = $"/task/edit/{workOrderId}";
        await JS.InvokeVoidAsync("open", url, "_blank", "width=1400,height=900,resizable=yes,scrollbars=yes");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Failed to open work order: {ex.Message}");
    }
}
```

## User Experience

### Visual Feedback:
1. **Normal State**: Dots appear as before (green/yellow/red based on status)
2. **Hover State**: 
   - Clickable dots scale up to 1.3x
   - Enhanced shadow appears
   - Subtle pulse animation
   - Cursor changes to pointer
3. **Click State**: Brief scale down to 1.15x for tactile feedback
4. **Tooltip**: Shows work order number when hovering over clickable dots

### Behavior:
- Clicking a dot opens the work order in a new browser window
- Window size: 1400x900 pixels
- Window is resizable and has scrollbars
- Non-clickable dots (no work order generated yet) remain static

## Technical Details

### Work Order Linking Logic:
Work orders are linked to schedule cells when:
1. `ServType = "PPM"` (identifies PPM-generated work orders)
2. `AssetId` matches the PPM plan's asset
3. `ScheduledDate` matches the cell's date (date comparison only, ignoring time)

### Performance Considerations:
- Work orders are fetched once per matrix load
- Efficient LINQ query with projection to minimize data transfer
- Only necessary fields are selected: Id, TaskNumber, AssetId, ScheduledDate

## Future Enhancements (Optional)
1. Add visual indicator (icon) on dots that have work orders
2. Show work order status in tooltip
3. Add context menu with options (View, Edit, Delete)
4. Implement inline preview on hover
5. Add keyboard navigation support

## Testing Checklist
- [ ] Verify dots are clickable only when work orders exist
- [ ] Confirm work orders open in new window with correct dimensions
- [ ] Test hover effects and animations
- [ ] Verify tooltip shows work order information
- [ ] Test with different screen sizes
- [ ] Verify no impact on non-clickable dots
- [ ] Test with multiple work orders on same asset
- [ ] Verify fiscal year filtering works correctly

## Troubleshooting

### Dots are not clickable
1. **Check if work orders exist**: Open browser console (F12) and look for debug messages:
   - "PPM Matrix Service: Found X PPM work orders..."
   - "PPM Matrix loaded: X rows, Y cells, Z cells with work orders"

2. **Verify work orders are generated**: 
   - Work orders must have `ServType = "PPM"` or `ServiceType = "PPM"`
   - Work orders must have a `ScheduledDate` set
   - The `ScheduledDate` must fall within the fiscal year being displayed
   - The `AssetId` must match the PPM plan's asset

3. **Check work order generation**:
   - Navigate to PPM management page
   - Select PPM plans
   - Click "Generate Work Orders" button
   - Verify work orders are created with correct scheduled dates

4. **Visual indicators**:
   - Clickable dots show a small document icon
   - Hover over dots to see if work order number appears in tooltip
   - Clickable dots have a pointer cursor on hover

### Work orders exist but dots still not clickable
1. **Date matching issue**: 
   - Work order `ScheduledDate` must match the cell's date (date only, time ignored)
   - Check console logs for date format mismatches

2. **Asset ID mismatch**:
   - Verify the work order's `AssetId` matches the PPM plan's `AssetId`

3. **Service Type mismatch**:
   - Ensure work orders have `ServType = "PPM"` (check database)

### How to generate test work orders
1. Go to PPM management page (`/ppms`)
2. Select one or more PPM plans
3. Click "Generate Work Orders" button
4. Configure generation settings (schedule time, SLA hours)
5. Click "Generate" to create work orders
6. Refresh the PPM Year Matrix page
7. Dots with generated work orders should now be clickable

## Files Modified
1. `BlazorApp1/Models/WeekCellDto.cs`
2. `BlazorApp1/Services/PpmScheduleMatrixService.cs`
3. `BlazorApp1/Components/Pages/PpmYearMatrix.razor`

## Dependencies
- Existing `WorkOrder` model
- Existing `PpmPlan` model
- JavaScript interop for window.open
- Bootstrap Icons (already in use)
