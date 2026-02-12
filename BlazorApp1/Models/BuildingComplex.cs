using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models;

public class BuildingComplex
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; } = string.Empty;
}
