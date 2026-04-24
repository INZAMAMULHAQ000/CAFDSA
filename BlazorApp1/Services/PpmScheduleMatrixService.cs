using BlazorApp1.Data;
using BlazorApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Services;

/// <summary>
/// Generates the 48-week (12 months × 4 weeks) yearly PPM schedule matrix.
/// Each row = one asset's PPM plan.
/// Each column = one week-slot (W1–W4) across all 12 months.
/// </summary>
public class PpmScheduleMatrixService
{
    private readonly IDbContextFactory<CafmDbContext> _dbFactory;

    public PpmScheduleMatrixService(IDbContextFactory<CafmDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    /// <summary>
    /// Build the full yearly matrix for the given year.
    /// Returns one <see cref="YearScheduleRowDto"/> per active PpmPlan.
    /// Frequency types: 1M, 3M, 6M, 12M (every X months from start date)
    /// The matrix is now based on a fiscal year that starts from the earliest PPM start date.
    /// The year parameter represents the fiscal year number (e.g., 2026 for FY 2026-27)
    /// </summary>
    /// <param name="year">The fiscal year to generate</param>
    /// <param name="frequencyFilter">Optional filter: "All", "1M", "3M", "6M", or "12M"</param>
    public async Task<List<YearScheduleRowDto>> GenerateYearMatrixAsync(int year, string? frequencyFilter = null)
    {
        // STEP 3 — Fetch all active PpmPlans with Asset details
        using var context = await _dbFactory.CreateDbContextAsync();

        IQueryable<PpmPlan> query = context.PpmPlans
            .Where(p => p.IsActive)
            .Include(p => p.Asset);
        
        // Apply frequency filter if provided
        if (!string.IsNullOrEmpty(frequencyFilter) && frequencyFilter != "All")
        {
            query = query.Where(p => p.FrequencyType == frequencyFilter);
        }
        
        var plans = await query
            .OrderBy(p => p.Asset != null ? p.Asset.AssetCode : string.Empty)
            .ToListAsync();

        if (!plans.Any())
            return new List<YearScheduleRowDto>();

        // Find the earliest start date across all plans to determine fiscal year pattern
        DateTime earliestStartDate = plans
            .Where(p => p.StartDate != default)
            .Min(p => p.StartDate);

        // Calculate fiscal year boundaries
        // The fiscal year starts from the same month as the earliest start date
        // For example, if earliest start is 15-Aug-2026, then:
        // - FY 2026 = Aug 2026 to July 2027
        // - FY 2027 = Aug 2027 to July 2028
        DateTime fiscalYearStart = GetFiscalYearStart(earliestStartDate, year);
        DateTime fiscalYearEnd = fiscalYearStart.AddYears(1);

        // Fetch all PPM work orders for the fiscal year period
        var ppmWorkOrders = await context.WorkOrders
            .Where(w => w.ServType == "PPM" && 
                   w.ScheduledDate.HasValue &&
                   w.ScheduledDate >= fiscalYearStart && 
                   w.ScheduledDate < fiscalYearEnd)
            .Select(w => new { w.Id, w.TaskNumber, w.AssetId, w.ScheduledDate, w.Description })
            .ToListAsync();

        // Debug logging
        Console.WriteLine($"PPM Matrix Service: Found {ppmWorkOrders.Count} PPM work orders for fiscal year {year}");
        Console.WriteLine($"Fiscal year range: {fiscalYearStart:yyyy-MM-dd} to {fiscalYearEnd:yyyy-MM-dd}");
        foreach (var wo in ppmWorkOrders.Take(5))
        {
            Console.WriteLine($"  WO {wo.TaskNumber}: Asset {wo.AssetId}, Scheduled {wo.ScheduledDate:yyyy-MM-dd}");
        }

        // ── FREQUENCY HIERARCHY: Group plans by asset and sort by frequency priority ──
        // Priority: 12M (highest) > 6M > 3M > 1M (lowest)
        var plansByAsset = plans
            .GroupBy(p => p.AssetId)
            .ToDictionary(
                g => g.Key,
                g => g.OrderByDescending(p => GetFrequencyPriority(p.FrequencyType)).ToList()
            );

        // ── FREQUENCY HIERARCHY: Track reserved months per asset ──
        // This prevents lower frequencies from overlapping with higher frequencies
        var reservedMonthsByAsset = new Dictionary<int, HashSet<string>>();

        var result = new List<YearScheduleRowDto>();

        // Process plans grouped by asset, respecting frequency hierarchy
        foreach (var assetPlans in plansByAsset.Values)
        {
            foreach (var plan in assetPlans)
            {
                // Initialize reserved months tracking for this asset
                if (!reservedMonthsByAsset.ContainsKey(plan.AssetId))
                {
                    reservedMonthsByAsset[plan.AssetId] = new HashSet<string>();
                }

                // STEP 4 — Generate all run dates that fall within fiscal year
                // Uses frequency type (1M, 3M, 6M, 12M) to calculate correct intervals
                // AND respects frequency hierarchy to skip overlapped months
                var runDates = GenerateRunDatesForFiscalYearWithOverlapCheck(
                    plan, fiscalYearStart, fiscalYearEnd, reservedMonthsByAsset[plan.AssetId]);

                // STEP 6 — Build the 48-cell grid based on fiscal year
                var weeks = BuildFiscalGrid(fiscalYearStart);

                // STEP 5 + 6 — Map each run date → fiscal week slot index → apply status rules
                DateTime today = DateTime.Today;

                foreach (var date in runDates)
                {
                    // Calculate fiscal month and week
                    int fiscalMonth = GetFiscalMonth(date, fiscalYearStart);
                    int fiscalWeek = GetFiscalWeek(date);
                    if (fiscalWeek > 4) fiscalWeek = 4; // clamp to W4

                    int index = (fiscalMonth - 1) * 4 + (fiscalWeek - 1); // 0–47

                    // Apply status rules based on date
                    if (date < today)
                    {
                        weeks[index].Status = "Missed";
                    }
                    else if (date <= today.AddDays(7))
                    {
                        weeks[index].Status = "Upcoming";
                    }
                    else
                    {
                        weeks[index].Status = "Scheduled";
                    }

                    weeks[index].Date = date;

                    // Link work order if exists for this asset and date
                    // Match by AssetId and date (comparing date only, ignoring time component)
                    var workOrder = ppmWorkOrders.FirstOrDefault(wo =>
                        wo.AssetId == plan.AssetId &&
                        wo.ScheduledDate.HasValue &&
                        wo.ScheduledDate.Value.Date == date.Date);

                    if (workOrder != null)
                    {
                        weeks[index].WorkOrderId = workOrder.Id;
                        weeks[index].WorkOrderNumber = workOrder.TaskNumber;
                        weeks[index].WorkOrderTitle = workOrder.Description;
                    }
                }

                // STEP 7 — Build final row
                result.Add(new YearScheduleRowDto
                {
                    AssetId   = plan.AssetId,
                    AssetName = plan.Asset?.AssetName ?? $"Asset #{plan.AssetId}",
                    AssetCode = plan.Asset?.AssetCode ?? string.Empty,
                    Frequency = plan.FrequencyType,
                    FiscalYearStart = fiscalYearStart,
                    FiscalYearEnd = fiscalYearEnd,
                    Weeks     = weeks
                });
            }
        }

        return result;
    }

    // ─────────────────────────────────────────────────────────────────
    // Private helpers
    // ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// STEP 4 — Walk from StartDate, advancing by the plan's frequency,
    /// collecting every date whose year == selectedYear.
    /// Frequency types: 1M, 3M, 6M, 12M (every X months from start date)
    /// </summary>
    private static List<DateTime> GenerateRunDates(PpmPlan plan, int year)
    {
        var dates       = new List<DateTime>();
        DateTime cursor = plan.StartDate;

        // Safety guard — avoid infinite loops on bad data
        int  maxIterations = 500;
        int  iterations    = 0;

        while (cursor.Year <= year && iterations < maxIterations)
        {
            iterations++;

            // Only collect dates that actually land in the target year
            if (cursor.Year == year)
            {
                // Respect EndDate if set
                if (plan.EndDate.HasValue && cursor > plan.EndDate.Value)
                    break;

                dates.Add(cursor);
            }

            // Advance
            cursor = Advance(cursor, plan.FrequencyType, plan.FrequencyInterval);
        }

        return dates;
    }

    /// <summary>
    /// STEP 4 — Advance a date by the plan's frequency.
    /// Note: interval parameter is kept for compatibility but not used
    /// since frequency type (1M, 3M, 6M, 12M) already contains the month count.
    /// </summary>
    private static DateTime Advance(DateTime date, string frequencyType, int interval)
    {
        // FrequencyType uses month codes: 1M, 3M, 6M, 12M
        // The numeric prefix IS the number of months to add.
        // Don't multiply by interval - frequency type already contains the month count!
        if (frequencyType.EndsWith("M", StringComparison.OrdinalIgnoreCase) &&
            int.TryParse(frequencyType[..^1], out int months))
        {
            return date.AddMonths(months);
        }

        // Weekly / Daily fallback (not currently used in UI but spec covers it)
        if (frequencyType.EndsWith("W", StringComparison.OrdinalIgnoreCase) &&
            int.TryParse(frequencyType[..^1], out int weeks))
        {
            return date.AddDays(7 * weeks);
        }

        if (frequencyType.EndsWith("D", StringComparison.OrdinalIgnoreCase) &&
            int.TryParse(frequencyType[..^1], out int days))
        {
            return date.AddDays(days);
        }

        // Fallback — treat whole string as months number
        if (int.TryParse(frequencyType, out int rawMonths))
            return date.AddMonths(rawMonths);

        // Ultimate fallback: monthly
        return date.AddMonths(1);
    }

    /// <summary>
    /// STEP 6 — Create 48 empty cells pre-populated with their Month/WeekNumber labels.
    /// </summary>
    private static List<WeekCellDto> BuildEmptyGrid()
    {
        var cells = new List<WeekCellDto>(48);
        for (int m = 1; m <= 12; m++)
        {
            for (int w = 1; w <= 4; w++)
            {
                cells.Add(new WeekCellDto
                {
                    Month      = m,
                    WeekNumber = w,
                    Status     = "Empty"
                });
            }
        }
        return cells;
    }

    /// <summary>
    /// Calculate the fiscal year start date based on the earliest PPM start date.
    /// The fiscal year starts from the month of the earliest start date.
    /// For example, if earliest start is 15-Aug-2026, then:
    /// - FY 2026 starts from August 2026
    /// - FY 2027 starts from August 2027
    /// </summary>
    private static DateTime GetFiscalYearStart(DateTime earliestStartDate, int fiscalYear)
    {
        // Calculate the fiscal year start based on the fiscal year number
        // The fiscal year always starts in the same month as the earliest start date
        // For example, if earliest start is August 2026:
        // - FY 2026 = August 2026 to July 2027
        // - FY 2027 = August 2027 to July 2028
        
        // Calculate the base year for this fiscal year
        // If fiscal year is 2026 and earliest start is in 2026, use 2026
        // If fiscal year is 2026 and earliest start is in 2025, use 2026
        int baseYear = fiscalYear;
        
        // Create fiscal year start using the fiscal year number and earliest start month
        // Start from the first day of the month to ensure consistent quarter calculations
        return new DateTime(baseYear, earliestStartDate.Month, 1);
    }

    /// <summary>
    /// Calculate the fiscal month (1-12) for a given date based on fiscal year start.
    /// </summary>
    private static int GetFiscalMonth(DateTime date, DateTime fiscalYearStart)
    {
        int monthsDifference = (date.Year - fiscalYearStart.Year) * 12 + (date.Month - fiscalYearStart.Month);
        return (monthsDifference % 12) + 1;
    }

    /// <summary>
    /// Calculate the week number within a month (1-4) for a given date.
    /// </summary>
    private static int GetFiscalWeek(DateTime date)
    {
        return (int)Math.Ceiling(date.Day / 7.0);
    }

    /// <summary>
    /// Generate all run dates that fall within the fiscal year period.
    /// </summary>
    private static List<DateTime> GenerateRunDatesForFiscalYear(PpmPlan plan, DateTime fiscalYearStart, DateTime fiscalYearEnd)
    {
        var dates = new List<DateTime>();
        DateTime cursor = plan.StartDate;

        // Safety guard — avoid infinite loops on bad data
        int maxIterations = 500;
        int iterations = 0;

        while (cursor < fiscalYearEnd && iterations < maxIterations)
        {
            iterations++;

            // Only collect dates that fall within the fiscal year
            if (cursor >= fiscalYearStart && cursor < fiscalYearEnd)
            {
                // Respect EndDate if set
                if (plan.EndDate.HasValue && cursor > plan.EndDate.Value)
                    break;

                dates.Add(cursor);
            }

            // Advance
            cursor = Advance(cursor, plan.FrequencyType, plan.FrequencyInterval);
        }

        return dates;
    }

    /// <summary>
    /// Build a 48-cell grid based on fiscal year, with each cell containing both fiscal and actual calendar information.
    /// </summary>
    private static List<WeekCellDto> BuildFiscalGrid(DateTime fiscalYearStart)
    {
        var cells = new List<WeekCellDto>(48);
        
        for (int fiscalMonth = 1; fiscalMonth <= 12; fiscalMonth++)
        {
            for (int fiscalWeek = 1; fiscalWeek <= 4; fiscalWeek++)
            {
                // Calculate the actual calendar date for this fiscal cell
                DateTime cellDate = fiscalYearStart
                    .AddMonths(fiscalMonth - 1)
                    .AddDays((fiscalWeek - 1) * 7);

                cells.Add(new WeekCellDto
                {
                    Month = fiscalMonth,
                    WeekNumber = fiscalWeek,
                    ActualMonth = cellDate.Month,
                    ActualWeekNumber = GetFiscalWeek(cellDate),
                    Status = "Empty"
                });
            }
        }
        
        return cells;
    }

    /// <summary>
    /// Generate all run dates that fall within the fiscal year period,
    /// respecting frequency hierarchy to skip overlapped months.
    /// </summary>
    private static List<DateTime> GenerateRunDatesForFiscalYearWithOverlapCheck(
        PpmPlan plan, 
        DateTime fiscalYearStart, 
        DateTime fiscalYearEnd,
        HashSet<string> reservedMonths)
    {
        var dates = new List<DateTime>();
        DateTime cursor = plan.StartDate;

        // Safety guard — avoid infinite loops on bad data
        int maxIterations = 500;
        int iterations = 0;

        while (cursor < fiscalYearEnd && iterations < maxIterations)
        {
            iterations++;

            // Only collect dates that fall within the fiscal year
            if (cursor >= fiscalYearStart && cursor < fiscalYearEnd)
            {
                // Respect EndDate if set
                if (plan.EndDate.HasValue && cursor > plan.EndDate.Value)
                    break;

                // ── FREQUENCY HIERARCHY: Skip if month already reserved by higher priority frequency ──
                string monthKey = $"{cursor.Year}-{cursor.Month:00}";
                if (reservedMonths.Contains(monthKey))
                {
                    // Skip this occurrence - month already taken by higher priority frequency
                    cursor = Advance(cursor, plan.FrequencyType, plan.FrequencyInterval);
                    continue;
                }

                dates.Add(cursor);

                // ── FREQUENCY HIERARCHY: Reserve this month for this frequency ──
                reservedMonths.Add(monthKey);
            }

            // Advance
            cursor = Advance(cursor, plan.FrequencyType, plan.FrequencyInterval);
        }

        return dates;
    }

    /// <summary>
    /// Get frequency priority for hierarchy processing.
    /// Higher priority frequencies are processed first to reserve their months.
    /// Priority: 12M (highest) > 6M > 3M > 1M (lowest)
    /// </summary>
    private static int GetFrequencyPriority(string frequencyType)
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
}
