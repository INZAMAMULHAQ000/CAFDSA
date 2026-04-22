# Multi-Frequency PPM System - Implementation Plan

## OVERVIEW

Transform the PPM system to support multiple PPM plans per asset (one for each frequency: 1M, 3M, 6M, 12M).

### Current Limitation
- Each asset can have only ONE PPM plan with ONE frequency
- Year matrix shows only one frequency per asset

### Target State
- Each asset can have up to 4 PPM plans (1M, 3M, 6M, 12M)
- Users can create multiple PPMs for same asset with different frequencies
- Dynamic filtering by frequency (All/1M/3M/6M/12M)
- Click asset to view all its PPM plans
- Export functionality for asset-specific PPM plans

---

## PHASE 1: DATABASE SCHEMA CHANGES

### Step 1.1 — Remove Unique Constraint on Asset

**Current Issue:**
The system likely has a unique constraint preventing multiple PPMs per asset.

**Action:**
```sql
-- Check for existing unique constraint
SELECT name 
FROM sys.indexes 
WHERE object_id = OBJECT_ID('dbo.PpmPlans') 
  AND is_unique = 1;

-- If exists, drop it
ALTER TABLE dbo.PpmPlans 
DROP CONSTRAINT [constraint_name_here];

-- Add composite unique constraint instead
ALTER TABLE dbo.PpmPlans
ADD CONSTRAINT UQ_PpmPlans_Asset_Frequency 
UNIQUE (AssetId, FrequencyType);
```

**Result:**
- One asset can have multiple PPM plans
- But only ONE plan per frequency type
- Prevents duplicate 1M plans for same asset

### Step 1.2 — Add Indexing for Performance

```sql
-- Index for filtering by frequency
CREATE INDEX IX_PpmPlans_FrequencyType 
ON dbo.PpmPlans(FrequencyType) 
WHERE IsActive = 1;

-- Composite index for asset + frequency lookups
CREATE INDEX IX_PpmPlans_Asset_Frequency 
ON dbo.PpmPlans(AssetId, FrequencyType) 
INCLUDE (IsActive, NextRunDate);
```

---

## PHASE 2: DATA MODEL UPDATES

### Step 2.1 — Update PpmPlan Model (if needed)

**File:** `BlazorApp1/Models/PpmPlan.cs`

No changes needed - model already supports FrequencyType field.

### Step 2.2 — Create New DTOs

**File:** `BlazorApp1/Models/DTOs/AssetPpmSummaryDto.cs`

```csharp
namespace BlazorApp1.Models.DTOs;

public class AssetPpmSummaryDto
{
    public int AssetId { get; set; }
    public string AssetCode { get; set; } = string.Empty;
    public string AssetName { get; set; } = string.Empty;
    
    // PPM plans grouped by frequency
    public PpmPlanSummary? Plan1M { get; set; }
    public PpmPlanSummary? Plan3M { get; set; }
    public PpmPlanSummary? Plan6M { get; set; }
    public PpmPlanSummary? Plan12M { get; set; }
    
    public int TotalPlans => new[] { Plan1M, Plan3M, Plan6M, Plan12M }
        .Count(p => p != null);
    
    public List<string> AvailableFrequencies => new[] 
        { 
            Plan1M != null ? "1M" : null,
            Plan3M != null ? "3M" : null,
            Plan6M != null ? "6M" : null,
            Plan12M != null ? "12M" : null
        }
        .Where(f => f != null)
        .ToList()!;
    
    public List<string> MissingFrequencies => new[] { "1M", "3M", "6M", "12M" }
        .Except(AvailableFrequencies)
        .ToList();
}

public class PpmPlanSummary
{
    public int PpmPlanId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string FrequencyType { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime NextRunDate { get; set; }
    public DateTime? LastRunDate { get; set; }
    public bool IsActive { get; set; }
    public int WorkOrderCount { get; set; }
    public bool HasJobPlan { get; set; }
}
```

---

## PHASE 3: SERVICE LAYER ENHANCEMENTS

### Step 3.1 — Update PpmService

**File:** `BlazorApp1/Services/PpmService.cs`

Add new methods:

```csharp
// Get all PPM plans for a specific asset
public async Task<List<PpmPlan>> GetPlansByAssetAsync(int assetId)
{
    using var context = _dbFactory.CreateDbContext();
    return await context.PpmPlans
        .Where(p => p.AssetId == assetId)
        .Include(p => p.Asset)
        .Include(p => p.Location)
        .OrderBy(p => p.FrequencyType)
        .ToListAsync();
}

// Get asset PPM summary
public async Task<AssetPpmSummaryDto?> GetAssetPpmSummaryAsync(int assetId)
{
    using var context = _dbFactory.CreateDbContext();
    
    var asset = await context.Assets
        .FirstOrDefaultAsync(a => a.Id == assetId);
    
    if (asset == null) return null;
    
    var plans = await context.PpmPlans
        .Where(p => p.AssetId == assetId)
        .Include(p => p.JobPlans)
        .ToListAsync();
    
    var summary = new AssetPpmSummaryDto
    {
        AssetId = asset.Id,
        AssetCode = asset.Code ?? "",
        AssetName = asset.Name ?? ""
    };
    
    foreach (var plan in plans)
    {
        var woCount = await context.WorkOrders
            .CountAsync(w => w.AssetId == assetId && 
                           w.ServiceType == "PPM" &&
                           w.Description != null && 
                           w.Description.Contains(plan.FrequencyType));
        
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
            HasJobPlan = plan.JobPlans?.Any() ?? false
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

// Check if frequency is available for asset
public async Task<bool> IsFrequencyAvailableAsync(int assetId, string frequencyType)
{
    using var context = _dbFactory.CreateDbContext();
    return !await context.PpmPlans
        .AnyAsync(p => p.AssetId == assetId && 
                      p.FrequencyType == frequencyType);
}

// Get available frequencies for asset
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
```

### Step 3.2 — Update PpmScheduleMatrixService

**File:** `BlazorApp1/Services/PpmScheduleMatrixService.cs`

Modify `GenerateYearMatrixAsync` to support frequency filtering:

```csharp
public async Task<List<YearScheduleRowDto>> GenerateYearMatrixAsync(
    int year, 
    string? frequencyFilter = null)
{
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
    
    // Rest of the existing logic...
}
```

---

## PHASE 4: UI COMPONENTS

### Step 4.1 — Create Asset PPM Detail Modal

**File:** `BlazorApp1/Components/Modals/AssetPpmDetailModal.razor`

```razor
@inject PpmService PpmService
@inject NavigationManager NavigationManager

@if (IsVisible && AssetSummary != null)
{
    <div class="modal-backdrop" @onclick="Close"></div>
    <div class="asset-ppm-modal" @onclick:stopPropagation="true">
        <div class="modal-header">
            <div>
                <h2>@AssetSummary.AssetName</h2>
                <span class="asset-code">@AssetSummary.AssetCode</span>
            </div>
            <button class="close-btn" @onclick="Close">
                <i class="fas fa-times"></i>
            </button>
        </div>
        
        <div class="modal-body">
            <div class="ppm-grid">
                @foreach (var freq in new[] { "1M", "3M", "6M", "12M" })
                {
                    var plan = GetPlanByFrequency(freq);
                    <div class="ppm-card @(plan != null ? "active" : "empty")">
                        <div class="card-header">
                            <span class="freq-badge freq-@freq.ToLower()">@freq</span>
                            @if (plan != null)
                            {
                                <span class="status-badge @(plan.IsActive ? "active" : "inactive")">
                                    @(plan.IsActive ? "Active" : "Inactive")
                                </span>
                            }
                        </div>
                        
                        @if (plan != null)
                        {
                            <div class="card-body">
                                <div class="info-row">
                                    <span class="label">Next Run:</span>
                                    <span class="value">@plan.NextRunDate.ToString("dd MMM yyyy")</span>
                                </div>
                                @if (plan.LastRunDate.HasValue)
                                {
                                    <div class="info-row">
                                        <span class="label">Last Run:</span>
                                        <span class="value">@plan.LastRunDate.Value.ToString("dd MMM yyyy")</span>
                                    </div>
                                }
                                <div class="info-row">
                                    <span class="label">Work Orders:</span>
                                    <span class="value">@plan.WorkOrderCount</span>
                                </div>
                                <div class="info-row">
                                    <span class="label">Job Plan:</span>
                                    <span class="value">@(plan.HasJobPlan ? "✓ Yes" : "✗ No")</span>
                                </div>
                            </div>
                            <div class="card-actions">
                                <button class="btn-edit" @onclick="() => EditPlan(plan.PpmPlanId)">
                                    <i class="fas fa-edit"></i> Edit
                                </button>
                                <button class="btn-view-wo" @onclick="() => ViewWorkOrders(plan.PpmPlanId)">
                                    <i class="fas fa-tasks"></i> Work Orders
                                </button>
                            </div>
                        }
                        else
                        {
                            <div class="card-body empty-state">
                                <i class="fas fa-plus-circle"></i>
                                <p>No @freq plan</p>
                                <button class="btn-create" @onclick="() => CreatePlan(freq)">
                                    Create Plan
                                </button>
                            </div>
                        }
                    </div>
                }
            </div>
        </div>
        
        <div class="modal-footer">
            <button class="btn-export" @onclick="ExportAssetPlans">
                <i class="fas fa-file-excel"></i> Export to Excel
            </button>
            <button class="btn-close" @onclick="Close">Close</button>
        </div>
    </div>
}

@code {
    [Parameter] public bool IsVisible { get; set; }
    [Parameter] public int AssetId { get; set; }
    [Parameter] public EventCallback OnClose { get; set; }
    
    private AssetPpmSummaryDto? AssetSummary;
    
    protected override async Task OnParametersSetAsync()
    {
        if (IsVisible && AssetId > 0)
        {
            await LoadAssetSummary();
        }
    }
    
    private async Task LoadAssetSummary()
    {
        AssetSummary = await PpmService.GetAssetPpmSummaryAsync(AssetId);
    }
    
    private PpmPlanSummary? GetPlanByFrequency(string freq) => freq switch
    {
        "1M" => AssetSummary?.Plan1M,
        "3M" => AssetSummary?.Plan3M,
        "6M" => AssetSummary?.Plan6M,
        "12M" => AssetSummary?.Plan12M,
        _ => null
    };
    
    private void EditPlan(int ppmPlanId)
    {
        NavigationManager.NavigateTo($"/ppms/single?id={ppmPlanId}");
    }
    
    private void ViewWorkOrders(int ppmPlanId)
    {
        NavigationManager.NavigateTo($"/ppms/workorders/{ppmPlanId}");
    }
    
    private void CreatePlan(string frequency)
    {
        NavigationManager.NavigateTo($"/ppms/single?assetId={AssetId}&frequency={frequency}");
    }
    
    private async Task ExportAssetPlans()
    {
        // TODO: Implement export functionality
    }
    
    private async Task Close()
    {
        await OnClose.InvokeAsync();
    }
}
```

### Step 4.2 — Update Year Matrix with Frequency Filter

**File:** `BlazorApp1/Components/Pages/PpmYearMatrix.razor`

Add frequency filter dropdown in the topbar:

```razor
<div class="matrix-topbar-center">
    <!-- Existing year navigation -->
    <button class="yr-nav-btn" @onclick="PrevYear">...</button>
    <span class="yr-label">@selectedYear</span>
    <button class="yr-nav-btn" @onclick="NextYear">...</button>
    
    <!-- NEW: Frequency Filter -->
    <div class="freq-filter">
        <select @bind="selectedFrequency" @bind:after="LoadMatrix">
            <option value="All">All Frequencies</option>
            <option value="1M">1M Only</option>
            <option value="3M">3M Only</option>
            <option value="6M">6M Only</option>
            <option value="12M">12M Only</option>
        </select>
    </div>
</div>
```

Add code:

```csharp
@code {
    private string selectedFrequency = "All";
    
    private async Task LoadMatrix()
    {
        isLoading = true;
        StateHasChanged();
        rows = await MatrixService.GenerateYearMatrixAsync(
            selectedYear, 
            selectedFrequency);
        GenerateQuarters();
        isLoading = false;
    }
}
```

### Step 4.3 — Make Asset Names Clickable

Update the asset cell in year matrix to be clickable:

```razor
<td class="td-asset asset-clickable" @onclick="() => ShowAssetDetail(row.AssetId)">
    <span class="asset-code">@row.AssetCode</span>
    <span class="asset-name">@row.AssetName</span>
    <i class="fas fa-external-link-alt asset-link-icon"></i>
</td>
```

Add modal state:

```csharp
@code {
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
}
```

Add modal at bottom of page:

```razor
<AssetPpmDetailModal 
    IsVisible="@showAssetModal"
    AssetId="@selectedAssetId"
    OnClose="@CloseAssetModal" />
```

---

## PHASE 5: SINGLE ENTRY PAGE UPDATES

### Step 5.1 — Update Single Entry Form

**File:** `BlazorApp1/Components/Pages/PpmSingleEntry.razor` (or similar)

When creating a new PPM:
1. After asset selection, check available frequencies
2. Show dropdown with only available frequencies
3. If all 4 frequencies exist, show warning

```csharp
private List<string> availableFrequencies = new();

private async Task OnAssetSelected(int assetId)
{
    availableFrequencies = await PpmService.GetAvailableFrequenciesAsync(assetId);
    
    if (!availableFrequencies.Any())
    {
        // Show warning: All frequencies already have PPM plans
    }
}
```

---

## PHASE 6: EXPORT FUNCTIONALITY

### Step 6.1 — Asset-Specific Export Service

**File:** `BlazorApp1/Services/AssetPpmExportService.cs`

```csharp
public class AssetPpmExportService
{
    private readonly IDbContextFactory<CafmDbContext> _dbFactory;
    
    public async Task<byte[]> ExportAssetPpmPlansAsync(int assetId)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        
        var asset = await context.Assets
            .FirstOrDefaultAsync(a => a.Id == assetId);
        
        var plans = await context.PpmPlans
            .Where(p => p.AssetId == assetId)
            .Include(p => p.JobPlans)
                .ThenInclude(jp => jp.Steps)
            .ToListAsync();
        
        using var workbook = new XLWorkbook();
        
        // Sheet 1: PPM Plans Summary
        var summarySheet = workbook.Worksheets.Add("PPM Plans");
        // ... populate with plan details
        
        // Sheet 2: Job Plan Steps (if any)
        var stepsSheet = workbook.Worksheets.Add("Job Plan Steps");
        // ... populate with steps
        
        // Sheet 3: Work Orders History
        var woSheet = workbook.Worksheets.Add("Work Orders");
        // ... populate with work orders
        
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}
```

---

## PHASE 7: TESTING CHECKLIST

### Database Tests
- [ ] Can create multiple PPMs for same asset with different frequencies
- [ ] Cannot create duplicate PPMs with same asset + frequency
- [ ] Cascade delete works properly
- [ ] Indexes improve query performance

### Service Tests
- [ ] GetPlansByAssetAsync returns all plans for asset
- [ ] GetAssetPpmSummaryAsync correctly groups by frequency
- [ ] IsFrequencyAvailableAsync correctly identifies available slots
- [ ] Matrix service filters by frequency correctly

### UI Tests
- [ ] Year matrix shows all PPMs when "All" selected
- [ ] Year matrix filters correctly by frequency
- [ ] Clicking asset opens detail modal
- [ ] Modal shows all 4 frequency slots
- [ ] Can create new PPM from modal
- [ ] Can edit existing PPM from modal
- [ ] Export generates correct Excel file

### Integration Tests
- [ ] Creating PPM with existing frequency shows error
- [ ] Creating PPM with available frequency succeeds
- [ ] Work order generation works for all frequencies
- [ ] Job plan attachment works for all frequencies

---

## PHASE 8: MIGRATION STRATEGY

### For Existing Data

If you have existing PPM plans that need to be preserved:

```sql
-- Backup existing data
SELECT * INTO PpmPlans_Backup FROM dbo.PpmPlans;

-- No migration needed - existing plans will continue to work
-- Users can add additional frequencies as needed
```

---

## IMPLEMENTATION ORDER

1. **Phase 1** - Database changes (30 min)
2. **Phase 2** - DTOs (20 min)
3. **Phase 3** - Service methods (1 hour)
4. **Phase 4.2** - Year matrix filter (30 min)
5. **Phase 4.1** - Asset detail modal (1.5 hours)
6. **Phase 4.3** - Clickable assets (15 min)
7. **Phase 5** - Single entry updates (45 min)
8. **Phase 6** - Export functionality (1 hour)
9. **Phase 7** - Testing (1 hour)

**Total Estimated Time: 6-7 hours**

---

## SAFETY NOTES

✅ **Safe Operations:**
- Adding composite unique constraint
- Adding new service methods
- Adding UI components
- Adding frequency filter

⚠️ **Careful Operations:**
- Dropping existing unique constraints (backup first)
- Modifying existing PPM creation logic
- Changing matrix service signature

❌ **Do NOT:**
- Delete existing PPM data
- Modify WorkOrder generation logic yet
- Change existing frequency calculation logic
