using BlazorApp1.Data;
using BlazorApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Services;

public class PpmWorkOrderService
{
    private readonly IDbContextFactory<CafmDbContext> _dbFactory;
    private readonly PpmService _ppmService;

    public PpmWorkOrderService(IDbContextFactory<CafmDbContext> dbFactory, PpmService ppmService)
    {
        _dbFactory = dbFactory;
        _ppmService = ppmService;
    }

    public async Task<PpmWorkOrderGenerationResult> GenerateWorkOrdersAsync(
        List<int> ppmPlanIds, 
        PpmWorkOrderConfig config)
    {
        var result = new PpmWorkOrderGenerationResult();

        using var context = _dbFactory.CreateDbContext();
        using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            // Fetch PPM Plans with related data
            var ppmPlans = await context.PpmPlans
                .Include(p => p.Asset)
                .Include(p => p.Location)
                .Include(p => p.Building)
                .Include(p => p.Floor)
                .Include(p => p.Room)
                .Where(p => ppmPlanIds.Contains(p.Id) && p.IsActive)
                .ToListAsync();

            if (ppmPlans.Count == 0)
            {
                result.Success = false;
                result.ErrorMessage = "No active PPM plans found for the selected IDs.";
                return result;
            }

            foreach (var plan in ppmPlans)
            {
                try
                {
                    // Create Work Order
                    var workOrder = new WorkOrder
                    {
                        TaskNumber = await GenerateTaskNumberAsync(context),
                        TaskId = Guid.NewGuid().ToString(),
                        LoggedBy = "PPM System",
                        ReportedDate = DateTime.Now,
                        CreatedTime = DateTime.Now,
                        
                        // Title and Description
                        Description = $"PPM - {plan.Asset?.AssetName ?? "Asset"} - {plan.Title}",
                        
                        // Type and Status
                        TaskType = "Maintenance",
                        ServType = "PPM",
                        ServiceType = "PPM",
                        Status = "Open",
                        Priority = "Medium",
                        LevelOfCompletion = "New Work Order",
                        
                        // Asset and Location Hierarchy
                        AssetId = plan.AssetId,
                        AssetCode = plan.Asset?.AssetCode ?? string.Empty,
                        AssetName = plan.Asset?.AssetName ?? string.Empty,
                        LocationId = plan.LocationId,
                        BuildingId = plan.BuildingId,
                        FloorId = plan.FloorId,
                        RoomId = plan.RoomId,
                        
                        // Schedule Time
                        ScheduledDate = plan.NextRunDate.Date.Add(config.ScheduleTime),
                        ReportedTime = DateTime.Now,
                        
                        // SLA Calculation
                        RespondDueTime = plan.NextRunDate.Date.Add(config.ScheduleTime).AddHours(config.RespondHours),
                        AttendDueTime = plan.NextRunDate.Date.Add(config.ScheduleTime).AddHours(config.AttendHours),
                        ResolveDueTime = plan.NextRunDate.Date.Add(config.ScheduleTime).AddDays(config.ResolveDays),
                        
                        // SLA Status
                        RespondStatus = "PENDING",
                        AttendStatus = "PENDING",
                        ResolveStatus = "PENDING"
                    };

                    context.WorkOrders.Add(workOrder);
                    await context.SaveChangesAsync();

                    // Update PPM Plan
                    plan.LastRunDate = plan.NextRunDate;
                    plan.NextRunDate = _ppmService.CalculateNextRunDate(plan);
                    context.PpmPlans.Update(plan);

                    result.CreatedWorkOrders.Add(workOrder);
                }
                catch (Exception ex)
                {
                    result.FailedPlans.Add((plan.Id, ex.Message));
                }
            }

            await context.SaveChangesAsync();
            await transaction.CommitAsync();

            result.Success = result.FailedPlans.Count == 0;
            result.SuccessCount = result.CreatedWorkOrders.Count;
            result.FailureCount = result.FailedPlans.Count;

            return result;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            result.Success = false;
            result.ErrorMessage = $"Transaction failed: {ex.Message}";
            return result;
        }
    }

    private async Task<string> GenerateTaskNumberAsync(CafmDbContext context)
    {
        var lastTask = await context.WorkOrders
            .OrderByDescending(w => w.Id)
            .FirstOrDefaultAsync();

        int nextNumber = 1;
        if (lastTask != null && !string.IsNullOrEmpty(lastTask.TaskNumber))
        {
            var parts = lastTask.TaskNumber.Split('-');
            if (parts.Length > 1 && int.TryParse(parts[1], out int lastNum))
            {
                nextNumber = lastNum + 1;
            }
        }

        return $"WO-{nextNumber:D6}";
    }

    public async Task<List<WorkOrder>> GetWorkOrdersByPpmAsync(int ppmPlanId)
    {
        using var context = _dbFactory.CreateDbContext();
        
        var plan = await context.PpmPlans
            .Include(p => p.Asset)
            .FirstOrDefaultAsync(p => p.Id == ppmPlanId);

        if (plan == null) return new List<WorkOrder>();

        return await context.WorkOrders
            .Where(w => w.AssetId == plan.AssetId && w.ServType == "PPM")
            .OrderByDescending(w => w.ScheduledDate)
            .Take(10)
            .ToListAsync();
    }
}

public class PpmWorkOrderGenerationResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public int SuccessCount { get; set; }
    public int FailureCount { get; set; }
    public List<WorkOrder> CreatedWorkOrders { get; set; } = new();
    public List<(int PlanId, string Error)> FailedPlans { get; set; } = new();
}
