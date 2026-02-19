using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

public class BuildingDetails
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int BuildingId { get; set; }
    
    [ForeignKey("BuildingId")]
    public Building? Building { get; set; }

    // Building Area Information
    public decimal? GrossExternalArea { get; set; }
    public decimal? NetInternalArea { get; set; }
    public decimal? TotalLettableArea { get; set; }
    public decimal? GrossInternalArea { get; set; }
    public decimal? CoreArea { get; set; }

    // Authorities Information
    [StringLength(200)]
    public string? LocalAuthority { get; set; }
    [StringLength(200)]
    public string? PoliceAuthority { get; set; }
    [StringLength(200)]
    public string? FireAuthority { get; set; }
    [StringLength(200)]
    public string? WaterAuthority { get; set; }

    // Internal Details
    public int? NoOfFullTimeStaff { get; set; }
    public int? NoOfPassengerLifts { get; set; }
    public int? NoOfEscalators { get; set; }
    public int? TotalParkingBays { get; set; }
    public int? NoOfVisitorBays { get; set; }
    public int? NoOfEntrances { get; set; }
    public int? NoOfGoodsLifts { get; set; }
    public int? NoOfContractStaff { get; set; }
    public int? NoOfDisabledBays { get; set; }
    public int? NoOfStaffBays { get; set; }

    // Property Details
    [StringLength(200)]
    public string? BuildingType { get; set; }
    [StringLength(200)]
    public string? BuildingFunction { get; set; }
    [StringLength(200)]
    public string? ConstructionType { get; set; }
    public bool OnSiteCoolingHeatingPlants { get; set; } = false;
    [StringLength(200)]
    public string? HeatingType { get; set; }
    [StringLength(200)]
    public string? BuildingShape { get; set; }
    [StringLength(200)]
    public string? ServiceTopology { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedDate { get; set; }
}
