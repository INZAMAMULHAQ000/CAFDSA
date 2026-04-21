namespace BlazorApp1.Models;

/// <summary>
/// Represents a single week-slot cell in the 48-week yearly schedule grid.
/// The grid has 12 months × 4 weeks = 48 slots (index 0–47).
/// </summary>
public class WeekCellDto
{
    /// <summary>Fiscal month number (1–12) based on the PPM fiscal year.</summary>
    public int Month { get; set; }

    /// <summary>Week-within-fiscal-month (1–4).</summary>
    public int WeekNumber { get; set; }

    /// <summary>Actual calendar month number (1–12) for this cell.</summary>
    public int ActualMonth { get; set; }

    /// <summary>Actual week-within-calendar-month (1–4).</summary>
    public int ActualWeekNumber { get; set; }

    /// <summary>Actual run date for this cell (null when empty).</summary>
    public DateTime? Date { get; set; }

    /// <summary>"Scheduled" when a run falls here, "Empty" otherwise.</summary>
    public string Status { get; set; } = "Empty";

    public bool IsScheduled => Status == "Scheduled";
}
