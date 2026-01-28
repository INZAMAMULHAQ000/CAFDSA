using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models;

public class Priority
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Description { get; set; } = string.Empty;
}
