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
                    DateTime generationUntil = config.GenerateUntilDate ?? DateTime.Today.AddMonths(config.GenerationMonths);
                    
                    // Determine where to start. If GenerateFromDate is set, use it.
                    // Otherwise, we might want to check from StartDate to fill gaps, 
                    // but usually, we start from NextRunDate.
                    // To fix the "missing few things" issue, we'll start from the earliest of 
                    // StartDate or GenerateFromDate.
                    DateTime startSearchingFrom = config.GenerateFromDate ?? plan.NextRunDate;
                    if (plan.StartDate < startSearchingFrom && config.GenerateFromDate == null)
                    {
                        // If no explicit from date, but start date is earlier than next run, 
                        // maybe we missed some? Let's check from StartDate.
                        startSearchingFrom = plan.StartDate;
                    }

                    DateTime currentOccurrence = plan.StartDate;
                    // Advance currentOccurrence until it is >= startSearchingFrom
                    while (currentOccurrence < startSearchingFrom)
                    {
                        currentOccurrence = _ppmService.AdvanceDate(currentOccurrence, plan);
                    }

                    // Safety counter to prevent infinite loops
                    int safetyCounter = 0;
                    
                    while (currentOccurrence <= generationUntil && safetyCounter < 100)
                    {
                        safetyCounter++;

                        // Check if a work order already exists for this plan/asset on this date
                        // This prevents duplicates if generation is run twice
                        bool exists = await context.WorkOrders
                            .AnyAsync(w => w.AssetId == plan.AssetId && 
                                          w.ServType == "PPM" && 
                                          w.ScheduledDate.HasValue &&
                                          w.ScheduledDate.Value.Date == currentOccurrence.Date);

                        if (!exists)
                        {
                            // ── PHASE 5: FETCH JOB PLAN FOR AUTO-ATTACH ──
                            // We fetch it here once per occurrence, or we could fetch it outside the loop if we want to optimize.
                            // Since frequency doesn't change per occurrence, we can fetch it once per plan.
                            string freq = (plan.FrequencyType ?? "").Trim().ToUpper();
                            var jobPlan = await context.JobPlans
                                .Include(jp => jp.Steps)
                                .FirstOrDefaultAsync(jp => jp.AssetId == plan.AssetId && jp.Frequency.Trim() == freq);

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
                                // If the date is today or earlier, set to Open, otherwise Scheduled
                                Status = currentOccurrence.Date <= DateTime.Today ? "Open" : "Scheduled",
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
                                ScheduledDate = currentOccurrence.Date.Add(config.ScheduleTime),
                                ReportedTime = DateTime.Now,
                                
                                // SLA Calculation
                                RespondDueTime = currentOccurrence.Date.Add(config.ScheduleTime).AddHours(config.RespondHours),
                                AttendDueTime = currentOccurrence.Date.Add(config.ScheduleTime).AddHours(config.AttendHours),
                                ResolveDueTime = currentOccurrence.Date.Add(config.ScheduleTime).AddDays(config.ResolveDays),
                                
                                // SLA Status
                                RespondStatus = "PENDING",
                                AttendStatus = "PENDING",
                                ResolveStatus = "PENDING"
                            };

                            context.WorkOrders.Add(workOrder);
                            await context.SaveChangesAsync(); // Need to save to get ID

                            // ── PHASE 5: COPY STEPS TO WorkOrderSteps ──
                            if (jobPlan != null && jobPlan.Steps.Any())
                            {
                                foreach (var step in jobPlan.Steps.OrderBy(s => s.StepNumber))
                                {
                                    var woStep = new WorkOrderStep
                                    {
                                        WorkOrderId = workOrder.Id,
                                        StepNumber = step.StepNumber,
                                        Description = step.Description,
                                        Status = "Pending"
                                    };
                                    context.WorkOrderSteps.Add(woStep);
                                }
                                await context.SaveChangesAsync();
                            }

                            result.CreatedWorkOrders.Add(workOrder);
                        }

                        // Prepare for next occurrence
                        plan.LastRunDate = currentOccurrence;
                        currentOccurrence = _ppmService.AdvanceDate(currentOccurrence, plan);
                        
                        // Break if we passed the end date of the plan
                        if (plan.EndDate != null && currentOccurrence > plan.EndDate)
                            break;
                    }

                    // Update PPM Plan with the last calculated next run date
                    plan.NextRunDate = currentOccurrence;
                    context.PpmPlans.Update(plan);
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

    /// <summary>
    /// Attaches job plan steps to an existing work order based on asset and frequency
    /// </summary>
    public async Task<(bool Success, string Message, int StepsAdded)> AttachJobPlanToWorkOrderAsync(int workOrderId)
    {
        using var context = _dbFactory.CreateDbContext();
        
        // Load work order with asset
        var workOrder = await context.WorkOrders
            .Include(w => w.Asset)
            .Include(w => w.WorkOrderSteps)
            .FirstOrDefaultAsync(w => w.Id == workOrderId);

        if (workOrder == null)
            return (false, "Work order not found.", 0);

        if (workOrder.AssetId == null)
            return (false, "Work order has no asset assigned.", 0);

        // Determine frequency from work order description or scheduled date
        string? frequency = ExtractFrequencyFromWorkOrder(workOrder);
        
        if (string.IsNullOrEmpty(frequency))
            return (false, "Could not determine frequency for this work order.", 0);

        // Find matching job plan
        var jobPlan = await context.JobPlans
            .Include(jp => jp.Steps)
            .FirstOrDefaultAsync(jp => jp.AssetId == workOrder.AssetId && 
                                      jp.Frequency.Trim().ToUpper() == frequency.Trim().ToUpper());

        if (jobPlan == null)
            return (false, $"No job plan found for asset {workOrder.AssetCode} with frequency {frequency}.", 0);

        if (!jobPlan.Steps.Any())
            return (false, $"Job plan exists but has no steps defined.", 0);

        // Clear existing steps if any
        if (workOrder.WorkOrderSteps.Any())
        {
            context.WorkOrderSteps.RemoveRange(workOrder.WorkOrderSteps);
            await context.SaveChangesAsync();
        }

        // Copy job plan steps to work order
        foreach (var step in jobPlan.Steps.OrderBy(s => s.StepNumber))
        {
            var woStep = new WorkOrderStep
            {
                WorkOrderId = workOrder.Id,
                StepNumber = step.StepNumber,
                Description = step.Description,
                Status = "Pending"
            };
            context.WorkOrderSteps.Add(woStep);
        }

        await context.SaveChangesAsync();

        return (true, $"Successfully attached {jobPlan.Steps.Count} steps from job plan.", jobPlan.Steps.Count);
    }

    /// <summary>
    /// Extract frequency from work order (looks in description or tries to match with PPM plan)
    /// </summary>
    private string? ExtractFrequencyFromWorkOrder(WorkOrder workOrder)
    {
        // Try to find PPM plan for this asset
        using var context = _dbFactory.CreateDbContext();
        
        var ppmPlan = context.PpmPlans
            .Where(p => p.AssetId == workOrder.AssetId && p.IsActive)
            .FirstOrDefault();

        if (ppmPlan != null && !string.IsNullOrEmpty(ppmPlan.FrequencyType))
            return ppmPlan.FrequencyType.Trim().ToUpper();

        // Fallback: try to extract from description
        var desc = workOrder.Description?.ToUpper() ?? "";
        if (desc.Contains("1M") || desc.Contains("MONTHLY")) return "1M";
        if (desc.Contains("3M") || desc.Contains("QUARTERLY")) return "3M";
        if (desc.Contains("6M") || desc.Contains("SEMI-ANNUAL")) return "6M";
        if (desc.Contains("12M") || desc.Contains("ANNUAL") || desc.Contains("YEARLY")) return "12M";

        return null;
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
