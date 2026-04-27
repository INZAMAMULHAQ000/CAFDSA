# CM Variation Work Order Workflow Fix

## Problem Statement
When a Corrective Maintenance (CM) work order is raised with Non-Contract (NC) flag, the variation work order workflow was not executing the same way as Reactive Maintenance (RM) work orders.

### Issues Identified:
1. **CM Manage Page**: Was creating variation work orders manually without using the standardized API endpoint
2. **Inconsistent Workflow**: CM variations were not following the same quote approval, verification, and billing workflow as RM variations
3. **Different Implementation**: CM was bypassing the audit logging and validation logic present in the API

## Root Cause
The `CorrectiveMaintenanceManage.razor` page had a custom `CreateVariationWorkOrder` method that directly created variation work orders in the database, instead of using the centralized API endpoint `/api/workorders/{parentId}/create-variation`.

## Solution Implemented

### 1. Updated CorrectiveMaintenanceManage.razor
**Changed**: The `CreateVariationWorkOrder` method now uses the same API endpoint as RM work orders.

**Before**:
```csharp
// Created VWO directly in database
var vwo = new WorkOrder { ... };
context.WorkOrders.Add(vwo);
await context.SaveChangesAsync();
```

**After**:
```csharp
// Uses standardized API endpoint
var response = await client.PostAsJsonAsync(
    $"/api/workorders/{parentWo.Id}/create-variation?userId={userId}",
    new VariationWorkOrderCreateDto());
```

### 2. Added NavigationManager Injection
Added `@inject NavigationManager NavManager` to properly construct the base URI for HTTP requests.

### 3. Consistent Window Opening
Now opens variation work orders in a new window with the same features as RM:
```csharp
var windowFeatures = "width=1200,height=900,menubar=no,toolbar=no,location=no,status=no,resizable=yes,scrollbars=yes";
await JS.InvokeVoidAsync("window.open", $"/workorders/{newId}", $"Variation_{newId}", windowFeatures);
```

## Workflow Verification

### RM Work Order (Already Working)
1. RM WO created with NC issue
2. Admin saves the work order
3. "Create Variation WO" button appears in bottom action bar
4. Clicking button calls API endpoint
5. VWO created with proper workflow (Quote → Approval → Assignment → Execution → Verification → Billing)
6. VWO opens in new window

### CM Work Order (Now Fixed)
1. Technician raises CM WO with "Non-Contract" toggle enabled
2. Admin reviews and approves CM WO
3. In CM Manage page, "Create Variation WO" button appears for NC work orders
4. Clicking button now calls the SAME API endpoint as RM
5. VWO created with SAME workflow as RM variations
6. VWO opens in new window with same features

### TaskDetail.razor (Already Supports Both)
The `TaskDetail.razor` page already had the correct logic to show the "Create Variation WO" button for both RM and CM work orders:

```csharp
private bool IsNcWorkOrder => 
    (IsRmWorkOrder && (task.Problem?.Trim().StartsWith("NC", StringComparison.OrdinalIgnoreCase) ?? false)) 
    || (IsCmWorkOrder && string.Equals(task.Problem?.Trim(), "Non-Contract Work", StringComparison.OrdinalIgnoreCase));
```

This means when a CM work order with `Problem = "Non-Contract Work"` is opened in TaskDetail, the variation button will automatically appear.

## Benefits of This Fix

### 1. Consistency
- Both RM and CM now use the exact same variation creation logic
- Same API endpoint, same validation, same audit logging

### 2. Proper Workflow Enforcement
- Quote approval required before execution
- Verification stage before billing
- Audit trail for all changes
- Permission checks enforced

### 3. Edge Case Handling
- Prevents variation-of-variation
- Blocks variation on closed work orders
- Warns about duplicate variations (5+ warning)
- Validates parent work order type

### 4. Maintainability
- Single source of truth for variation creation
- Changes to variation logic automatically apply to both RM and CM
- Easier to debug and test

## Testing Checklist

### Test Scenario 1: CM with NC Flag
- [ ] Create CM work order with "Non-Contract" toggle enabled
- [ ] Verify `Problem` field is set to "Non-Contract Work"
- [ ] Admin approves the CM
- [ ] Open CM in TaskDetail.razor
- [ ] Verify "Create Variation WO" button appears in bottom action bar
- [ ] Click button and verify VWO is created
- [ ] Verify VWO opens in new window
- [ ] Verify VWO has proper workflow (Quote status, etc.)

### Test Scenario 2: CM Manage Page
- [ ] Navigate to `/cm/manage`
- [ ] Find approved NC CM work order
- [ ] Verify "Create Variation WO" button appears
- [ ] Click button
- [ ] Verify success notification
- [ ] Verify VWO opens in new window
- [ ] Verify button changes to "View VWO (1)"

### Test Scenario 3: Variation Workflow
- [ ] Open created VWO
- [ ] Verify it's labeled as variation
- [ ] Add quote details
- [ ] Approve quote
- [ ] Assign technician
- [ ] Complete job
- [ ] Verify moves to "Pending Verification"
- [ ] Admin verifies completion
- [ ] Add billing details
- [ ] Close VWO
- [ ] Verify parent CM can now be closed

### Test Scenario 4: Edge Cases
- [ ] Try to create variation on closed CM (should fail)
- [ ] Try to create variation on variation (should fail)
- [ ] Create 5+ variations on same parent (should warn)
- [ ] Try to create variation without Admin/Manager role (should fail)

## Files Modified

1. **BlazorApp1/Components/Pages/CorrectiveMaintenanceManage.razor**
   - Updated `CreateVariationWorkOrder` method to use API endpoint
   - Added `NavigationManager` injection
   - Improved error handling and notifications

## Files Already Correct (No Changes Needed)

1. **BlazorApp1/Components/Pages/TaskDetail.razor**
   - Already has correct `IsNcWorkOrder` logic for both RM and CM
   - Already shows "Create Variation WO" button for NC work orders
   - Already uses API endpoint for variation creation

2. **BlazorApp1/Services/CorrectiveMaintenanceService.cs**
   - Already sets `Problem = "Non-Contract Work"` correctly
   - No changes needed

3. **BlazorApp1/Program.cs**
   - API endpoint already supports both RM and CM
   - Validation logic already correct

## Conclusion

The fix ensures that CM work orders follow the EXACT SAME variation workflow as RM work orders. The variation button now appears automatically when:
- RM work order has Problem starting with "NC"
- CM work order has Problem = "Non-Contract Work"

Both paths use the same API endpoint, ensuring consistent behavior, proper validation, audit logging, and workflow enforcement.

**Status**: ✅ FIXED
**Testing**: Ready for verification
**Impact**: High - Ensures financial governance and workflow consistency
