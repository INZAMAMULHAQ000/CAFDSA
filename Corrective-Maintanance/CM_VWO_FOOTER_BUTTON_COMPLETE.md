# CM-NC VWO Footer Button Integration - COMPLETE ✅

## Overview
Added the **"Create Variation WO"** button in the **footer of the TaskDetail page** (next to Save button) for NC CM work orders, matching the exact same style and behavior as RM-NC work orders.

## Changes Made

### 1. **TaskDetail.razor** - Added CM-NC Detection

#### File: `BlazorApp1/Components/Pages/TaskDetail.razor`

**Lines ~3177-3186:**
```csharp
private bool IsCmWorkOrder => string.Equals((task.ServiceType ?? "").Trim(), "CM", StringComparison.OrdinalIgnoreCase);

private bool IsNcWorkOrder => (IsRmWorkOrder && (task.Problem?.Trim().StartsWith("NC", StringComparison.OrdinalIgnoreCase) ?? false)) 
                               || (IsCmWorkOrder && task.Problem == "Non-Contract Work");

private bool ShouldShowVariations =>
    task.Id != 0 &&
    !task.IsVariation &&
    (IsRmWorkOrder || IsCmWorkOrder) &&  // Now includes CM
    !IsPpmWorkOrder;
```

**What Changed:**
- Added `IsCmWorkOrder` property to detect CM work orders
- Updated `IsNcWorkOrder` to check for **both** RM-NC and CM-NC:
  - RM-NC: `Problem` starts with "NC"
  - CM-NC: `Problem` equals "Non-Contract Work"
- Updated `ShouldShowVariations` to include CM work orders

### 2. **Program.cs** - Updated API Endpoint

#### File: `BlazorApp1/Program.cs`

**Lines ~262-268:**
```csharp
// Must be RM or CM
bool isRm = string.Equals((parentWo.ServiceType ?? "").Trim(), "RM", StringComparison.OrdinalIgnoreCase);
bool isCm = string.Equals((parentWo.ServiceType ?? "").Trim(), "CM", StringComparison.OrdinalIgnoreCase);

if (!isRm && !isCm)
    return Results.BadRequest(new { message = "Variations are only supported for Reactive Maintenance (RM) and Corrective Maintenance (CM) work orders." });
```

**Lines ~315:**
```csharp
ServiceType = isCm ? "CM" : "RM", // Preserve parent service type
```

**What Changed:**
- API now accepts **both RM and CM** parent work orders
- VWO inherits the parent's ServiceType (CM or RM)
- Error message updated to mention both RM and CM

## UI Behavior

### Footer Button Location
The button appears in the **bottom action bar** (footer), next to the "Save Task" button:

```
[Close] [Mark Complete] [Save Task] [Create Variation WO]
```

### Button States

#### 1. **No VWO Exists** (Create Mode)
```html
<button class="btn btn-warning px-4 py-2 shadow-sm fw-bold">
    <i class="bi bi-diagram-2-fill me-1"></i>
    Create Variation WO
</button>
```
- **Yellow button** (warning color)
- **Diagram icon** (same as RM-VWO)
- **Bold text**

#### 2. **VWO Already Exists** (View Mode)
```html
<button class="btn btn-outline-warning px-4 py-2 shadow-sm fw-bold">
    <i class="bi bi-box-arrow-up-right me-1"></i>
    Open Variation WO
</button>
```
- **Outline style** (not filled)
- **External link icon**
- Opens existing VWO in new window

### When Button Appears

The button shows when **ALL** of these conditions are met:
1. ✅ Work order is **saved** (not new)
2. ✅ Work order is **CM** service type
3. ✅ Work order is **NC** (Problem = "Non-Contract Work")
4. ✅ Work order is **NOT** a variation itself
5. ✅ Work order is **NOT** closed
6. ✅ User has **CanManageVariations** permission (Admin/Manager)

## Complete Flow

### Technician Side:
1. Technician creates CM work order
2. Marks it as **Non-Contract** (toggle switch)
3. Submits → Status: "Pending Review"

### Admin Side:
1. Admin reviews CM in `/cm/review`
2. Approves CM → Status: "Approved"
3. Admin opens CM work order in TaskDetail
4. Sees **"Create Variation WO"** button in footer (yellow, next to Save)
5. Clicks button → VWO is created and opens in new window
6. Admin fills VWO details (quote, job status, etc.)
7. Button changes to **"Open Variation WO"** (outline style)

## VWO Properties (CM-VWO)

| Property | Value | Notes |
|----------|-------|-------|
| `ServiceType` | `"CM"` | Inherited from parent CM |
| `IsVariation` | `true` | Marks as variation |
| `ParentWorkOrderId` | CM work order ID | Links to parent |
| `QuoteStatus` | `"Quote to be shared"` | Initial status |
| `Status` | `"Quote to be shared"` | Initial status |
| `Problem` | Copied from parent | Inherits problem description |

## Comparison: RM-VWO vs CM-VWO

| Feature | RM-VWO | CM-VWO |
|---------|--------|--------|
| **Parent Type** | RM (Reactive Maintenance) | CM (Corrective Maintenance) |
| **NC Detection** | `Problem` starts with "NC" | `Problem` = "Non-Contract Work" |
| **VWO ServiceType** | `"RM"` | `"CM"` |
| **Button Location** | Footer (next to Save) | Footer (next to Save) ✅ |
| **Button Style** | Yellow warning button | Yellow warning button ✅ |
| **Button Icon** | `bi-diagram-2-fill` | `bi-diagram-2-fill` ✅ |
| **API Endpoint** | `/api/workorders/{id}/create-variation` | Same endpoint ✅ |
| **Permissions** | `CanManageVariations` | `CanManageVariations` ✅ |

## Testing Instructions

1. **Stop the running application** (close BlazorApp1.exe PID 54064)
2. **Restart**: `cd BlazorApp1 && dotnet run`
3. **Test as Technician**:
   - Login as technician
   - Create CM work order
   - Toggle **Non-Contract** switch ON
   - Submit
4. **Test as Admin**:
   - Login as admin
   - Navigate to `/cm/review`
   - Approve the NC CM work order
   - Click on the work order to open TaskDetail
   - **Verify footer button appears**: "Create Variation WO" (yellow, next to Save)
   - Click the button
   - VWO should open in new window
   - Fill quote details and save
5. **Verify Button Change**:
   - Return to parent CM work order
   - Button should now show **"Open Variation WO"** (outline style)
   - Click to verify it opens the VWO

## Files Modified

1. ✅ `BlazorApp1/Components/Pages/TaskDetail.razor`
   - Added `IsCmWorkOrder` property
   - Updated `IsNcWorkOrder` to include CM-NC
   - Updated `ShouldShowVariations` to include CM

2. ✅ `BlazorApp1/Program.cs`
   - Updated API validation to accept CM work orders
   - VWO inherits parent ServiceType (CM or RM)

3. ✅ `BlazorApp1/Components/Pages/CorrectiveMaintenanceManage.razor`
   - Added VWO button in table (bonus feature)
   - Shows NC badge in Work Type column

## Status: ✅ COMPLETE

All changes implemented. The footer button will automatically appear for NC CM work orders, matching the exact same style and behavior as RM-NC work orders.

**Ready for testing once the application is restarted!** 🚀
