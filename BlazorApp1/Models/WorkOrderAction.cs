using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

public class WorkOrderAction
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int WorkOrderId { get; set; }
    
    [ForeignKey("WorkOrderId")]
    public virtual WorkOrder? WorkOrder { get; set; }

    public int SortOrder { get; set; }
    public string Name { get; set; } = string.Empty;

    public DateTime Actioned { get; set; } = DateTime.Now;

    public string Asset { get; set; } = string.Empty;
    public int? BuildingId { get; set; }
    [ForeignKey("BuildingId")]
    public virtual Building? Building { get; set; }
    
    public int? LocationId { get; set; }
    [ForeignKey("LocationId")]
    public virtual Location? Location { get; set; }

    public string Comments { get; set; } = string.Empty;
    public decimal Duration { get; set; }

    // Checklist Enforcement Fields
    public bool IsMandatory { get; set; } = true;
    public string Status { get; set; } = "Pending"; // Pending, Completed, Failed
    public string? Remarks { get; set; }
    public int? CompletedByUserId { get; set; }
    
    [ForeignKey("CompletedByUserId")]
    public virtual UserAccount? CompletedByUser { get; set; }
    public DateTime? CompletedDate { get; set; }

    // Assignment
    public int? AssignedToUserId { get; set; }

    [ForeignKey("AssignedToUserId")]
    public virtual UserAccount? AssignedToUser { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}
