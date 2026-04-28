using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("People")]
public class Person
{
    [Key]
    public int PersonId { get; set; }

    [Required]
    [StringLength(20)]
    public string PersonCode { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(150)]
    public string? Email { get; set; }

    [StringLength(20)]
    public string? Phone { get; set; }

    [StringLength(50)]
    public string? Emirate { get; set; }

    [StringLength(250)]
    public string? Address { get; set; }

    public bool Status { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation Properties
    public ICollection<PersonRole> PersonRoles { get; set; } = new List<PersonRole>();
    
    public EmployeeDetails? EmployeeDetails { get; set; }
    
    public CustomerDetails? CustomerDetails { get; set; }
    
    public VendorDetails? VendorDetails { get; set; }
    
    public UserAccount? UserAccount { get; set; }
}
