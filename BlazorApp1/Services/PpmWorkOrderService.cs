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

            // ── FREQUENCY HIERARCHY: Group plans by asset and sort by frequency priority ──
            // Priority: 12M (highest) > 6M > 3M > 1M (lowest)
            var plansByAsset = ppmPlans
                .GroupBy(p => p.AssetId)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(p => GetFrequencyPriority(p.FrequencyType)).ToList()
                );

            // ── OPTIMIZATION: Pre-fetch all job plans for these assets ──
            var assetIds = ppmPlans.Select(p => p.AssetId).Distinct().ToList();
            var jobPlansDict = await context.JobPlans
                .Include(jp => jp.Steps)
                .Where(jp => assetIds.Contains(jp.AssetId))
                .ToListAsync()
                .ContinueWith(t => t.Result
                    .GroupBy(jp => $"{jp.AssetId}_{jp.Frequency.Trim().ToUpper()}")
                    .ToDictionary(g => g.Key, g => g.First()));

            // ── OPTIMIZATION: Pre-fetch existing work orders to avoid duplicates ──
            DateTime generationUntil = config.GenerateUntilDate ?? DateTime.Today.AddMonths(config.GenerationMonths);
            DateTime earliestDate = ppmPlans.Min(p => p.StartDate);
            
            var existingWorkOrders = await context.WorkOrders
                .Where(w => assetIds.Contains(w.AssetId ?? 0) && 
                           w.ServType == "PPM" && 
                           w.ScheduledDate.HasValue &&
                           w.ScheduledDate.Value >= earliestDate &&
                           w.ScheduledDate.Value <= generationUntil)
                .Select(w => new { w.AssetId, Date = w.ScheduledDate.Value.Date })
                .ToListAsync()
                .ContinueWith(t => t.Result
                    .Select(w => $"{w.AssetId}_{w.Date:yyyy-MM-dd}")
                    .ToHashSet());

            // ── FREQUENCY HIERARCHY: Track reserved months per asset ──
            // This prevents lower frequencies from overlapping with higher frequencies
            var reservedMonthsByAsset = new Dictionary<int, HashSet<string>>();

            // ── OPTIMIZATION: Get last task number once ──
            var lastTask = await context.WorkOrders
                .OrderByDescending(w => w.Id)
                .Select(w => w.TaskNumber)
                .FirstOrDefaultAsync();

            int nextTaskNumber = 1;
            if (!string.IsNullOrEmpty(lastTask))
            {
                var parts = lastTask.Split('-');
                if (parts.Length > 1 && int.TryParse(parts[1], out int lastNum))
                {
                    nextTaskNumber = lastNum + 1;
                }
            }

            // ── OPTIMIZATION: Batch insert work orders ──
            var workOrdersToAdd = new List<WorkOrder>();
            var workOrderStepsToAdd = new List<WorkOrderStep>();

            // Process plans grouped by asset, respecting frequency hierarchy
            foreach (var assetPlans in plansByAsset.Values)
            {
                foreach (var plan in assetPlans)
                {
                    try
                    {
                        // Initialize reserved months tracking for this asset
                        if (!reservedMonthsByAsset.ContainsKey(plan.AssetId))
                        {
                            reservedMonthsByAsset[plan.AssetId] = new HashSet<string>();
                        }

                        DateTime startSearchingFrom = config.GenerateFromDate ?? plan.NextRunDate;
                        if (plan.StartDate < startSearchingFrom && config.GenerateFromDate == null)
                        {
                            startSearchingFrom = plan.StartDate;
                        }

                        DateTime currentOccurrence = plan.StartDate;
                        while (currentOccurrence < startSearchingFrom)
                        {
                            currentOccurrence = _ppmService.AdvanceDate(currentOccurrence, plan);
                        }

                        // Get job plan once per PPM plan
                        string freq = (plan.FrequencyType ?? "").Trim().ToUpper();
                        string jobPlanKey = $"{plan.AssetId}_{freq}";
                        jobPlansDict.TryGetValue(jobPlanKey, out var jobPlan);

                        int safetyCounter = 0;
                        
                        while (currentOccurrence <= generationUntil && safetyCounter < 100)
                        {
                            safetyCounter++;

                            // ── FREQUENCY HIERARCHY: Skip if month already reserved by higher priority frequency ──
                            string monthKey = $"{currentOccurrence.Year}-{currentOccurrence.Month:00}";
                            if (reservedMonthsByAsset[plan.AssetId].Contains(monthKey))
                            {
                                // Skip this occurrence - month already taken by higher priority frequency
                                currentOccurrence = _ppmService.AdvanceDate(currentOccurrence, plan);
                                continue;
                            }

                            // Check if work order exists using pre-fetched data
                            string woKey = $"{plan.AssetId}_{currentOccurrence.Date:yyyy-MM-dd}";
                            if (!existingWorkOrders.Contains(woKey))
                            {
                                var workOrder = new WorkOrder
                            {
                                TaskNumber = $"WO-{nextTaskNumber++:D6}",
                                TaskId = Guid.NewGuid().ToString(),
                                LoggedBy = "PPM System",
                                ReportedDate = DateTime.Now,
                                CreatedTime = DateTime.Now,
                                Description = $"PPM - {plan.Asset?.AssetName ?? "Asset"} - {plan.Title}",
                                TaskType = "Maintenance",
                                ServType = "PPM",
                                ServiceType = "PPM",
                                Status = currentOccurrence.Date <= DateTime.Today ? "Open" : "Scheduled",
                                Priority = "Medium",
                                LevelOfCompletion = "New Work Order",
                                AssetId = plan.AssetId,
                                AssetCode = plan.Asset?.AssetCode ?? string.Empty,
                                AssetName = plan.Asset?.AssetName ?? string.Empty,
                                LocationId = plan.LocationId,
                                BuildingId = plan.BuildingId,
                                FloorId = plan.FloorId,
                                RoomId = plan.RoomId,
                                ScheduledDate = currentOccurrence.Date.Add(config.ScheduleTime),
                                ReportedTime = DateTime.Now,
                                RespondDueTime = currentOccurrence.Date.Add(config.ScheduleTime).AddHours(config.RespondHours),
                                AttendDueTime = currentOccurrence.Date.Add(config.ScheduleTime).AddHours(config.AttendHours),
                                ResolveDueTime = currentOccurrence.Date.Add(config.ScheduleTime).AddDays(config.ResolveDays),
                                RespondStatus = "PENDING",
                                AttendStatus = "PENDING",
                                ResolveStatus = "PENDING"
                            };

                            workOrdersToAdd.Add(workOrder);
                            
                            existingWorkOrders.Add(woKey); // Prevent duplicates in same batch
                            
                            // ── FREQUENCY HIERARCHY: Reserve this month for this frequency ──
                            reservedMonthsByAsset[plan.AssetId].Add(monthKey);
                        }

                        plan.LastRunDate = currentOccurrence;
                        currentOccurrence = _ppmService.AdvanceDate(currentOccurrence, plan);
                        
                        if (plan.EndDate != null && currentOccurrence > plan.EndDate)
                            break;
                    }

                    plan.NextRunDate = currentOccurrence;
                    context.PpmPlans.Update(plan);
                }
                catch (Exception ex)
                {
                    result.FailedPlans.Add((plan.Id, ex.Message));
                }
            }
            }

            // ── OPTIMIZATION: Bulk insert work orders ──
            var workOrderJobPlanMap = new Dictionary<WorkOrder, int>(); // Track which WO needs which job plan
            
            if (workOrdersToAdd.Any())
            {
                // Mark work orders that need job plan steps
                foreach (var wo in workOrdersToAdd)
                {
                    string freq = "";
                    if (wo.Description?.Contains("1M") == true) freq = "1M";
                    else if (wo.Description?.Contains("3M") == true) freq = "3M";
                    else if (wo.Description?.Contains("6M") == true) freq = "6M";
                    else if (wo.Description?.Contains("12M") == true) freq = "12M";
                    
                    if (!string.IsNullOrEmpty(freq))
                    {
                        string jobPlanKey = $"{wo.AssetId}_{freq}";
                        if (jobPlansDict.TryGetValue(jobPlanKey, out var jp))
                        {
                            workOrderJobPlanMap[wo] = jp.JobPlanId;
                        }
                    }
                }
                
                context.WorkOrders.AddRange(workOrdersToAdd);
                await context.SaveChangesAsync(); // Get IDs

                // Now add steps for work orders that have job plans
                foreach (var kvp in workOrderJobPlanMap)
                {
                    var wo = kvp.Key;
                    var jobPlanId = kvp.Value;
                    
                    var jobPlan = jobPlansDict.Values.FirstOrDefault(jp => jp.JobPlanId == jobPlanId);
                    if (jobPlan != null && jobPlan.Steps.Any())
                    {
                        foreach (var step in jobPlan.Steps.OrderBy(s => s.StepNumber))
                        {
                            workOrderStepsToAdd.Add(new WorkOrderStep
                            {
                                WorkOrderId = wo.Id,
                                StepNumber = step.StepNumber,
                                Description = step.Description,
                                Status = "Pending"
                            });
                        }
                    }
                }

                if (workOrderStepsToAdd.Any())
                {
                    context.WorkOrderSteps.AddRange(workOrderStepsToAdd);
                }
            }

            await context.SaveChangesAsync();
            await transaction.CommitAsync();

            result.Success = result.FailedPlans.Count == 0;
            result.CreatedWorkOrders = workOrdersToAdd;
            result.SuccessCount = workOrdersToAdd.Count;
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

    /// <summary>
    /// Get frequency priority for hierarchy processing
    /// Higher priority frequencies are processed first to reserve their months
    /// Priority: 12M (highest) > 6M > 3M > 1M (lowest)
    /// </summary>
    private int GetFrequencyPriority(string frequencyType)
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
