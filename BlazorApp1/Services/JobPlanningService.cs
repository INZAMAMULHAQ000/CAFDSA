using BlazorApp1.Models;
using BlazorApp1.Data;
using Microsoft.EntityFrameworkCore;
using MiniExcelLibs;

namespace BlazorApp1.Services;

public class JobPlanningService
{
    private readonly IDbContextFactory<CafmDbContext> _dbContextFactory;

    public JobPlanningService(IDbContextFactory<CafmDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<List<BulkJobPlanDto>> ParseJobPlanExcelAsync(Stream excelStream)
    {
        var results = new List<BulkJobPlanDto>();

        try
        {
            var rows = await excelStream.QueryAsync(useHeaderRow: true);
            foreach (IDictionary<string, object> row in rows)
            {
                string? GetValue(params string[] keys)
                {
                    foreach (var key in keys)
                    {
                        if (row.ContainsKey(key)) return row[key]?.ToString()?.Trim();
                        var normalizedKey = key.Replace(" ", "").ToLower();
                        foreach (var existingKey in row.Keys)
                        {
                            if (existingKey.Replace(" ", "").ToLower() == normalizedKey)
                                return row[existingKey]?.ToString()?.Trim();
                        }
                    }
                    return null;
                }

                var assetCode = GetValue("AssetCode", "Asset Code");
                var frequency = GetValue("Frequency");
                var stepNumStr = GetValue("StepNumber", "Step Number", "Step #");
                var stepDesc = GetValue("StepDescription", "Step Description", "Description");

                if (string.IsNullOrWhiteSpace(assetCode) && string.IsNullOrWhiteSpace(stepDesc))
                    continue;

                int.TryParse(stepNumStr, out int stepNumber);

                results.Add(new BulkJobPlanDto
                {
                    AssetCode = assetCode ?? string.Empty,
                    Frequency = frequency ?? string.Empty,
                    StepNumber = stepNumber,
                    StepDescription = stepDesc ?? string.Empty
                });
            }
        }
        catch
        {
            // Fail silently or handle error - for now return empty list if corrupted
        }

        return results;
    }

    public async Task<BulkJobPlanResponse> ProcessBulkJobPlansAsync(List<BulkJobPlanDto> rows)
    {
        var response = new BulkJobPlanResponse();
        
        // Group data by AssetCode and Frequency
        var groups = rows.GroupBy(r => new { r.AssetCode, r.Frequency }).ToList();
        response.TotalGroups = groups.Count;

        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        using var transaction = await dbContext.Database.BeginTransactionAsync();

        try
        {
            foreach (var group in groups)
            {
                var groupKey = $"{group.Key.AssetCode} ({group.Key.Frequency})";
                
                // 1. Validation: Asset must exist
                var asset = await dbContext.Assets
                    .Include(a => a.Room)
                        .ThenInclude(r => r.Floor)
                            .ThenInclude(f => f.Building)
                                .ThenInclude(b => b.Location)
                    .FirstOrDefaultAsync(a => a.AssetCode == group.Key.AssetCode);

                if (asset == null)
                {
                    response.Errors.Add(new BulkJobPlanError { GroupKey = groupKey, Message = $"Asset '{group.Key.AssetCode}' not found." });
                    continue;
                }

                // 2. Validation: Frequency uniqueness
                var existingPlan = await dbContext.PpmPlans
                    .AnyAsync(p => p.AssetId == asset.Id && p.FrequencyType == group.Key.Frequency);
                
                if (existingPlan)
                {
                    response.Errors.Add(new BulkJobPlanError { GroupKey = groupKey, Message = $"PPM Plan already exists for asset '{group.Key.AssetCode}' with frequency '{group.Key.Frequency}'." });
                    continue;
                }

                // 3. Validation: Step validation
                var steps = group.OrderBy(s => s.StepNumber).ToList();
                var stepNumbers = steps.Select(s => s.StepNumber).ToList();
                
                // Unique step numbers
                if (stepNumbers.Distinct().Count() != stepNumbers.Count)
                {
                    response.Errors.Add(new BulkJobPlanError { GroupKey = groupKey, Message = "Step numbers must be unique within a group." });
                    continue;
                }

                // Must start from 1 and no missing sequence
                bool isSequenceValid = true;
                for (int i = 0; i < stepNumbers.Count; i++)
                {
                    if (stepNumbers[i] != i + 1)
                    {
                        isSequenceValid = false;
                        break;
                    }
                }
                if (!isSequenceValid)
                {
                    response.Errors.Add(new BulkJobPlanError { GroupKey = groupKey, Message = "Step numbers must start from 1 and follow a strict sequence (1, 2, 3...)." });
                    continue;
                }

                // 4. Validation: Empty step check
                if (steps.Any(s => string.IsNullOrWhiteSpace(s.StepDescription)))
                {
                    response.Errors.Add(new BulkJobPlanError { GroupKey = groupKey, Message = "Step description cannot be empty." });
                    continue;
                }

                // If valid, Proceed with Inserts
                
                // 1. Create PPM Plan
                var ppmPlan = new PpmPlan
                {
                    Title = $"PPM - {asset.AssetName ?? asset.AssetCode} ({group.Key.Frequency})",
                    AssetId = asset.Id,
                    FrequencyType = group.Key.Frequency,
                    FrequencyInterval = ParseFrequencyInterval(group.Key.Frequency),
                    StartDate = DateTime.Today,
                    NextRunDate = DateTime.Today,
                    IsActive = true,
                    // Hierarchical mapping from Asset
                    LocationId = asset.Room?.Floor?.Building?.LocationId,
                    BuildingId = asset.Room?.Floor?.BuildingId,
                    FloorId = asset.Room?.FloorId,
                    RoomId = asset.RoomId
                };
                dbContext.PpmPlans.Add(ppmPlan);
                await dbContext.SaveChangesAsync(); // Need ID for JobPlan

                // 2. Create JobPlan
                var jobPlan = new JobPlan
                {
                    PpmPlanId = ppmPlan.Id,
                    Name = $"Job Plan for {ppmPlan.Title}",
                    CreatedAt = DateTime.Now
                };
                dbContext.JobPlans.Add(jobPlan);
                await dbContext.SaveChangesAsync(); // Need ID for Steps

                // 3. Insert Steps
                foreach (var stepDto in steps)
                {
                    var step = new JobPlanStep
                    {
                        JobPlanId = jobPlan.JobPlanId,
                        StepNumber = stepDto.StepNumber,
                        Description = stepDto.StepDescription
                    };
                    dbContext.JobPlanSteps.Add(step);
                }
                await dbContext.SaveChangesAsync();

                response.SuccessCount++;
            }

            // Final check: IF any group fails, rollback entire transaction
            if (response.Errors.Any())
            {
                await transaction.RollbackAsync();
                response.SuccessCount = 0; // Everything rolled back
                response.FailedCount = response.TotalGroups;
            }
            else
            {
                await transaction.CommitAsync();
                response.FailedCount = 0;
            }
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            response.SuccessCount = 0;
            response.FailedCount = response.TotalGroups;
            response.Errors.Add(new BulkJobPlanError { GroupKey = "General", Message = $"Unexpected transaction error: {ex.Message}" });
        }

        return response;
    }

    public async Task<object?> GetJobPlanByPpmIdAsync(int ppmId)
    {
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        
        var ppm = await dbContext.PpmPlans
            .Include(p => p.Asset)
            .Include(p => p.JobPlan)
                .ThenInclude(jp => jp!.Steps)
            .FirstOrDefaultAsync(p => p.Id == ppmId);

        if (ppm == null || ppm.JobPlan == null)
            return null;

        return new
        {
            ppmId = ppm.Id,
            assetName = ppm.Asset?.AssetName ?? ppm.Asset?.AssetCode ?? "N/A",
            frequency = ppm.FrequencyType,
            jobPlan = new
            {
                jobPlanId = ppm.JobPlan.JobPlanId,
                steps = ppm.JobPlan.Steps
                    .OrderBy(s => s.StepNumber)
                    .Select(s => new
                    {
                        stepNumber = s.StepNumber,
                        description = s.Description
                    })
                    .ToList()
            }
        };
    }

    private int ParseFrequencyInterval(string frequency)
    {
        return frequency switch
        {
            "1M" => 1,
            "3M" => 3,
            "6M" => 6,
            "12M" => 12,
            _ => 1
        };
    }
}
