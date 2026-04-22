using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("JobPlans")]
public class JobPlan
{
    [Key]
    public int JobPlanId { get; set; }

    [Required]
    public int PpmPlanId { get; set; }

    [ForeignKey("PpmPlanId")]
    public PpmPlan? PpmPlan { get; set; }

    [StringLength(200)]
    public string? Name { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<JobPlanStep> Steps { get; set; } = new List<JobPlanStep>();
}
