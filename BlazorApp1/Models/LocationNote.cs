using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

public class LocationNote
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int LocationId { get; set; }
    
    [ForeignKey("LocationId")]
    public Location? Location { get; set; }

    [StringLength(1500)]
    public string? Notes { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedDate { get; set; }
}
