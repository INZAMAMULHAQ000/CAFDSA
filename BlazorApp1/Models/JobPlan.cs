using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("JobPlans")]
public class JobPlan
{
    [Key]
    public int JobPlanId { get; set; }

    [Required]
    public int AssetId { get; set; }

    [ForeignKey("AssetId")]
    public Asset? Asset { get; set; }

    [Required]
    [StringLength(10)]
    public string Frequency { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Name { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<JobPlanStep> Steps { get; set; } = new List<JobPlanStep>();
}
