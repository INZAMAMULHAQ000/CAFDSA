using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models;

public class Country
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(10)]
    public string? Code { get; set; }
}
