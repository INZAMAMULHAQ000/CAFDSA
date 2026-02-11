using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("contract_purchasing", Schema = "dbo")]
public class ContractPurchasing
{
    [Key]
    public int ContractPurchasingId { get; set; }

    [Required]
    public int ContractId { get; set; }
    
    [ForeignKey("ContractId")]
    public virtual Contract? Contract { get; set; }

    // SECTION 1: Standard Purchase Orders for Tasks
    public bool EnableStandardPurchaseOrdersForTasks { get; set; }
    public bool AllowMultiTaskPurchaseOrders { get; set; }
    public bool AllowAdvancedHelpdeskPOCreation { get; set; }

    // SECTION 2: Task Work Order PO Preferences
    public bool EnableTaskWorkOrderPOFromEstimates { get; set; }
    public bool CreatePOLinesFromTaskActions { get; set; }
    public bool AutoReceiptCompletedTaskPOs { get; set; }
    
    public int? AutoCreateTaskWorkOrderPOsId { get; set; }
    [ForeignKey("AutoCreateTaskWorkOrderPOsId")]
    public virtual AutoCreateTaskPoOption? AutoCreateTaskWorkOrderPOs { get; set; }

    // SECTION 3: Task Schedule of Rate Preferences
    public bool RequireApprovalForNewSORs { get; set; }
    
    public int? SORApprovalSourceId { get; set; }
    [ForeignKey("SORApprovalSourceId")]
    public virtual SorApprovalSource? SORApprovalSource { get; set; }
    
    [Column(TypeName = "decimal(18, 2)")]
    public decimal SORApprovalThreshold { get; set; } = 0.00m;

    // Audit
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime? ModifiedDate { get; set; }
}
