# PPM Frequency Overlap Fix - Implementation Complete

## Summary
Successfully implemented frequency hierarchy logic to prevent overlapping PPM work orders and Excel exports when an asset has multiple PPM plans with different frequencies (1M, 3M, 6M, 12M).

## Problem Fixed
**Before:** When an asset had 4 PPM plans (1M, 3M, 6M, 12M), the system generated overlapping work orders in the same month:
- M1: 1M
- M2: 1M
- M1: 1M, 3M (both in same month - WRONG)
- M2: 1M
- M1: 1M
- M2: 1M, 3M, 6M (all three in same month - WRONG)
- M1: 1M
- M2: 1M
- M1: 1M, 3M (both in same month - WRONG)
- M2: 1M
- M1: 1M
- M2: 1M, 3M, 6M, 12M (all four in same month - WRONG)

**After:** The system now correctly skips lower frequencies when higher frequencies fall in the same month:
- M1: 1M
- M2: 1M
- M1: 3M (skip 1M when 3M falls)
- M2: 1M
- M1: 1M
- M2: 6M (skip 1M and 3M when 6M falls)
- M1: 1M
- M2: 1M
- M1: 3M (skip 1M when 3M falls)
- M2: 1M
- M1: 1M
- M2: 12M (skip 1M, 3M, and 6M when 12M falls)

## Frequency Hierarchy Rules
1. **12M (Annual)**: Highest priority - reserves its month first
2. **6M (Semi-annual)**: Skips months where 12M falls
3. **3M (Quarterly)**: Skips months where 6M or 12M falls
4. **1M (Monthly)**: Skips months where 3M, 6M, or 12M falls

## Files Modified

### 1. PpmWorkOrderService.cs
**Location:** `c:\www\CAFSC-BACK\BlazorApp1\Services\PpmWorkOrderService.cs`

**Changes Made:**
- Added frequency hierarchy grouping (lines 46-53)
- Added reserved months tracking per asset (lines 81-83)
- Added month reservation check before creating work orders (lines 141-148)
- Added month reservation after creating work orders (lines 189-190)
- Added `GetFrequencyPriority()` helper method (lines 303-318)

**Key Logic:**
```csharp
// Group plans by asset and sort by frequency priority
var plansByAsset = ppmPlans
    .GroupBy(p => p.AssetId)
    .ToDictionary(
        g => g.Key,
        g => g.OrderByDescending(p => GetFrequencyPriority(p.FrequencyType)).ToList()
    );

// Track reserved months per asset
var reservedMonthsByAsset = new Dictionary<int, HashSet<string>>();

// Skip if month already reserved by higher priority frequency
string monthKey = $"{currentOccurrence.Year}-{currentOccurrence.Month:00}";
if (reservedMonthsByAsset[plan.AssetId].Contains(monthKey))
{
    currentOccurrence = _ppmService.AdvanceDate(currentOccurrence, plan);
    continue;
}

// Reserve this month for this frequency
reservedMonthsByAsset[plan.AssetId].Add(monthKey);
```

### 2. PpmExportService.cs
**Location:** `c:\www\CAFSC-BACK\BlazorApp1\Services\PpmExportService.cs`

**Changes Made:**
- Added frequency priority sorting in single asset export (line 38)
- Added reserved months tracking in single asset export (lines 68-69)
- Updated `AddPlanSchedule()` to accept reservedMonths parameter (line 181)
- Updated `GenerateRecurringDatesFor12Months()` to skip reserved months (lines 239-272)
- Added frequency priority sorting in bulk export (line 142)
- Added reserved months tracking in bulk export (lines 145-146)
- Added `GetFrequencyPriority()` helper method (lines 321-331)

**Key Logic:**
```csharp
// Sort plans by frequency priority (descending)
var plans = await context.PpmPlans
    .Where(p => p.AssetId == assetId && p.IsActive)
    .OrderByDescending(p => GetFrequencyPriority(p.FrequencyType))
    .ToListAsync();

// Track reserved months
var reservedMonths = new HashSet<string>();

// Skip if month already reserved
string monthKey = $"{currentDate.Year}-{currentDate.Month:00}";
if (!reservedMonths.Contains(monthKey))
{
    dates.Add(currentDate);
    reservedMonths.Add(monthKey); // Reserve this month
    count++;
}
```

## Testing Recommendations

### Test Case 1: Asset with All 4 Frequencies
1. Create an asset with PPM plans for all frequencies (1M, 3M, 6M, 12M)
2. Set all start dates to the same date (e.g., January 1, 2026)
3. Generate work orders for 12 months
4. **Expected Result:**
   - 12 work orders total (not 19)
   - No overlapping work orders in same month
   - 12M appears in month 12
   - 6M appears in months 6 and 12 (skips month 12)
   - 3M appears in months 3, 6, 9, 12 (skips months 6 and 12)
   - 1M appears in remaining months (skips months 3, 6, 9, 12)

### Test Case 2: Excel Export
1. Export the same asset's PPM schedule to Excel
2. **Expected Result:**
   - Each frequency shows only its non-overlapping dates
   - No duplicate dates across frequencies
   - Total dates = 12 (not 19)

### Test Case 3: Bulk Export
1. Export multiple assets with various frequency combinations
2. **Expected Result:**
   - Each asset's schedules follow the hierarchy rules
   - No overlaps within any asset

## Frequency Priority Helper

```csharp
private int GetFrequencyPriority(string frequencyType)
{
    return frequencyType switch
    {
        "12M" => 4,  // Highest priority - annual
        "6M" => 3,   // Semi-annual
        "3M" => 2,   // Quarterly
        "1M" => 1,   // Lowest priority - monthly
        _ => 0
    };
}
```

## Verification Steps

1. **Build the solution:**
   ```bash
   dotnet build
   ```

2. **Test work order generation:**
   - Navigate to PPM page
   - Select an asset with multiple frequencies
   - Generate work orders
   - Verify no overlaps in the work order list

3. **Test Excel export:**
   - Export single asset schedule
   - Verify no overlapping dates
   - Export bulk schedule
   - Verify no overlapping dates for any asset

## Benefits

1. **Eliminates Duplicate Work:** No more overlapping PPM work orders
2. **Correct Frequency Logic:** Higher frequencies take precedence over lower frequencies
3. **Consistent Exports:** Excel exports match the work order generation logic
4. **Resource Optimization:** Assets don't get over-maintained
5. **Clear Schedules:** Each month has at most one PPM task per asset

## Notes

- The fix is backward compatible with existing data
- Existing work orders are not affected
- Only new work order generation and exports use the new logic
- The frequency hierarchy is configurable via the `GetFrequencyPriority()` method
- Month keys use format: `"YYYY-MM"` (e.g., "2026-03" for March 2026)

## Future Enhancements (Optional)

1. Add UI indicator when a frequency is skipped due to overlap
2. Add logging to track skipped occurrences
3. Add configuration option to allow overlaps if needed
4. Add validation to warn users about potential overlaps before generation
