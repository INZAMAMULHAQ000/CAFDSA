using BlazorApp1.Data;
using BlazorApp1.Models;
using BlazorApp1.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Services;

public class PpmService
{
    private readonly IDbContextFactory<CafmDbContext> _dbFactory;

    public PpmService(IDbContextFactory<CafmDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<List<PpmPlan>> GetPlansAsync()
    {
        using var context = _dbFactory.CreateDbContext();
        return await context.PpmPlans
            .Include(p => p.Location)
            .Include(p => p.Asset)
            .ToListAsync();
    }

    public async Task SavePlanAsync(PpmPlan plan)
    {
        using var context = _dbFactory.CreateDbContext();

        plan.NextRunDate = CalculateNextRunDate(plan);

        if (plan.Id == 0)
        {
            context.PpmPlans.Add(plan);
        }
        else
        {
            context.PpmPlans.Update(plan);
        }

        await context.SaveChangesAsync();
    }

    public DateTime CalculateNextRunDate(PpmPlan plan)
    {
        DateTime baseDate = plan.LastRunDate ?? plan.StartDate;
        DateTime nextDate = baseDate;

        switch (plan.FrequencyType)
        {
            case "1M":
                nextDate = baseDate.AddMonths(1);
                break;

            case "3M":
                nextDate = baseDate.AddMonths(3);
                break;

            case "6M":
                nextDate = baseDate.AddMonths(6);
                break;

            case "12M":
                nextDate = baseDate.AddMonths(12);
                break;
        }

        // Final validation: NextRunDate must be >= today
        if (nextDate < DateTime.Today)
        {
            // If it's still in the past, adjust it to the next valid occurrence after today
            while (nextDate < DateTime.Today)
            {
                switch (plan.FrequencyType)
                {
                    case "1M":
                        nextDate = nextDate.AddMonths(1);
                        break;
                    case "3M":
                        nextDate = nextDate.AddMonths(3);
                        break;
                    case "6M":
                        nextDate = nextDate.AddMonths(6);
                        break;
                    case "12M":
                        nextDate = nextDate.AddMonths(12);
                        break;
                }
            }
        }

        return nextDate;
    }

    public async Task<List<PpmScheduleItem>> GetPpmScheduleAsync(int planId, int month, int year)
    {
        using var context = _dbFactory.CreateDbContext();
        var plan = await context.PpmPlans
            .Include(p => p.Asset)
            .Include(p => p.Location)
            .FirstOrDefaultAsync(p => p.Id == planId);

        if (plan == null) return new List<PpmScheduleItem>();

        var schedule = new List<PpmScheduleItem>();
        DateTime monthStart = new DateTime(year, month, 1);
        DateTime monthEnd = monthStart.AddMonths(1).AddDays(-1);

        // Calculate occurrences starting from StartDate
        DateTime current = plan.StartDate;
        
        // Safety check to avoid infinite loop
        if (plan.FrequencyInterval <= 0) return schedule;

        while (current <= monthEnd)
        {
            if (plan.EndDate != null && current > plan.EndDate) break;

            if (current >= monthStart)
            {
                schedule.Add(new PpmScheduleItem
                {
                    Date = current,
                    IsScheduled = true,
                    Status = "Upcoming"
                });
            }

            // Advance based on frequency
            current = AdvanceDate(current, plan);
        }

        // Fetch Work Orders for this asset in this month
        var workOrders = await context.WorkOrders
            .Where(w => w.AssetId == plan.AssetId)
            .Where(w => w.ReportedDate >= monthStart && w.ReportedDate <= monthEnd)
            .ToListAsync();

        foreach (var item in schedule)
        {
            var wo = workOrders.FirstOrDefault(w => w.ReportedDate?.Date == item.Date.Date);
            if (wo != null)
            {
                item.WorkOrderId = wo.Id;
                item.WorkOrderNumber = wo.TaskNumber;
                item.Status = (wo.Status == "Closed" || wo.Status == "Completed") ? "Completed" : "Scheduled";
            }
            else if (item.Date < DateTime.Today)
            {
                item.Status = "Missed";
            }
            else
            {
                item.Status = "Upcoming";
            }
        }

        return schedule;
    }

    public DateTime AdvanceDate(DateTime current, PpmPlan plan)
    {
        switch (plan.FrequencyType)
        {
            case "1M":
                return current.AddMonths(1);
            case "3M":
                return current.AddMonths(3);
            case "6M":
                return current.AddMonths(6);
            case "12M":
                return current.AddMonths(12);
            default:
                return current.AddYears(100);
        }
    }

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
            .ToListAsync();
        
        // Get job plans for this asset
        var jobPlans = await context.JobPlans
            .Where(jp => jp.AssetId == assetId)
            .Include(jp => jp.Steps)
            .ToListAsync();
        
        var summary = new AssetPpmSummaryDto
        {
            AssetId = asset.Id,
            AssetCode = asset.AssetCode ?? "",
            AssetName = asset.AssetName ?? ""
        };
        
        foreach (var plan in plans)
        {
            // Calculate all scheduled dates for this PPM plan (from start date to 12 months ahead)
            var occurrenceDates = CalculateOccurrenceDates(plan, plan.StartDate, plan.StartDate.AddMonths(12));
            
            // Count work orders that match this PPM plan's scheduled dates
            var scheduledDateSet = occurrenceDates.Select(d => d.Date).ToHashSet();
            var woCount = await context.WorkOrders
                .CountAsync(w => w.AssetId == assetId && 
                               w.ServType == "PPM" &&
                               w.ScheduledDate.HasValue &&
                               scheduledDateSet.Contains(w.ScheduledDate.Value.Date));
            
            // Find matching job plan by frequency
            var jobPlan = jobPlans.FirstOrDefault(jp => jp.Frequency == plan.FrequencyType);
            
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
                JobPlanStepCount = jobPlan?.Steps?.Count ?? 0,
                OccurrenceDates = occurrenceDates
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
    /// Calculate actual occurrence dates for a PPM plan within a date range
    /// </summary>
    private List<DateTime> CalculateOccurrenceDates(PpmPlan plan, DateTime startDate, DateTime endDate)
    {
        var dates = new List<DateTime>();
        var currentDate = plan.StartDate;
        
        // Move to first occurrence on or after startDate
        while (currentDate < startDate)
        {
            currentDate = AdvanceDate(currentDate, plan);
        }
        
        // Generate occurrences within the range
        while (currentDate <= endDate)
        {
            dates.Add(currentDate);
            currentDate = AdvanceDate(currentDate, plan);
        }
        
        return dates;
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
}
