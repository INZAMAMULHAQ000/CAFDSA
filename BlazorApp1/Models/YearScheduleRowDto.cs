namespace BlazorApp1.Models;

/// <summary>
/// One row in the yearly PPM schedule matrix — one asset with 48 week-cells.
/// </summary>
public class YearScheduleRowDto
{
    public int AssetId { get; set; }
    public string AssetName { get; set; } = string.Empty;
    public string AssetCode { get; set; } = string.Empty;

    /// <summary>Human-readable frequency label, e.g. "3M", "6M".</summary>
    public string Frequency { get; set; } = string.Empty;

    /// <summary>
    /// Exactly 48 cells: index = (month-1)*4 + (week-1), so 0 = Jan W1, 47 = Dec W4.
    /// </summary>
    public List<WeekCellDto> Weeks { get; set; } = new(48);
}
