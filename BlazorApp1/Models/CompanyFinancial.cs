using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

public class CompanyFinancial
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyID { get; set; }

    
    [StringLength(100)]
    public string? Category { get; set; }
    
    [StringLength(100)]
    public string? TaxNumber { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal CreditRisk { get; set; }
    
    [StringLength(50)]
    public string? InvoicePrefix { get; set; }
    
    public int NextInvoiceNumber { get; set; }
    public int NextPONumber { get; set; }
    public int NextPORequestNumber { get; set; }

    [ForeignKey("CompanyID")]
    public virtual Company? Company { get; set; }
}
