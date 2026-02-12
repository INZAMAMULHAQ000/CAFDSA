using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

public class LocationOther
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int LocationId { get; set; }
    
    [ForeignKey("LocationId")]
    public Location? Location { get; set; }

    // USER DEFINED FIELDS SECTION
    public bool IsAV { get; set; }
    public bool IsVideoConf { get; set; }
    public bool IsTeleConf { get; set; }
    public bool IsCatering { get; set; }
    public bool HasWindow { get; set; }
    public bool HasITFacilities { get; set; }
    public bool HasDisabledAccess { get; set; }

    // CHARGES SECTION
    [Column(TypeName = "decimal(18,2)")]
    public decimal? NetUsableSpace { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? ServiceCharge { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? Rate { get; set; }

    public int? PerId { get; set; }
    [ForeignKey("PerId")]
    public ChargePeriodType? Per { get; set; }

    public int? CostCentreId { get; set; }
    [ForeignKey("CostCentreId")]
    public CostCentre? CostCentre { get; set; }

    // BIM / GIS SECTION
    [Column(TypeName = "decimal(10,6)")]
    public decimal? Latitude { get; set; }

    [Column(TypeName = "decimal(10,6)")]
    public decimal? Longitude { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal? Elevation { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal? CeilingHeight { get; set; }

    [StringLength(200)]
    public string? ExternalSystem { get; set; }

    [StringLength(200)]
    public string? ExternalObject { get; set; }

    [StringLength(200)]
    public string? ExternalIdentifier { get; set; }

    [StringLength(200)]
    public string? GISReference { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedDate { get; set; }
}
