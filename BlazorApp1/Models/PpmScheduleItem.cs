namespace BlazorApp1.Models;

public class PpmScheduleItem
{
    public DateTime Date { get; set; }
    public bool IsScheduled { get; set; }
    public string Status { get; set; } = string.Empty; // Completed, Missed, Upcoming, NotScheduled
    public int? WorkOrderId { get; set; }
    public string? WorkOrderNumber { get; set; }
}
