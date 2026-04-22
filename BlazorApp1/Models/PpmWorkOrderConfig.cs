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

    [Range(1, 24, ErrorMessage = "Generation period must be between 1 and 24 months")]
    public int GenerationMonths { get; set; } = 12;
}
