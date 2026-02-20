using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

public class BuildingOther
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int BuildingId { get; set; }
    
    [ForeignKey("BuildingId")]
    public Building? Building { get; set; }

    public int? ConditionId { get; set; }

    [ForeignKey("ConditionId")]
    public UniversalLookup? Condition { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedDate { get; set; }
}
