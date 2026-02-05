using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models;

public class Company
{
    [Key]
    public int CompanyID { get; set; }
    
    [Required]
    [StringLength(255)]
    public string CompanyName { get; set; } = string.Empty;
    
    [StringLength(50)]
    public string CompanyCode { get; set; } = string.Empty;
    
    [StringLength(255)]
    public string? WebAddress { get; set; }
    
    public string? Comments { get; set; }
    
    public bool IsInternalSupplier { get; set; }
    public bool IsOnHold { get; set; }
    
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime ModifiedDate { get; set; } = DateTime.Now;

    // Navigation properties
    public virtual ICollection<CompanyAddress> Addresses { get; set; } = new List<CompanyAddress>();
    public virtual CompanyFinancial? Financials { get; set; }
    public virtual CompanyInsurance? Insurance { get; set; }
}
