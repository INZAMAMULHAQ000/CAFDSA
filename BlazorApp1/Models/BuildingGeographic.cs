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

    public string? OSReference { get; set; }
    public string? Eastings { get; set; }
    public string? Northings { get; set; }
    [Column(TypeName = "decimal(10,6)")]
    public decimal? Latitude { get; set; }

    [Column(TypeName = "decimal(10,6)")]
    public decimal? Longitude { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal? Elevation { get; set; }
    public string? GISReference { get; set; }
    public string? ExternalSystem { get; set; }
    public string? ExternalObject { get; set; }
    public string? ExternalIdentifier { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedDate { get; set; }
}
