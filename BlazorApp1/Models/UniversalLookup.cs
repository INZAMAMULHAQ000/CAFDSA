using System;
using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models;

public class UniversalLookup
{
    [Key]
    public int UniversalLookupId { get; set; }

    [Required]
    [StringLength(100)]
    public string Category { get; set; } = string.Empty;

    [Required]
    [StringLength(255)]
    public string Value { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string ModuleScope { get; set; } = "Global";

    public bool IsActive { get; set; } = true;

    public int SortOrder { get; set; } = 0;

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}
