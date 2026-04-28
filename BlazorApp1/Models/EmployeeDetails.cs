using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("EmployeeDetails")]
public class EmployeeDetails
{
    [Key]
    public int EmployeeId { get; set; }

    [Required]
    public int PersonId { get; set; }

    [Required]
    [StringLength(20)]
    public string EmployeeCode { get; set; } = string.Empty;

    [Required]
    public int EmployeeRoleId { get; set; }

    public int? TradeId { get; set; }

    public DateTime? JoinDate { get; set; }

    // Navigation Properties
    [ForeignKey(nameof(PersonId))]
    public Person Person { get; set; } = null!;

    [ForeignKey(nameof(EmployeeRoleId))]
    public EmployeeRole EmployeeRole { get; set; } = null!;

    [ForeignKey(nameof(TradeId))]
    public Trade? Trade { get; set; }
}
