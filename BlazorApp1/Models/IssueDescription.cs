using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models;

public class IssueDescription
{
    public int Id { get; set; }

    [Required]
    [StringLength(255)]
    public string Description { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
