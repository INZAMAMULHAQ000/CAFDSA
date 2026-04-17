using BlazorApp1.Data;
using BlazorApp1.Models;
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

    private DateTime AdvanceDate(DateTime current, PpmPlan plan)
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
}
