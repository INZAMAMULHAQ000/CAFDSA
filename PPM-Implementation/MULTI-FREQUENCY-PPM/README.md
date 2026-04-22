# Multi-Frequency PPM System

## Overview

This implementation transforms the PPM system to support multiple maintenance frequencies per asset, allowing users to create up to 4 PPM plans per asset (1M, 3M, 6M, 12M).

## Problem Statement

**Current System:**
- Each asset can have only ONE PPM plan
- Each PPM plan has only ONE frequency
- Year matrix shows one row per asset with one frequency
- Cannot create multiple maintenance schedules for same asset

**User Need:**
- Asset SITE01-01-01-R01-AST1 needs monthly (1M) inspection
- Same asset needs quarterly (3M) servicing
- Same asset needs semi-annual (6M) deep cleaning
- Same asset needs annual (12M) certification

## Solution

### Database Level
- Remove single-asset constraint
- Add composite unique constraint on (AssetId, FrequencyType)
- Add performance indexes for frequency filtering

### Service Level
- New methods to get all PPM plans for an asset
- Frequency availability checking
- Asset PPM summary generation
- Matrix service supports frequency filtering

### UI Level
- Frequency filter dropdown in year matrix (All/1M/3M/6M/12M)
- Clickable asset names in matrix
- Asset PPM Detail Modal showing all 4 frequency slots
- Create/edit/view operations for each frequency

## Files Created

### Documentation
- `README.md` - This file
- `Implementation-Plan.md` - Complete technical specification
- `EXECUTION-GUIDE.md` - Step-by-step implementation guide
- `QUICK-START.md` - 5-minute quick start guide

### Database
- `Phase-1-Database.sql` - Database schema changes

### Models
- `BlazorApp1/Models/DTOs/AssetPpmSummaryDto.cs` - Data transfer objects

### Components
- `BlazorApp1/Components/Modals/AssetPpmDetailModal.razor` - Asset detail modal

### Services (Updates Required)
- `BlazorApp1/Services/PpmService.cs` - Add new methods
- `BlazorApp1/Services/PpmScheduleMatrixService.cs` - Add frequency filter

### Pages (Updates Required)
- `BlazorApp1/Components/Pages/PpmYearMatrix.razor` - Add filter and modal

## Implementation Time

- Database: 30 minutes
- Services: 1 hour
- UI Components: 2 hours
- Testing: 30 minutes

**Total: 4-5 hours**

## Key Features

### 1. Multiple Frequencies Per Asset
```
Asset: SITE01-01-01-R01-AST1
├── PPM Plan 1M (Monthly inspection)
├── PPM Plan 3M (Quarterly service)
├── PPM Plan 6M (Semi-annual cleaning)
└── PPM Plan 12M (Annual certification)
```

### 2. Year Matrix Filtering
- View all PPM plans across all frequencies
- Filter by specific frequency (1M, 3M, 6M, 12M)
- Dynamic row display based on filter

### 3. Asset PPM Detail Modal
- Click any asset in year matrix
- See all 4 frequency slots
- Existing plans show:
  - Next run date
  - Last run date
  - Work order count
  - Job plan status
- Empty slots show "Create Plan" button

### 4. Smart Navigation
- Edit existing PPM plans
- View work orders for specific frequency
- View job plans
- Create new frequency plans

## Database Schema

### Before
```sql
PpmPlans
├── Id (PK)
├── AssetId (UNIQUE) ← Problem: Only one PPM per asset
├── FrequencyType
└── ...
```

### After
```sql
PpmPlans
├── Id (PK)
├── AssetId
├── FrequencyType
├── UNIQUE(AssetId, FrequencyType) ← Solution: One PPM per asset+frequency
└── ...
```

## Usage Examples

### Creating Multiple PPMs

```csharp
// User creates 1M plan for asset
var plan1M = new PpmPlan 
{ 
    AssetId = 123, 
    FrequencyType = "1M",
    StartDate = DateTime.Today
};

// User creates 3M plan for SAME asset
var plan3M = new PpmPlan 
{ 
    AssetId = 123, // Same asset!
    FrequencyType = "3M", // Different frequency
    StartDate = DateTime.Today
};

// Both succeed! ✓
```

### Filtering Year Matrix

```csharp
// Show all PPM plans
var allPlans = await MatrixService.GenerateYearMatrixAsync(2026, "All");

// Show only monthly maintenance
var monthlyPlans = await MatrixService.GenerateYearMatrixAsync(2026, "1M");

// Show only annual maintenance
var annualPlans = await MatrixService.GenerateYearMatrixAsync(2026, "12M");
```

### Getting Asset Summary

```csharp
var summary = await PpmService.GetAssetPpmSummaryAsync(123);

Console.WriteLine($"Asset: {summary.AssetName}");
Console.WriteLine($"Total Plans: {summary.TotalPlans}");
Console.WriteLine($"Has 1M: {summary.Plan1M != null}");
Console.WriteLine($"Has 3M: {summary.Plan3M != null}");
Console.WriteLine($"Missing: {string.Join(", ", summary.MissingFrequencies)}");
```

## Testing Checklist

### Database Tests
- [ ] Create 2 PPMs for same asset with different frequencies → Success
- [ ] Create 2 PPMs for same asset with same frequency → Fail (constraint)
- [ ] Create all 4 frequencies for one asset → Success
- [ ] Delete asset → All PPMs cascade delete

### Service Tests
- [ ] GetPlansByAssetAsync returns all plans
- [ ] GetAssetPpmSummaryAsync groups correctly
- [ ] IsFrequencyAvailableAsync detects used frequencies
- [ ] Matrix filter works for each frequency

### UI Tests
- [ ] Frequency dropdown shows all options
- [ ] Filtering updates matrix correctly
- [ ] Clicking asset opens modal
- [ ] Modal shows correct data for each frequency
- [ ] Create button navigates correctly
- [ ] Edit button navigates correctly

## Benefits

### For Users
- ✅ Create comprehensive maintenance schedules
- ✅ View all maintenance types in one place
- ✅ Filter by maintenance frequency
- ✅ Easy navigation between related plans

### For System
- ✅ Normalized data structure
- ✅ No data duplication
- ✅ Efficient querying with indexes
- ✅ Maintains referential integrity

### For Maintenance
- ✅ Clear separation of concerns
- ✅ Easy to extend (add new frequencies)
- ✅ Backward compatible
- ✅ Safe rollback available

## Future Enhancements

### Phase 2 (Optional)
- [ ] Bulk create all 4 frequencies at once
- [ ] Copy job plan from one frequency to another
- [ ] PPM plan comparison view
- [ ] Frequency-specific Excel export
- [ ] Bulk activate/deactivate by frequency

### Phase 3 (Optional)
- [ ] Custom frequencies (2M, 4M, etc.)
- [ ] Frequency templates
- [ ] Automated frequency recommendations
- [ ] Cross-frequency analytics

## Support

### Documentation
- `Implementation-Plan.md` - Technical details
- `EXECUTION-GUIDE.md` - Implementation steps
- `QUICK-START.md` - Quick reference

### Database
- `Phase-1-Database.sql` - Complete SQL script with rollback

### Code Examples
- All service methods documented with XML comments
- Modal component fully styled and functional
- Year matrix updates clearly marked

## Safety Notes

### Safe Operations
✅ Adding composite unique constraint
✅ Adding new indexes
✅ Adding new service methods
✅ Adding new UI components

### Careful Operations
⚠️ Dropping existing constraints (backup first)
⚠️ Modifying existing PPM creation logic
⚠️ Changing matrix service signature

### Do NOT
❌ Delete existing PPM data
❌ Modify work order generation yet
❌ Change frequency calculation logic

## Rollback Plan

If issues occur:

1. Run rollback SQL from Phase-1-Database.sql
2. Revert service changes
3. Remove new UI components
4. Restore from backup if needed

## Success Criteria

Implementation is successful when:

1. ✅ Can create multiple PPMs per asset (different frequencies)
2. ✅ Cannot create duplicate PPMs (same asset+frequency)
3. ✅ Year matrix filters by frequency correctly
4. ✅ Asset modal shows all 4 frequency slots
5. ✅ Can navigate to create/edit from modal
6. ✅ All existing PPMs continue to work

## Contact

For questions or issues:
- Review documentation files
- Check execution guide
- Test with sample data first
- Backup before production deployment

---

**Version:** 1.0  
**Last Updated:** 2026-04-22  
**Status:** Ready for Implementation
