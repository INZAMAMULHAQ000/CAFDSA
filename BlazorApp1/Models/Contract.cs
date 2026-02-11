using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("contracts", Schema = "dbo")]
public class Contract
{
    [Key]
    public int ContractId { get; set; }

    [Required]
    [StringLength(100)]
    public string Reference { get; set; } = string.Empty;

    [Required]
    [StringLength(255)]
    public string Title { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Type { get; set; }

    [StringLength(50)]
    public string? TaskPrefix { get; set; }

    public bool PrefixTaskIds { get; set; }
    public bool FullPpmId { get; set; }
    public bool ExcludesPpmsFromSla { get; set; }
    public bool FamilyTaskOverride { get; set; } = true;

    public int? Skill360Id { get; set; }

    public bool SchedulableByDefault { get; set; }

    // Supplier Section
    public int? SupplierId { get; set; }
    
    [ForeignKey("SupplierId")]
    public virtual Company? Supplier { get; set; }

    // These might be fetched from Supplier, but if they are overrides or stored here:
    [StringLength(50)]
    public string? Telephone { get; set; }
    [StringLength(50)]
    public string? Fax { get; set; }
    [StringLength(255)]
    public string? Web { get; set; }

    [StringLength(1000)]
    public string? Supervisors { get; set; }

    // Dates Section
    public DateTime? StartDate { get; set; }
    public DateTime? ReviewDate { get; set; }
    public DateTime? FinishDate { get; set; }
    
    [StringLength(50)]
    public string? ContractStatus { get; set; }
    public bool IgnoreDatesForContractStatus { get; set; }

    // Rate Section
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Sum { get; set; }
    public int Hours { get; set; }
    
    [StringLength(10)]
    public string? Currency { get; set; }
    
    [StringLength(50)]
    public string? TaxCode { get; set; }
    
    [Column(TypeName = "decimal(18, 2)")]
    public decimal TaxRate { get; set; }

    // Audit Fields
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    [StringLength(100)]
    public string? CreatedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    [StringLength(100)]
    public string? ModifiedBy { get; set; }

    public bool IsActive { get; set; } = true;

    public virtual ContractOption? Options { get; set; }
    public virtual ContractPurchasing? Purchasing { get; set; }
    public virtual ContractContractHours? ContractHours { get; set; }
    public virtual ContractPaymentMechanism? PaymentMechanism { get; set; }

}
