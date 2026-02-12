using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

public class BuildingGeneral
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int BuildingId { get; set; }
    
    [ForeignKey("BuildingId")]
    public Building? Building { get; set; }

    // GENERAL SECTION
    public int? ComplexId { get; set; }
    public int? TimeZoneId { get; set; }
    public string? Address { get; set; }
    public string? Freeholder { get; set; }
    public bool IsDeliveryAddress { get; set; }
    public int? BuildingTypeId { get; set; }
    public int? ClientId { get; set; }
    public int? BranchId { get; set; }
    public string? Postcode { get; set; }
    public bool HasDisabledAccess { get; set; }
    public string? Country { get; set; }
    public TimeSpan? SchedulingAddTime { get; set; }
    public int? CalendarId { get; set; }
    public bool LackOfNetworkCoverage { get; set; }

    // PROPERTY DETAILS SECTION (Moved from BuildingDetails)
    public decimal? PurchasePrice { get; set; }
    public DateTime? PurchaseDate { get; set; }
    public decimal? PropertyValue { get; set; }
    public decimal? InsuranceValue { get; set; }
    public string? BuildingInsurer { get; set; }
    public string? OccupancyType { get; set; }
    public int? NoOfFloors { get; set; }
    public int? NoOfOccupiedFloors { get; set; }
    public bool IsListedBuilding { get; set; }
    public int? CostCentreId { get; set; }
    
    public TimeSpan? OpenFrom { get; set; }
    public TimeSpan? OpenTo { get; set; }

    public bool Monday { get; set; }
    public bool Tuesday { get; set; }
    public bool Wednesday { get; set; }
    public bool Thursday { get; set; }
    public bool Friday { get; set; }
    public bool Saturday { get; set; }
    public bool Sunday { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedDate { get; set; }
}
