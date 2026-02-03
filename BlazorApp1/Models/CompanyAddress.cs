using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

public class CompanyAddress
{
    [Key]
    public int AddressID { get; set; }
    
    public int CompanyID { get; set; }
    
    [Required]
    [StringLength(50)]
    public string AddressType { get; set; } = string.Empty; // Correspondence / Invoice
    
    [StringLength(255)]
    public string? ContactName { get; set; }
    
    public string? AddressText { get; set; }
    
    [StringLength(20)]
    public string? Postcode { get; set; }
    
    [StringLength(100)]
    public string? Country { get; set; }
    
    [StringLength(50)]
    public string? Telephone { get; set; }
    
    [StringLength(50)]
    public string? Fax { get; set; }
    
    [StringLength(255)]
    public string? Email { get; set; }

    [ForeignKey("CompanyID")]
    public virtual Company? Company { get; set; }
}
