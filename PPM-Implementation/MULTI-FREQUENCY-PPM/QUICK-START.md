# Multi-Frequency PPM System - Quick Start

## What This Does

Transforms your PPM system from "one frequency per asset" to "up to 4 frequencies per asset" (1M, 3M, 6M, 12M).

## Before You Start

1. Backup your database
2. Ensure no users are actively creating PPMs
3. Have SQL Server Management Studio ready
4. Have Visual Studio or your IDE open

## 5-Minute Implementation

### Step 1: Database (5 min)

```sql
-- Run this in SQL Server Management Studio

-- Add composite unique constraint
ALTER TABLE dbo.PpmPlans
ADD CONSTRAINT UQ_PpmPlans_Asset_Frequency 
UNIQUE (AssetId, FrequencyType);

-- Add performance indexes
CREATE NONCLUSTERED INDEX IX_PpmPlans_FrequencyType 
ON dbo.PpmPlans(FrequencyType) 
INCLUDE (IsActive, NextRunDate)
WHERE IsActive = 1;

CREATE NONCLUSTERED INDEX IX_PpmPlans_Asset_Frequency 
ON dbo.PpmPlans(AssetId, FrequencyType) 
INCLUDE (IsActive, NextRunDate, StartDate, LastRunDate);
```

### Step 2: Add DTO File (1 min)

File already created: `BlazorApp1/Models/DTOs/AssetPpmSummaryDto.cs`

### Step 3: Update PpmService (10 min)

Open: `BlazorApp1/Services/PpmService.cs`

Add at the top:
```csharp
using BlazorApp1.Models.DTOs;
```

Copy and paste these methods at the end of the class:
- `GetPlansByAssetAsync`
- `GetAssetPpmSummaryAsync`
- `IsFrequencyAvailableAsync`
- `GetAvailableFrequenciesAsync`
- `GetFrequencyCountsByAssetAsync`

(See EXECUTION-GUIDE.md for full code)

### Step 4: Update Matrix Service (5 min)

Open: `BlazorApp1/Services/PpmScheduleMatrixService.cs`

Change method signature:
```csharp
public async Task<List<YearScheduleRowDto>> GenerateYearMatrixAsync(
    int year, 
    string? frequencyFilter = null)
```

Add filter logic after the query initialization:
```csharp
if (!string.IsNullOrEmpty(frequencyFilter) && frequencyFilter != "All")
{
    query = query.Where(p => p.FrequencyType == frequencyFilter);
}
```

### Step 5: Update Year Matrix Page (15 min)

Open: `BlazorApp1/Components/Pages/PpmYearMatrix.razor`

1. Add frequency filter dropdown in topbar
2. Add `selectedFrequency` variable in @code
3. Update `LoadMatrix()` to pass frequency filter
4. Make asset cells clickable
5. Add modal at bottom

(See EXECUTION-GUIDE.md for exact code)

### Step 6: Add Modal Component (Already Done!)

File already created: `BlazorApp1/Components/Modals/AssetPpmDetailModal.razor`

### Step 7: Build and Test (5 min)

```bash
dotnet build
dotnet run
```

Navigate to: `/ppms/year-matrix`

Test:
1. Select different frequencies from dropdown
2. Click on an asset name
3. Modal should open showing all frequency slots

## What You Get

✅ Multiple PPM plans per asset (one per frequency)
✅ Frequency filter in year matrix (All/1M/3M/6M/12M)
✅ Clickable asset names
✅ Asset PPM detail modal showing all 4 frequencies
✅ Create missing frequency plans from modal
✅ View/edit existing plans from modal

## Common Issues

### "Constraint violation" error
- You have duplicate asset+frequency combinations
- Run this to find them:
```sql
SELECT AssetId, FrequencyType, COUNT(*) 
FROM dbo.PpmPlans
GROUP BY AssetId, FrequencyType
HAVING COUNT(*) > 1;
```

### Modal doesn't open
- Check browser console for errors
- Ensure AssetPpmDetailModal.razor is in correct folder
- Rebuild the project

### Filter doesn't work
- Ensure you updated PpmScheduleMatrixService signature
- Check that LoadMatrix passes the frequency parameter
- Clear browser cache

## Next Steps

After basic implementation works:

1. Update Single Entry page to show available frequencies
2. Add validation to prevent duplicate frequencies
3. Implement Excel export for asset PPM plans
4. Add bulk operations (activate/deactivate all)
5. Add PPM comparison view

## Need Help?

Check these files:
- `Implementation-Plan.md` - Full technical details
- `EXECUTION-GUIDE.md` - Step-by-step instructions
- `Phase-1-Database.sql` - Complete database script

## Rollback

If something goes wrong:

```sql
-- Drop new constraint
ALTER TABLE dbo.PpmPlans 
DROP CONSTRAINT UQ_PpmPlans_Asset_Frequency;

-- Drop new indexes
DROP INDEX IX_PpmPlans_FrequencyType ON dbo.PpmPlans;
DROP INDEX IX_PpmPlans_Asset_Frequency ON dbo.PpmPlans;
```

Then revert code changes.
