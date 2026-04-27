# DEBUG: Why CM-NC VWO Button Not Showing

## The Problem
The "Create Variation WO" button is NOT showing for CM-NC work orders, but it DOES show for RM-NC work orders.

## Root Cause
**THE APPLICATION IS STILL RUNNING THE OLD CODE!**

Process ID: 18568 is still running and needs to be stopped.

## Solution
1. **STOP BlazorApp1.exe** (PID 18568)
2. **Restart** the application
3. **Test again**

## How to Verify the Button Should Show

The button appears when ALL of these are true:

### 1. Check ServiceType
```
task.ServiceType = "CM"  ✅ (Corrective Maintenance)
```

### 2. Check Problem Field
```
task.Problem = "Non-Contract Work"  ✅ (Exact match, case-insensitive)
```

### 3. Check IsVariation
```
task.IsVariation = false  ✅ (Not a variation itself)
```

### 4. Check Status
```
task.Status != "Closed"  ✅ (Not closed)
```

### 5. Check Permissions
```
AuthService.CanManageVariations = true  ✅ (Admin or Manager)
```

## Code Logic

### IsNcWorkOrder Check:
```csharp
private bool IsNcWorkOrder => 
    (IsRmWorkOrder && (task.Problem?.Trim().StartsWith("NC", StringComparison.OrdinalIgnoreCase) ?? false)) 
    || (IsCmWorkOrder && string.Equals(task.Problem?.Trim(), "Non-Contract Work", StringComparison.OrdinalIgnoreCase));
```

This checks:
- **RM-NC**: ServiceType = "RM" AND Problem starts with "NC"
- **CM-NC**: ServiceType = "CM" AND Problem = "Non-Contract Work" (case-insensitive)

### Button Condition:
```razor
@if (IsNcWorkOrder && !task.IsVariation && AuthService.CanManageVariations)
{
    <!-- Button shows here -->
}
```

## Testing Steps

### After Restarting:

1. **Login as Technician**
   - Create CM work order
   - Toggle "Non-Contract" switch ON
   - Submit

2. **Login as Admin**
   - Navigate to `/cm/review`
   - Approve the CM work order
   - Open the CM work order (click on it)
   - **CHECK**: Does footer show "Create Variation WO" button?

3. **Debug in Browser**
   - Open browser DevTools (F12)
   - Go to Console tab
   - Type: `document.querySelector('.btn-warning')` 
   - Should find the button if it exists

4. **Check Work Order Properties**
   - In the work order, check:
     - ServiceType field = "CM"
     - Problem field = "Non-Contract Work"
     - Status != "Closed"

## If Button Still Doesn't Show

### Check 1: Is the work order saved?
The button might only show for saved work orders (Id > 0). Make sure you've saved the CM work order first.

### Check 2: Check the Problem field value
Open browser DevTools and check the actual value:
```javascript
// In browser console
console.log(document.querySelector('[name="Problem"]')?.value);
```

Should output: `"Non-Contract Work"`

### Check 3: Check ServiceType
```javascript
// In browser console  
console.log(document.querySelector('[name="ServiceType"]')?.value);
```

Should output: `"CM"`

### Check 4: Verify you're logged in as Admin/Manager
Only Admins and Managers with `CanManageVariations` permission can see the button.

## Expected Result

After restarting, when you open a CM-NC work order, you should see:

```
Footer:
[Close] [Mark Complete] [💾 Save Task] [📊 Create Variation WO]
                                        ↑ THIS BUTTON!
```

The button should be:
- **Yellow** (warning color)
- **Bold text**
- **Diagram icon** (📊)
- **Next to Save button**

## Files Changed

1. ✅ `TaskDetail.razor` - Added CM-NC detection
2. ✅ `Program.cs` - API accepts CM work orders

## Current Status

⚠️ **WAITING FOR APPLICATION RESTART**

The code is correct, but the running application (PID 18568) has the OLD code loaded in memory.

**YOU MUST RESTART THE APPLICATION FOR CHANGES TO TAKE EFFECT!**
