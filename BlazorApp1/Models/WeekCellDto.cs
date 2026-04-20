namespace BlazorApp1.Models;

/// <summary>
/// Represents a single week-slot cell in the 48-week yearly schedule grid.
/// The grid has 12 months × 4 weeks = 48 slots (index 0–47).
/// </summary>
public class WeekCellDto
{
    /// <summary>Month number (1–12).</summary>
    public int Month { get; set; }

    /// <summary>Week-within-month (1–4).</summary>
    public int WeekNumber { get; set; }

    /// <summary>Actual run date for this cell (null when empty).</summary>
    public DateTime? Date { get; set; }

    /// <summary>"Scheduled" when a run falls here, "Empty" otherwise.</summary>
    public string Status { get; set; } = "Empty";

    public bool IsScheduled => Status == "Scheduled";
}
