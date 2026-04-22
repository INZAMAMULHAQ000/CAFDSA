using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models;

public class BulkJobPlanDto
{
    [Required]
    public string AssetCode { get; set; } = string.Empty;

    [Required]
    public string Frequency { get; set; } = string.Empty; // 1M, 3M, 6M, 12M

    [Required]
    public int StepNumber { get; set; }

    [Required]
    public string StepDescription { get; set; } = string.Empty;
}
