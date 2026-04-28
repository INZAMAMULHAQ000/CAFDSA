using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("PersonRoles")]
public class PersonRole
{
    [Key]
    public int PersonRoleId { get; set; }

    [Required]
    public int PersonId { get; set; }

    [Required]
    [StringLength(20)]
    public string RoleType { get; set; } = string.Empty; // Customer, Employee, Vendor

    // Navigation Properties
    [ForeignKey(nameof(PersonId))]
    public Person Person { get; set; } = null!;
}
