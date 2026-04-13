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
            case "Daily":
                nextDate = baseDate.AddDays(plan.FrequencyInterval);
                break;

            case "Weekly":
                if (Enum.TryParse<DayOfWeek>(plan.DayOfWeek, out var targetDay))
                {
                    // Find next matching DayOfWeek
                    int daysUntilNext = ((int)targetDay - (int)baseDate.DayOfWeek + 7) % 7;
                    if (daysUntilNext == 0 && plan.LastRunDate != null) daysUntilNext = 7;
                    
                    nextDate = baseDate.AddDays(daysUntilNext);
                    
                    // If it's not the first run, we apply the interval in weeks
                    if (plan.LastRunDate != null && plan.FrequencyInterval > 1)
                    {
                         nextDate = nextDate.AddDays((plan.FrequencyInterval - 1) * 7);
                    }
                }
                break;

            case "Monthly":
                int day = plan.DayOfMonth ?? 1;
                // Move to the month of baseDate
                try 
                {
                    nextDate = new DateTime(baseDate.Year, baseDate.Month, Math.Min(day, DateTime.DaysInMonth(baseDate.Year, baseDate.Month)));
                }
                catch 
                {
                    nextDate = baseDate;
                }

                // If nextDate is in the past compared to baseDate (or same day and we already ran), move forward by interval
                if (nextDate <= baseDate)
                {
                    nextDate = nextDate.AddMonths(plan.FrequencyInterval);
                    nextDate = new DateTime(nextDate.Year, nextDate.Month, Math.Min(day, DateTime.DaysInMonth(nextDate.Year, nextDate.Month)));
                }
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
                    case "Daily":
                        nextDate = nextDate.AddDays(plan.FrequencyInterval);
                        break;
                    case "Weekly":
                        nextDate = nextDate.AddDays(plan.FrequencyInterval * 7);
                        break;
                    case "Monthly":
                        nextDate = nextDate.AddMonths(plan.FrequencyInterval);
                        int day = plan.DayOfMonth ?? 1;
                        nextDate = new DateTime(nextDate.Year, nextDate.Month, Math.Min(day, DateTime.DaysInMonth(nextDate.Year, nextDate.Month)));
                        break;
                }
            }
        }

        return nextDate;
    }
}
