using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

public class BuildingGeographic
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int BuildingId { get; set; }
    
    [ForeignKey("BuildingId")]
    public Building? Building { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedDate { get; set; }
}
