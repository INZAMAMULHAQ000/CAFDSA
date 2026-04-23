# PPM Frequency Overlap Fix Plan

## Problem
When an asset has multiple PPM plans with different frequencies (1M, 3M, 6M, 12M), the system generates overlapping work orders in the same month.

### Current Behavior (WRONG)
- M1: 1M
- M2: 1M
- M1: 1M, 3M (both in same month)
- M2: 1M
- M1: 1M
- M2: 1M, 3M, 6M (all three in same month)
- M1: 1M
- M2: 1M
- M1: 1M, 3M (both in same month)
- M2: 1M
- M1: 1M
- M2: 1M, 3M, 6M, 12M (all four in same month)

### Expected Behavior (CORRECT)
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
1. **12M (Annual)**: Highest priority - reserves its month
2. **6M (Semi-annual)**: Skip months where 12M falls
3. **3M (Quarterly)**: Skip months where 6M or 12M falls
4. **1M (Monthly)**: Skip months where 3M, 6M, or 12M falls

## Files to Modify

### 1. PpmWorkOrderService.cs
- Add frequency hierarchy processing
- Track reserved months per asset
- Skip lower frequencies when higher frequencies already occupy a month

### 2. PpmExportService.cs
- Add frequency hierarchy processing
- Skip months in export when higher frequencies already occupy them

## Implementation Approach

### Step 1: Add Frequency Priority Helper
```csharp
private int GetFrequencyPriority(string frequencyType)
{
    return frequencyType switch
    {
        "12M" => 4,  // Highest priority
        "6M" => 3,
        "3M" => 2,
        "1M" => 1,   // Lowest priority
        _ => 0
    };
}
```

### Step 2: Modify Work Order Generation
- Group PPM plans by asset
- Sort plans by frequency priority (descending)
- Track reserved months per asset
- Skip months already reserved by higher priority frequencies

### Step 3: Modify Excel Export
- Group PPM plans by asset
- Sort plans by frequency priority (descending)
- Track reserved months per asset
- Skip months already reserved by higher priority frequencies

## Testing Strategy
1. Create test asset with all 4 frequencies (1M, 3M, 6M, 12M)
2. Generate work orders for 12 months
3. Verify no overlapping work orders in same month
4. Export to Excel and verify no overlapping dates
5. Verify higher frequencies take precedence over lower frequencies
