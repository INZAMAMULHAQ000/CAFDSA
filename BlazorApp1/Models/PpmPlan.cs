using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

public class PpmPlan
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    // Navigation properties for context
    // Hierarchical Location Structure
    public int? LocationId { get; set; }
    public Location? Location { get; set; }

    public int? BuildingId { get; set; }
    public Building? Building { get; set; }

    public int? FloorId { get; set; }
    public Floor? Floor { get; set; }

    public int? RoomId { get; set; }
    public Room? Room { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Asset is required")]
    public int AssetId { get; set; }
    [ForeignKey("AssetId")]
    public Asset? Asset { get; set; }

    // Frequency System Fields
    [Required]
    public string FrequencyType { get; set; } = "1M"; // 1M, 3M, 6M, 12M

    [Range(1, int.MaxValue, ErrorMessage = "Interval must be > 0")]
    public int FrequencyInterval { get; set; } = 1;

    public string? DayOfWeek { get; set; } // Monday, Tuesday, etc.
    public int? DayOfMonth { get; set; } // 1-31

    [Required]
    public DateTime StartDate { get; set; } = DateTime.Today;

    public DateTime? EndDate { get; set; }

    public DateTime? LastRunDate { get; set; }

    [Required]
    public DateTime NextRunDate { get; set; } = DateTime.Today;

    public bool IsActive { get; set; } = true;

    // Job Planning navigation
    public virtual JobPlan? JobPlan { get; set; }
}
