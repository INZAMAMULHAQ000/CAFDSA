namespace BlazorApp1.Models;

/// <summary>
/// DTO for creating a new Corrective Maintenance Work Order.
/// Used by technicians to raise issues discovered during work.
/// </summary>
public class CorrectiveMaintenanceCreateDto
{
    public int AssetId { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsNonContract { get; set; }
    public string Priority { get; set; } = "Medium";
    public string? Remarks { get; set; }
}
