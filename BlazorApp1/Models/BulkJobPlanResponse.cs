namespace BlazorApp1.Models;

public class BulkJobPlanResponse
{
    public int TotalGroups { get; set; }
    public int SuccessCount { get; set; }
    public int FailedCount { get; set; }
    public List<BulkJobPlanError> Errors { get; set; } = new();
}

public class BulkJobPlanError
{
    public string GroupKey { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
