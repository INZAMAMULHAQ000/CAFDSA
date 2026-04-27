# CM to VWO Integration - COMPLETE ✅

## Overview
Added the ability for admins to create **Variation Work Orders (VWO)** from **Non-Contract (NC) Corrective Maintenance** work orders, following the same style and flow as the RM-VWO process.

## New Feature: CM-NC → VWO Flow

### Workflow:
1. **Technician** raises a CM complaint → marks it as **NC (Non-Contract)**
2. **Admin** reviews the CM complaint in `/cm/manage`
3. If it's **NC type** → Admin sees **"Create Variation WO"** button (same style as RM-VWO)
4. Admin clicks button → Creates VWO linked to the CM work order
5. VWO opens in new window for admin to fill in quote details, job status, etc.

## Changes Made

### File Modified: `BlazorApp1/Components/Pages/CorrectiveMaintenanceManage.razor`

#### 1. **Added "Work Type" Column**
- Shows **NC badge** (warning yellow) for Non-Contract work
- Shows **Contract badge** (green) for regular contract work

#### 2. **Added VWO Button Logic**
- For **NC work orders** in "Approved" status:
  - If **no VWO exists**: Shows **"Create Variation WO"** button (yellow, same style as RM-VWO)
  - If **VWO exists**: Shows **"View VWO (count)"** button to open existing VWOs

#### 3. **Added VWO Tracking**
- `variationWorkOrders` dictionary tracks VWOs by parent CM work order ID
- Loads VWOs on page initialization
- Updates after creating new VWO

#### 4. **New Methods**

##### `LoadVariationWorkOrders()`
```csharp
// Loads all VWOs linked to NC CM work orders
// Groups them by parent work order ID for easy lookup
```

##### `CreateVariationWorkOrder(WorkOrder parentWo)`
```csharp
// Creates a new VWO linked to the CM parent work order
// Sets ServiceType = "CM-VWO" to distinguish from RM-VWO
// Copies location, asset, priority from parent CM
// Opens VWO in new window for admin to complete
```

##### `ViewVariationWorkOrders(WorkOrder parentWo)`
```csharp
// Opens the first VWO linked to the parent CM work order
// (Can be extended to show modal if multiple VWOs exist)
```

## UI Changes

### Before:
```
| Task Number | Raised By | Asset | Priority | Assigned To | SLA Status | Actions |
|-------------|-----------|-------|----------|-------------|------------|---------|
| CM-12345    | John Doe  | AC-01 | P2       | Not assigned| N/A        | [Assign]|
```

### After:
```
| Task Number | Raised By | Asset | Work Type | Priority | Assigned To | SLA Status | Actions                    |
|-------------|-----------|-------|-----------|----------|-------------|------------|----------------------------|
| CM-12345    | John Doe  | AC-01 | [NC]      | P2       | Not assigned| N/A        | [Assign]                   |
|             |           |       |           |          |             |            | [Create Variation WO]      |
```

### After VWO Created:
```
| Task Number | Raised By | Asset | Work Type | Priority | Assigned To | SLA Status | Actions                    |
|-------------|-----------|-------|-----------|----------|-------------|------------|----------------------------|
| CM-12345    | John Doe  | AC-01 | [NC]      | P2       | Not assigned| N/A        | [Assign]                   |
|             |           |       |           |          |             |            | [View VWO (1)]             |
```

## Button Styling

### "Create Variation WO" Button:
```html
<button class="btn btn-sm btn-warning text-dark">
    <i class="bi bi-diagram-2-fill me-1"></i>Create Variation WO
</button>
```
- **Yellow background** (warning color) - same as RM-VWO
- **Dark text** for contrast
- **Diagram icon** - same as RM-VWO
- **Small size** - fits in table actions column

### "View VWO" Button:
```html
<button class="btn btn-sm btn-outline-warning">
    <i class="bi bi-diagram-2-fill me-1"></i>View VWO (1)
</button>
```
- **Outline style** to differentiate from "Create"
- Shows **count** of VWOs in parentheses

## VWO Properties

When a VWO is created from CM-NC:

| Property | Value | Notes |
|----------|-------|-------|
| `ServiceType` | `"CM-VWO"` | Distinguishes from RM-VWO |
| `IsVariation` | `true` | Marks as variation work order |
| `ParentWorkOrderId` | CM work order ID | Links to parent CM |
| `QuoteStatus` | `"Pending"` | Initial quote status |
| `JobStatus` | `"Pending"` | Initial job status |
| `Description` | `"Variation work for CM {TaskNumber}: {Description}"` | Auto-generated |
| `Problem` | `"Variation Work Order"` | Standard VWO problem type |

## Permissions

- Only **Admins** and **Managers** with `CanManageVariations` permission can:
  - See the "Create Variation WO" button
  - Create VWOs from CM-NC work orders
  - View existing VWOs

## Testing Instructions

1. **Stop the running application** (close BlazorApp1.exe process 39828)
2. **Restart**: `cd BlazorApp1 && dotnet run`
3. **Test as Technician**:
   - Login as technician
   - Create CM work order
   - Mark as **Non-Contract** (toggle switch)
   - Submit
4. **Test as Admin**:
   - Login as admin
   - Navigate to `/cm/manage`
   - Find the NC CM work order in "Approved" tab
   - Verify **NC badge** is shown in "Work Type" column
   - Click **"Create Variation WO"** button
   - VWO should open in new window
   - Fill in quote details, job status, etc.
   - Save VWO
5. **Verify VWO Link**:
   - Return to `/cm/manage`
   - Button should now show **"View VWO (1)"**
   - Click to open the VWO

## Integration with Existing VWO System

This CM-VWO integration follows the **exact same pattern** as RM-VWO:
- ✅ Same button styling (yellow warning button)
- ✅ Same icon (`bi-diagram-2-fill`)
- ✅ Same VWO creation logic
- ✅ Same parent-child relationship
- ✅ Same permissions (`CanManageVariations`)
- ✅ Opens in new window (same as RM-VWO)

The only difference is `ServiceType = "CM-VWO"` to distinguish the source.

## Status: ✅ COMPLETE

All changes implemented and ready for testing once the application is restarted.
