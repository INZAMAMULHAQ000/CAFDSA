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
    /// The start date of the fiscal year for this PPM schedule.
    /// This is determined by the earliest start date across all PPM plans.
    /// </summary>
    public DateTime FiscalYearStart { get; set; }

    /// <summary>
    /// The end date of the fiscal year for this PPM schedule.
    /// This is exactly 12 months after FiscalYearStart.
    /// </summary>
    public DateTime FiscalYearEnd { get; set; }

    /// <summary>
    /// Exactly 48 cells: index = (fiscalMonth-1)*4 + (fiscalWeek-1), where fiscalMonth and fiscalWeek
    /// are based on the fiscal year start date. Each cell also contains ActualMonth and ActualWeekNumber
    /// to show the real calendar date.
    /// </summary>
    public List<WeekCellDto> Weeks { get; set; } = new(48);
}
