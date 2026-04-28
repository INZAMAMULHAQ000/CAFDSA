using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("CustomerDetails")]
public class CustomerDetails
{
    [Key]
    public int CustomerId { get; set; }

    [Required]
    public int PersonId { get; set; }

    [Required]
    [StringLength(20)]
    public string CustomerCode { get; set; } = string.Empty;

    [StringLength(150)]
    public string? CompanyName { get; set; }

    [StringLength(250)]
    public string? BillingAddress { get; set; }

    // Navigation Properties
    [ForeignKey(nameof(PersonId))]
    public Person Person { get; set; } = null!;
}
