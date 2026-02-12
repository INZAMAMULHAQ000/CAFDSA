using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

public class LocationGeneral
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int LocationId { get; set; }
    
    [ForeignKey("LocationId")]
    public Location? Location { get; set; }

    // DETAILS SECTION
    public int? BuildingId { get; set; }
    [ForeignKey("BuildingId")]
    public Building? Building { get; set; }

    public int? FloorId { get; set; }
    [ForeignKey("FloorId")]
    public Floor? Floor { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    public int? AreaId { get; set; }
    [ForeignKey("AreaId")]
    public Area? Area { get; set; }

    [StringLength(50)]
    public string? Telephone { get; set; }

    [StringLength(100)]
    public string? LocationNumber { get; set; }

    [StringLength(100)]
    public string? Barcode { get; set; }

    public int? PowerPoints { get; set; }
    public int? NetworkPoints { get; set; }

    public int? CalendarId { get; set; }
    [ForeignKey("CalendarId")]
    public Calendar? Calendar { get; set; }

    public int? SchedulingWeight { get; set; }

    // FACILITIES BOOKING SECTION
    public bool Is24Hours { get; set; }
    public bool IsExamCapable { get; set; }

    public TimeSpan? StartTime { get; set; }
    public TimeSpan? FinishTime { get; set; }

    public int? SetupTimeMinutes { get; set; }
    public int? ClosureTimeMinutes { get; set; }

    public int? StandardSeats { get; set; }
    public int? MaxSeats { get; set; }
    public int? ExamSeats { get; set; }

    [StringLength(500)]
    public string? LocationUrl { get; set; }

    // STATUS & TYPE SECTION
    public int? LocationalStatusId { get; set; }
    [ForeignKey("LocationalStatusId")]
    public LocationalStatus? LocationalStatus { get; set; }

    public int? LocationTypeId { get; set; }
    [ForeignKey("LocationTypeId")]
    public LocationType? LocationType { get; set; }

    public int? SpaceFunctionId { get; set; }
    [ForeignKey("SpaceFunctionId")]
    public SpaceFunction? SpaceFunction { get; set; }

    public int? ConditionId { get; set; }
    [ForeignKey("ConditionId")]
    public LocationCondition? Condition { get; set; }

    public bool IsStockLocation { get; set; }
    public bool IsMobileLocation { get; set; }
    public bool IsStockIssueApprovalRequired { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedDate { get; set; }
}
