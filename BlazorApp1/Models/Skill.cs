using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models;

public class Skill
{
    public int Id { get; set; }
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
}
