# Multi-Frequency PPM System - Execution Guide

## QUICK START

This guide will walk you through implementing the multi-frequency PPM system step by step.

---

## PHASE 1: DATABASE (30 minutes)

### Step 1: Run Database Script

1. Open SQL Server Management Studio
2. Connect to your database
3. Open file: `Phase-1-Database.sql`
4. **IMPORTANT:** First run Step 5 verification queries to check for duplicates
5. If duplicates exist, clean them up first
6. Run the script section by section
7. Verify constraints and indexes were created

**Expected Result:**
- ✓ Composite unique constraint on (AssetId, FrequencyType)
- ✓ Two new indexes created
- ✓ Can create multiple PPMs per asset with different frequencies

---

## PHASE 2: SERVICE LAYER (1 hour)

### Step 2.1: Update PpmService

**File:** `BlazorApp1/Services/PpmService.cs`

Add these methods at the end of the class:

```csharp
/// <summary>
/// Get all PPM plans for a specific asset
/// </summary>
public async Task<List<PpmPlan>> GetPlansByAssetAsync(int assetId)
{
    using var context = _dbFactory.CreateDbContext();
    return await context.PpmPlans
        .Where(p => p.AssetId == assetId)
        .Include(p => p.Asset)
        .Include(p => p.Location)
        .Include(p => p.Building)
        .Include(p => p.Floor)
        .Include(p => p.Room)
        .OrderBy(p => p.FrequencyType)
        .ToListAsync();
}

/// <summary>
/// Get comprehensive summary of all PPM plans for an asset
/// </summary>
public async Task<AssetPpmSummaryDto?> GetAssetPpmSummaryAsync(int assetId)
{
    using var context = _dbFactory.CreateDbContext();
    
    var asset = await context.Assets
        .FirstOrDefaultAsync(a => a.Id == assetId);
    
    if (asset == null) return null;
    
    var plans = await context.PpmPlans
        .Where(p => p.AssetId == assetId)
        .Include(p => p.JobPlans)
            .ThenInclude(jp => jp.Steps)
        .ToListAsync();
    
    var summary = new AssetPpmSummaryDto
    {
        AssetId = asset.Id,
        AssetCode = asset.Code ?? "",
        AssetName = asset.Name ?? ""
    };
    
    foreach (var plan in plans)
    {
        // Count work orders for this specific PPM plan
        var woCount = await context.WorkOrders
            .CountAsync(w => w.AssetId == assetId && 
                           w.ServiceType == "PPM" &&
                           w.Description != null && 
                           w.Description.Contains(plan.FrequencyType));
        
        var jobPlan = plan.JobPlans?.FirstOrDefault();
        
        var planSummary = new PpmPlanSummary
        {
            PpmPlanId = plan.Id,
            Title = plan.Title,
            FrequencyType = plan.FrequencyType,
            StartDate = plan.StartDate,
            NextRunDate = plan.NextRunDate,
            LastRunDate = plan.LastRunDate,
            IsActive = plan.IsActive,
            WorkOrderCount = woCount,
            HasJobPlan = jobPlan != null,
            JobPlanId = jobPlan?.JobPlanId,
            JobPlanStepCount = jobPlan?.Steps?.Count ?? 0
        };
        
        switch (plan.FrequencyType)
        {
            case "1M": summary.Plan1M = planSummary; break;
            case "3M": summary.Plan3M = planSummary; break;
            case "6M": summary.Plan6M = planSummary; break;
            case "12M": summary.Plan12M = planSummary; break;
        }
    }
    
    return summary;
}

/// <summary>
/// Check if a frequency is available for an asset (not already used)
/// </summary>
public async Task<bool> IsFrequencyAvailableAsync(int assetId, string frequencyType)
{
    using var context = _dbFactory.CreateDbContext();
    return !await context.PpmPlans
        .AnyAsync(p => p.AssetId == assetId && 
                      p.FrequencyType == frequencyType);
}

/// <summary>
/// Get list of frequencies that don't have PPM plans yet for an asset
/// </summary>
public async Task<List<string>> GetAvailableFrequenciesAsync(int assetId)
{
    using var context = _dbFactory.CreateDbContext();
    
    var existingFrequencies = await context.PpmPlans
        .Where(p => p.AssetId == assetId)
        .Select(p => p.FrequencyType)
        .ToListAsync();
    
    var allFrequencies = new[] { "1M", "3M", "6M", "12M" };
    return allFrequencies.Except(existingFrequencies).ToList();
}

/// <summary>
/// Get count of PPM plans by frequency for an asset
/// </summary>
public async Task<Dictionary<string, int>> GetFrequencyCountsByAssetAsync(int assetId)
{
    using var context = _dbFactory.CreateDbContext();
    
    var counts = await context.PpmPlans
        .Where(p => p.AssetId == assetId && p.IsActive)
        .GroupBy(p => p.FrequencyType)
        .Select(g => new { Frequency = g.Key, Count = g.Count() })
        .ToListAsync();
    
    return counts.ToDictionary(x => x.Frequency, x => x.Count);
}
```

**Don't forget to add the using statement at the top:**

```csharp
using BlazorApp1.Models.DTOs;
```

### Step 2.2: Update PpmScheduleMatrixService

**File:** `BlazorApp1/Services/PpmScheduleMatrixService.cs`

Modify the `GenerateYearMatrixAsync` method signature and first part:

```csharp
/// <summary>
/// Build the full yearly matrix for the given year.
/// Returns one <see cref="YearScheduleRowDto"/> per active PpmPlan.
/// Frequency types: 1M, 3M, 6M, 12M (every X months from start date)
/// The matrix is now based on a fiscal year that starts from the earliest PPM start date.
/// </summary>
/// <param name="year">The fiscal year to generate</param>
/// <param name="frequencyFilter">Optional filter: "All", "1M", "3M", "6M", or "12M"</param>
public async Task<List<YearScheduleRowDto>> GenerateYearMatrixAsync(
    int year, 
    string? frequencyFilter = null)
{
    // STEP 3 — Fetch all active PpmPlans with Asset details
    using var context = await _dbFactory.CreateDbContextAsync();

    var query = context.PpmPlans
        .Where(p => p.IsActive)
        .Include(p => p.Asset);
    
    // Apply frequency filter if provided
    if (!string.IsNullOrEmpty(frequencyFilter) && frequencyFilter != "All")
    {
        query = query.Where(p => p.FrequencyType == frequencyFilter);
    }
    
    var plans = await query.ToListAsync();

    // Rest of the existing code remains the same...
```

---

## PHASE 3: YEAR MATRIX UI UPDATES (45 minutes)

### Step 3.1: Add Frequency Filter to Year Matrix

**File:** `BlazorApp1/Components/Pages/PpmYearMatrix.razor`

**Location:** In the `matrix-topbar-center` div, after the year navigation buttons:

```razor
<div class="matrix-topbar-center">
    <button class="yr-nav-btn" @onclick="PrevYear" title="Previous Year">
        <i class="fas fa-chevron-left"></i>
    </button>
    <span class="yr-label">@selectedYear</span>
    <button class="yr-nav-btn" @onclick="NextYear" title="Next Year">
        <i class="fas fa-chevron-right"></i>
    </button>
    
    <!-- NEW: Frequency Filter -->
    <div class="freq-filter-container">
        <select class="freq-filter-select" @bind="selectedFrequency" @bind:after="LoadMatrix">
            <option value="All">All Frequencies</option>
            <option value="1M">1M Only</option>
            <option value="3M">3M Only</option>
            <option value="6M">6M Only</option>
            <option value="12M">12M Only</option>
        </select>
    </div>
</div>
```

**Add CSS in the style section:**

```css
.freq-filter-container {
    margin-left: 1rem;
}

.freq-filter-select {
    padding: 0.4rem 0.8rem;
    border: 1px solid var(--border-color);
    border-radius: 6px;
    background: var(--card-bg);
    color: var(--text-main);
    font-size: 0.85rem;
    font-weight: 600;
    cursor: pointer;
    transition: all 0.2s;
}

.freq-filter-select:hover {
    border-color: var(--primary);
    background: var(--surface-muted);
}

.freq-filter-select:focus {
    outline: none;
    border-color: var(--primary);
    box-shadow: 0 0 0 3px rgba(91,106,240,0.1);
}
```

**Update the @code section:**

```csharp
@code {
    private List<YearScheduleRowDto>? rows;
    private bool isLoading = true;
    private bool isExporting = false;
    private int selectedYear = DateTime.Today.Year;
    private string selectedFrequency = "All"; // NEW
    
    // ... existing code ...
    
    private async Task LoadMatrix()
    {
        isLoading = true;
        StateHasChanged();
        rows = await MatrixService.GenerateYearMatrixAsync(selectedYear, selectedFrequency); // UPDATED
        GenerateQuarters();
        
        // ... rest of existing code ...
    }
}
```

### Step 3.2: Make Asset Names Clickable

**In the same file, find the asset cell in the tbody section and replace it:**

```razor
<td class="td-asset asset-clickable" @onclick="() => ShowAssetDetail(row.AssetId)" title="Click to view all PPM plans for this asset">
    <span class="asset-code">@row.AssetCode</span>
    <span class="asset-name">@row.AssetName</span>
    <i class="fas fa-external-link-alt asset-link-icon"></i>
</td>
```

**Add CSS:**

```css
.asset-clickable {
    cursor: pointer;
    position: relative;
    transition: background 0.2s;
}

.asset-clickable:hover {
    background: rgba(91,106,240,0.08) !important;
}

.asset-link-icon {
    position: absolute;
    right: 0.5rem;
    top: 50%;
    transform: translateY(-50%);
    font-size: 0.7rem;
    color: var(--primary);
    opacity: 0;
    transition: opacity 0.2s;
}

.asset-clickable:hover .asset-link-icon {
    opacity: 1;
}
```

**Add to @code section:**

```csharp
private bool showAssetModal = false;
private int selectedAssetId = 0;

private void ShowAssetDetail(int assetId)
{
    selectedAssetId = assetId;
    showAssetModal = true;
}

private void CloseAssetModal()
{
    showAssetModal = false;
    selectedAssetId = 0;
}
```

**Add modal at the very end of the file, before the closing @code:**

```razor
<AssetPpmDetailModal 
    IsVisible="@showAssetModal"
    AssetId="@selectedAssetId"
    OnClose="@CloseAssetModal" />
```

---

## PHASE 4: ASSET PPM DETAIL MODAL (1.5 hours)

### Step 4.1: Create the Modal Component

**Create new file:** `BlazorApp1/Components/Modals/AssetPpmDetailModal.razor`

I'll create this file separately in the next step.

---

## PHASE 5: TESTING (30 minutes)

### Test Checklist

1. **Database Tests:**
   - [ ] Try creating 2 PPMs for same asset with same frequency → Should fail
   - [ ] Try creating 2 PPMs for same asset with different frequencies → Should succeed
   - [ ] Create all 4 frequencies for one asset → Should succeed

2. **Year Matrix Tests:**
   - [ ] Select "All" → Shows all PPM plans
   - [ ] Select "1M" → Shows only 1M plans
   - [ ] Select "3M" → Shows only 3M plans
   - [ ] Click asset name → Opens modal

3. **Asset Modal Tests:**
   - [ ] Shows all 4 frequency slots
   - [ ] Existing plans show correct data
   - [ ] Empty slots show "Create Plan" button
   - [ ] Can navigate to edit existing plan
   - [ ] Can navigate to create new plan

---

## TROUBLESHOOTING

### Issue: Constraint violation when creating PPM

**Cause:** Trying to create duplicate asset+frequency combination

**Solution:** Check if PPM already exists for that asset+frequency

### Issue: Year matrix shows no data after filtering

**Cause:** No PPMs exist for selected frequency

**Solution:** This is expected behavior - create PPMs for that frequency

### Issue: Modal doesn't open when clicking asset

**Cause:** Modal component not imported or registered

**Solution:** Ensure AssetPpmDetailModal.razor exists and is referenced

---

## NEXT STEPS AFTER IMPLEMENTATION

1. Update Single Entry page to show available frequencies
2. Add validation to prevent duplicate frequency selection
3. Implement Excel export for asset-specific PPM plans
4. Add bulk operations (activate/deactivate all frequencies for asset)
5. Add PPM plan comparison view (compare 1M vs 3M vs 6M vs 12M)

---

## ROLLBACK PLAN

If something goes wrong:

1. Run rollback script from Phase-1-Database.sql
2. Revert service changes
3. Remove new UI components
4. Restore from backup if needed

---

## ESTIMATED TIMELINE

- Phase 1 (Database): 30 minutes
- Phase 2 (Services): 1 hour
- Phase 3 (Year Matrix): 45 minutes
- Phase 4 (Modal): 1.5 hours
- Phase 5 (Testing): 30 minutes

**Total: 4-5 hours**
