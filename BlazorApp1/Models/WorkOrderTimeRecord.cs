using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("work_order_time_records")]
public class WorkOrderTimeRecord
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int WorkOrderId { get; set; }

    [ForeignKey("WorkOrderId")]
    public virtual WorkOrder? WorkOrder { get; set; }

    [Required]
    public int UserId { get; set; }

    [ForeignKey("UserId")]
    public virtual UserAccount? User { get; set; }

    [Required]
    public DateTime DateStarted { get; set; } = DateTime.Now;

    [Required]
    public DateTime DateFinished { get; set; } = DateTime.Now;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalHours { get; set; }

    [Required]
    public bool IsActive { get; set; } = false;
}
