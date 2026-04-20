# PPM Frequency Fix Plan

## Problem Statement
The FREQUENCY column should show and calculate frequencies only as:
- 1M - Every 1 month from start date
- 3M - Every 3 months from start date
- 6M - Every 6 months from start date
- 12M - Every 12 months from start date

Currently, some parts show "Weekly", "Monthly", and "Yearly" which causes calculation failures in:
- PPM scheduler screen
- Yearly chart screen

## Files to Fix

### 1. PpmBulkService.cs
**Issue**: Converts "1M", "3M", "6M", "12M" to "Monthly"/"Yearly" format
**Location**: Lines 313-342
**Fix**: 
- Preserve exact format: "1M", "3M", "6M", "12M"
- Remove conversion to "Monthly"/"Yearly"
- Simplify date calculation to use months directly

### 2. PPMs.razor
**Issue**: GetFrequencyLabel() converts "1M" to "Monthly", "3M" to "Quarterly", etc.
**Location**: Lines 1453-1460, 26-36, 138
**Fix**:
- Modify GetFrequencyLabel() to return frequency as-is
- Update stat chips to show "1M", "3M", "6M", "12M" labels
- Update frequency badge display

### 3. PpmBulkEntry.razor
**Issue**: Uses "monthly", "weekly", "yearly" tags for display
**Location**: Lines 388-390, 150-158
**Fix**:
- Update GetFreqClass() to handle "1M", "3M", "6M", "12M"
- Update CSS classes for frequency tags

### 4. PpmYearMatrix.razor
**Issue**: Needs to ensure frequency display shows correct format
**Location**: Line 114, 567-570
**Fix**:
- Verify frequency display shows "1M", "3M", "6M", "12M"
- Update CSS classes for frequency pills

## Implementation Order
1. Fix PpmBulkService.cs (core logic)
2. Fix PPMs.razor (main display)
3. Fix PpmBulkEntry.razor (bulk entry display)
4. Fix PpmYearMatrix.razor (yearly chart display)

## Testing Checklist
- [ ] PPM scheduler shows correct frequencies
- [ ] Yearly chart shows correct frequencies
- [ ] Calculations work correctly for all frequency types
- [ ] Bulk import preserves frequency format
- [ ] Display is consistent across all screens
