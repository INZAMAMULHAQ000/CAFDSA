using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models;

public class PpmWorkOrderConfig
{
    public TimeSpan ScheduleTime { get; set; } = new TimeSpan(0, 0, 0);

    [Range(1, 168, ErrorMessage = "Response time must be between 1 and 168 hours")]
    public int RespondHours { get; set; } = 10;

    [Range(1, 168, ErrorMessage = "Attend time must be between 1 and 168 hours")]
    public int AttendHours { get; set; } = 5;

    [Range(1, 30, ErrorMessage = "Resolve time must be between 1 and 30 days")]
    public int ResolveDays { get; set; } = 3;

    [Range(1, 36, ErrorMessage = "Generation period must be between 1 and 36 months")]
    public int GenerationMonths { get; set; } = 24;

    public DateTime? GenerateFromDate { get; set; }
    public DateTime? GenerateUntilDate { get; set; }
}
