namespace BlazorApp1.Models.DTOs;

/// <summary>
/// Summary of all PPM plans for a single asset, grouped by frequency.
/// Used in the Asset PPM Detail Modal.
/// </summary>
public class AssetPpmSummaryDto
{
    public int AssetId { get; set; }
    public string AssetCode { get; set; } = string.Empty;
    public string AssetName { get; set; } = string.Empty;
    
    // PPM plans grouped by frequency (null if not exists)
    public PpmPlanSummary? Plan1M { get; set; }
    public PpmPlanSummary? Plan3M { get; set; }
    public PpmPlanSummary? Plan6M { get; set; }
    public PpmPlanSummary? Plan12M { get; set; }
    
    /// <summary>
    /// Total number of active PPM plans for this asset
    /// </summary>
    public int TotalPlans => new[] { Plan1M, Plan3M, Plan6M, Plan12M }
        .Count(p => p != null);
    
    /// <summary>
    /// List of frequencies that have PPM plans
    /// </summary>
    public List<string> AvailableFrequencies => new[] 
        { 
            Plan1M != null ? "1M" : null,
            Plan3M != null ? "3M" : null,
            Plan6M != null ? "6M" : null,
            Plan12M != null ? "12M" : null
        }
        .Where(f => f != null)
        .ToList()!;
    
    /// <summary>
    /// List of frequencies that don't have PPM plans yet
    /// </summary>
    public List<string> MissingFrequencies => new[] { "1M", "3M", "6M", "12M" }
        .Except(AvailableFrequencies)
        .ToList();
}

/// <summary>
/// Lightweight summary of a single PPM plan
/// </summary>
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
    public int? JobPlanId { get; set; }
    public int JobPlanStepCount { get; set; }
    public List<DateTime>? OccurrenceDates { get; set; }
}
