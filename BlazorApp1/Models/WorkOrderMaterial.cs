using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

public class WorkOrderMaterial
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int WorkOrderId { get; set; }
    
    [ForeignKey("WorkOrderId")]
    public virtual WorkOrder WorkOrder { get; set; } = null!;

    [Required]
    [StringLength(200)]
    public string ItemName { get; set; } = string.Empty;

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal QuantityUsed { get; set; }

    [StringLength(50)]
    public string? Unit { get; set; }

    [Required]
    public int UsedByUserId { get; set; }

    [ForeignKey("UsedByUserId")]
    public virtual UserAccount UsedByUser { get; set; } = null!;

    [Column("assigned_to_user_id")]
    public int? AssignedToUserId { get; set; }

    [ForeignKey("AssignedToUserId")]
    public virtual UserAccount? AssignedToUser { get; set; }

    [Required]
    public DateTime UsedDate { get; set; } = DateTime.Now;
}
