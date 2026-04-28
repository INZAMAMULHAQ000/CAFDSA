using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("VendorDetails")]
public class VendorDetails
{
    [Key]
    public int VendorId { get; set; }

    [Required]
    public int PersonId { get; set; }

    [Required]
    [StringLength(20)]
    public string VendorCode { get; set; } = string.Empty;

    [StringLength(150)]
    public string? CompanyName { get; set; }

    [StringLength(100)]
    public string? TradeLicenseNo { get; set; }

    [StringLength(100)]
    public string? ServiceCategory { get; set; }

    // Navigation Properties
    [ForeignKey(nameof(PersonId))]
    public Person Person { get; set; } = null!;
}
