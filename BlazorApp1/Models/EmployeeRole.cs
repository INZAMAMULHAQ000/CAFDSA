using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("EmployeeRoles")]
public class EmployeeRole
{
    [Key]
    public int EmployeeRoleId { get; set; }

    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty; // Admin, Technician, Manager

    // Navigation Properties
    public ICollection<EmployeeDetails> EmployeeDetails { get; set; } = new List<EmployeeDetails>();
}
