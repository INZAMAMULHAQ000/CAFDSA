using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models;

public class BulkPpmDto
{
    // Data fields
    public string? AssetName { get; set; }
    public string? AssetCode { get; set; }
    public string? AssetType { get; set; }
    public string? AssetTag { get; set; }
    public string? Frequency { get; set; }
    public DateTime? StartDate { get; set; }
    public int RowNumber { get; set; }

    // Hierarchy Data (Phase 2.5/4)
    public string? LocationName { get; set; }
    public string? BuildingName { get; set; }
    public string? FloorName { get; set; }
    public string? RoomName { get; set; }

    public string? LocationCode { get; set; }
    public string? BuildingCode { get; set; }
    public string? FloorCode { get; set; }
    public string? RoomCode { get; set; }

    // Creation Flags (Phase 2.5 - Still kept if needed, but Phase 4 prefers strict matching)
    public bool WillCreateLocation { get; set; }
    public bool WillCreateBuilding { get; set; }
    public bool WillCreateFloor { get; set; }
    public bool WillCreateRoom { get; set; }

    // Validation fields
    public List<string> Errors { get; set; } = new();
    public bool IsValid { get; set; } = true;

    // Computed properties
    public bool HasErrors => !IsValid;
    public bool WillCreateHierarchy => WillCreateLocation || WillCreateBuilding || WillCreateFloor || WillCreateRoom;
    
    public string ValidationStatus 
    {
        get
        {
            if (!IsValid) return "Error";
            if (WillCreateHierarchy) return "Will Create Hierarchy";
            return "Ready";
        }
    }
}
