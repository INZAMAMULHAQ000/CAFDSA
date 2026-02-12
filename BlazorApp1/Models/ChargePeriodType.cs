using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models;

public class ChargePeriodType
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    public bool IsActive { get; set; } = true;
}
