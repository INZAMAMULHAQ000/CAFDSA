using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

public class WorkOrder
{
    public int Id { get; set; }

    [Display(Name = "Task Number")]
    public string TaskNumber { get; set; } = string.Empty;
    public string TaskId { get; set; } = string.Empty;
    public string LoggedBy { get; set; } = "System User";
    public DateTime? ReportedDate { get; set; } = DateTime.Now;

    // ============================================
    // VARIATION WORK ORDER FIELDS (V1.md)
    // ============================================
    
    // Self-reference for variation WO
    public int? ParentWorkOrderId { get; set; }
    [ForeignKey("ParentWorkOrderId")]
    public WorkOrder? ParentWorkOrder { get; set; }
    
    // Flag to identify this is a variation WO
    public bool IsVariation { get; set; } = false;
    
    // Optional: Work Order Type (RM, PPM, RM-VARIATION)
    [StringLength(50)]
    public string? WorkOrderType { get; set; }
    
    // Child variation WOs (inverse navigation)
    public virtual ICollection<WorkOrder> VariationWorkOrders { get; set; } = new List<WorkOrder>();

    // ============================================
    // SOFT DELETE (V7.md — financial audit trace)
    // ============================================
    
    /// <summary>Soft-delete flag. Variation WOs are never hard-deleted.</summary>
    public bool IsDeleted { get; set; } = false;
    
    /// <summary>UTC timestamp when the record was soft-deleted.</summary>
    public DateTime? DeletedAt { get; set; }
    
    /// <summary>User who performed the soft-delete.</summary>
    public int? DeletedByUserId { get; set; }
    
    [ForeignKey("DeletedByUserId")]
    public UserAccount? DeletedByUser { get; set; }

    // Audit log entries for this variation WO
    public virtual ICollection<VariationAuditLog> VariationAuditLogs { get; set; } = new List<VariationAuditLog>();

    // ============================================
    // VARIATION SPECIFIC FIELDS (V2.md)
    // ============================================
    // Quote Block
    [StringLength(100)]
    public string? QuoteNo { get; set; }
    public DateTime? QuoteDate { get; set; }
    public string? QuoteDescription { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal? QuoteAmount { get; set; }
    [StringLength(50)]
    public string? QuoteStatus { get; set; }
    public DateTime? ApprovalDate { get; set; }

    // Job Block
    [StringLength(50)]
    public string? ResourceType { get; set; }
    [StringLength(50)]
    public string? JobStatus { get; set; }
    public DateTime? JobCompletionDate { get; set; }
    [StringLength(50)]
    public string? JcrStatus { get; set; }

    // Billing Block
    [StringLength(100)]
    public string? InvoiceNo { get; set; }
    [StringLength(50)]
    public string? PaymentStatus { get; set; }
    
    // ============================================

    // Reporter Info (Raised By)
    public int? ReporterProfileId { get; set; }
    [ForeignKey("ReporterProfileId")]
    public ReporterProfile? ReporterProfile { get; set; }
    public string Reporter { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNo { get; set; } = string.Empty;

    // Reported By (Source)
    public string ReportedByName { get; set; } = string.Empty;
    public string ReportedByEmail { get; set; } = string.Empty;
    public string ReportedByPhone { get; set; } = string.Empty;

    // Affected Person (Impact)
    public string AffectedPersonName { get; set; } = string.Empty;
    public string AffectedPersonEmail { get; set; } = string.Empty;
    public string AffectedPersonPhone { get; set; } = string.Empty;

    // Details
    public string TaskType { get; set; } = "Maintenance";
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "New";
    public string LockStatus { get; set; } = "Not Applied";
    public string HistoryStatus { get; set; } = "New";
    public string Category { get; set; } = string.Empty;
    public string Problem { get; set; } = string.Empty;
    public string Priority { get; set; } = "Medium";
    public string LevelOfCompletion { get; set; } = "New Work Order";

    // Hierarchical Location Structure
    public int? LocationId { get; set; }
    public Location? Location { get; set; }
    
    public int? BuildingId { get; set; }
    public Building? Building { get; set; }
    
    public int? FloorId { get; set; }
    public Floor? Floor { get; set; }
    
    public int? RoomId { get; set; }
    public Room? Room { get; set; }
    
    public int? AssetId { get; set; }
    public Asset? Asset { get; set; }

    // Contract & Departments
    public int? ContractId { get; set; }
    public Contract? Contract { get; set; }
    public string Department { get; set; } = string.Empty;
    public string Discipline { get; set; } = string.Empty;
    public string Item { get; set; } = string.Empty;

    // Codes (Legacy - kept for backward compatibility)
    public string AssetCode { get; set; } = string.Empty;
    public string AssetName { get; set; } = string.Empty;
    public string FaultCode { get; set; } = string.Empty;
    public string CostCentre { get; set; } = string.Empty;
    public string Compliance { get; set; } = string.Empty;
    public string ServType { get; set; } = string.Empty;
    public string CostCode { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public string UserDefined { get; set; } = string.Empty;
    public string ReqId { get; set; } = string.Empty;

    // Dates & SLA
    public DateTime? DueDate { get; set; }
    public DateTime? ScheduledDate { get; set; }
    public string EstTime { get; set; } = "00:00";
    public int NoStaff { get; set; } = 1;
    public string Appointment { get; set; } = "Not Required";
    public string SchedStatus { get; set; } = "Never Schedule";
    public string ContStatus { get; set; } = "Sent to Contractor";
    public string Supplier { get; set; } = string.Empty;
    public string ClaimStatus { get; set; } = "Not Required";

    public DateTime? RespondDate { get; set; }
    public DateTime? AttendDate { get; set; }
    public DateTime? ContainDate { get; set; }
    public DateTime? FinishedDate { get; set; }

    // SLA Tracking (System-Driven SLA Engine)
    public DateTime? AssignedDate { get; set; }
    public DateTime? RespondBy { get; set; }
    public DateTime? ResolveBy { get; set; }
    public string SLAStatus { get; set; } = "Within SLA";

    // Dynamic WorkOrder Behavior Fields
    public string ServiceType { get; set; } = "CM"; // Default to Corrective Maintenance (CM)
    public DateTime? SLAStartTime { get; set; }

    public DateTime? SLADueTime { get; set; }

    // Enterprise SLA Engine Fields
    public DateTime? ResponseDueDate { get; set; }
    public DateTime? ResolutionDueDate { get; set; }
    public bool IsResponseBreached { get; set; }
    public bool IsResolutionBreached { get; set; }
    public bool IsResponseWarningSent { get; set; }
    public bool IsResolutionWarningSent { get; set; }

    // SLA Actual Timestamps (Event-Driven)
    public DateTime? AttendActualTime { get; set; }
    public DateTime? RespondActualTime { get; set; }
    public DateTime? ResolveActualTime { get; set; }

    // NEW SLA ENGINE FIELDS
    // Time Tracking
    public DateTime? ReportedTime { get; set; }
    public DateTime? CreatedTime { get; set; }
    public DateTime? AssignedTime { get; set; }

    // SLA Due Times
    public DateTime? RespondDueTime { get; set; }
    public DateTime? AttendDueTime { get; set; }
    public DateTime? ResolveDueTime { get; set; }

    // SLA Status
    [StringLength(20)]
    public string? RespondStatus { get; set; } // OK, BREACHED, PENDING
    [StringLength(20)]
    public string? AttendStatus { get; set; }  // OK, BREACHED, PENDING
    [StringLength(20)]
    public string? ResolveStatus { get; set; } // OK, BREACHED, PENDING

    // Assignment
    public int? AssignedUserId { get; set; }
    [ForeignKey("AssignedUserId")]
    public UserAccount? AssignedUser { get; set; }

    // Customer Review (optional, visible to all including resources)
    public string? CustomerReview { get; set; }

    public string TimeLeft => DueDate.HasValue ?
        (DueDate.Value > DateTime.Now ?
            $"{(int)(DueDate.Value - DateTime.Now).TotalDays}d {(int)(DueDate.Value - DateTime.Now).Hours}h" :
            "Overdue") :
        "N/A";

    public virtual ICollection<WorkOrderEvent> Events { get; set; } = new List<WorkOrderEvent>();
    public virtual ICollection<WorkOrderAction> Actions { get; set; } = new List<WorkOrderAction>();
    public virtual ICollection<WorkOrderAssignmentHistory> AssignmentHistories { get; set; } = new List<WorkOrderAssignmentHistory>();
    public virtual ICollection<WorkOrderResource> WorkOrderResources { get; set; } = new List<WorkOrderResource>();
    public virtual ICollection<WorkOrderTimeRecord> TimeRecords { get; set; } = new List<WorkOrderTimeRecord>();
    public virtual ICollection<WorkOrderRequirement> Requirements { get; set; } = new List<WorkOrderRequirement>();
    public virtual ICollection<WorkOrderDocument> Documents { get; set; } = new List<WorkOrderDocument>();
    public virtual ICollection<WorkOrderMaterial> Materials { get; set; } = new List<WorkOrderMaterial>();
    public virtual ICollection<WorkOrderActionImage> ActionImages { get; set; } = new List<WorkOrderActionImage>();
    public virtual ICollection<WorkOrderStep> WorkOrderSteps { get; set; } = new List<WorkOrderStep>();
}
