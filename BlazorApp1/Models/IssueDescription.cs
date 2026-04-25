using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models;

public class IssueDescription
{
    public int Id { get; set; }

    [Required]
    [StringLength(255)]
    public string Description { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    /// <summary>
    /// When true, this issue description was added as a Non-Contract (NC) item.
    /// The stored Description already includes the "NC - " prefix.
    /// </summary>
    public bool IsNC { get; set; } = false;
}
