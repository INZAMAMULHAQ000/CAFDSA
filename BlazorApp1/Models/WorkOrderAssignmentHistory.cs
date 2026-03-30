using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

public class WorkOrderAssignmentHistory
{
    [Key]
    public int Id { get; set; }

    public int WorkOrderId { get; set; }

    [ForeignKey("WorkOrderId")]
    public virtual WorkOrder WorkOrder { get; set; } = null!;

    public int? FromUserId { get; set; }

    [ForeignKey("FromUserId")]
    public virtual UserAccount? FromUser { get; set; }

    public int? ToUserId { get; set; }

    [ForeignKey("ToUserId")]
    public virtual UserAccount? ToUser { get; set; }

    public int ChangedByUserId { get; set; }

    [ForeignKey("ChangedByUserId")]
    public virtual UserAccount ChangedByUser { get; set; } = null!;

    public DateTime ChangedDate { get; set; } = DateTime.Now;
}
