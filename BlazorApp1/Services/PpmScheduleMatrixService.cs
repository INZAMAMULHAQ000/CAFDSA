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
    /// </summary>
    public async Task<List<YearScheduleRowDto>> GenerateYearMatrixAsync(int year)
    {
        // STEP 3 — Fetch all active PpmPlans with Asset details
        using var context = await _dbFactory.CreateDbContextAsync();

        var plans = await context.PpmPlans
            .Where(p => p.IsActive)
            .Include(p => p.Asset)
            .OrderBy(p => p.Asset != null ? p.Asset.AssetCode : string.Empty)
            .ToListAsync();

        var result = new List<YearScheduleRowDto>();

        foreach (var plan in plans)
        {
            // STEP 4 — Generate all run dates that fall within `year`
            // Uses frequency type (1M, 3M, 6M, 12M) to calculate correct intervals
            var runDates = GenerateRunDates(plan, year);

            // STEP 6 — Build the 48-cell grid (all empty by default)
            var weeks = BuildEmptyGrid();

            // STEP 5 + 6 — Map each run date → week slot index → apply status rules
            DateTime today = DateTime.Today;

            foreach (var date in runDates)
            {
                int month = date.Month;                          // 1–12
                int week  = (int)Math.Ceiling(date.Day / 7.0);  // 1–5
                if (week > 4) week = 4;                         // clamp to W4

                int index = (month - 1) * 4 + (week - 1);      // 0–47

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
            }

            // STEP 7 — Build final row
            result.Add(new YearScheduleRowDto
            {
                AssetId   = plan.AssetId,
                AssetName = plan.Asset?.AssetName ?? $"Asset #{plan.AssetId}",
                AssetCode = plan.Asset?.AssetCode ?? string.Empty,
                Frequency = plan.FrequencyType,
                Weeks     = weeks
            });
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
}
