using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

public class BuildingNote
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int BuildingId { get; set; }

    [ForeignKey("BuildingId")]
    public Building? Building { get; set; }

    [MaxLength(1000)]
    public string? Notes { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedDate { get; set; }
}
