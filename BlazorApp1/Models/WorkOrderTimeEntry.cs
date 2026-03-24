using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("work_order_time_entries")]
public class WorkOrderTimeEntry
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int WorkOrderId { get; set; }

    [ForeignKey("WorkOrderId")]
    public virtual WorkOrder? WorkOrder { get; set; }

    [Required]
    [StringLength(200)]
    public string ResourceName { get; set; } = string.Empty;

    public DateTime DateStarted { get; set; } = DateTime.Now;

    public DateTime DateFinished { get; set; } = DateTime.Now;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalHours { get; set; }
}
