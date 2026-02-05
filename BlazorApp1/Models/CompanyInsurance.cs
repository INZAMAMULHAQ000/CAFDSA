using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

public class CompanyInsurance
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyID { get; set; }

    public DateTime? FromDate { get; set; }
    
    public DateTime? ExpiryDate { get; set; }
    
    public DateTime? RenewalDate { get; set; }
    
    [StringLength(2500)]
    public string? PolicyDetails { get; set; }

    [ForeignKey("CompanyID")]
    public virtual Company? Company { get; set; }
}
