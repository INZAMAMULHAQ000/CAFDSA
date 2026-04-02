using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

public class WorkOrderResource
{
    [Key]
    public int Id { get; set; }

    public int WorkOrderId { get; set; }
    
    [ForeignKey("WorkOrderId")]
    public virtual WorkOrder? WorkOrder { get; set; }

    public int UserId { get; set; }
    
    [ForeignKey("UserId")]
    public virtual UserAccount? UserAccount { get; set; }

    public DateTime AssignedDate { get; set; } = DateTime.Now;

    [StringLength(50)]
    public string? Role { get; set; } // "Lead", "Support"
}
