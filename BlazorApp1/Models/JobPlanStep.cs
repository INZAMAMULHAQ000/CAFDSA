using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("JobPlanSteps")]
public class JobPlanStep
{
    [Key]
    public int StepId { get; set; }

    [Required]
    public int JobPlanId { get; set; }

    [ForeignKey("JobPlanId")]
    public JobPlan? JobPlan { get; set; }

    [Required]
    public int StepNumber { get; set; }

    [Required]
    public string Description { get; set; } = string.Empty;
}
