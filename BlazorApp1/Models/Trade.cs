using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("Trades")]
public class Trade
{
    [Key]
    public int TradeId { get; set; }

    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty; // Plumber, Electrician, HVAC

    // Navigation Properties
    public ICollection<EmployeeDetails> EmployeeDetails { get; set; } = new List<EmployeeDetails>();
}
