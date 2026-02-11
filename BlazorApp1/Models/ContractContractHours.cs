using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("contract_contract_hours", Schema = "dbo")]
public class ContractContractHours
{
    [Key]
    public int ContractContractHoursId { get; set; }

    [Required]
    public int ContractId { get; set; }

    [ForeignKey("ContractId")]
    public virtual Contract? Contract { get; set; }

    public bool UseAvailabilityTimes { get; set; }

    // Monday
    public TimeSpan? MondayFrom { get; set; }
    public TimeSpan? MondayTo { get; set; }

    // Tuesday
    public TimeSpan? TuesdayFrom { get; set; }
    public TimeSpan? TuesdayTo { get; set; }

    // Wednesday
    public TimeSpan? WednesdayFrom { get; set; }
    public TimeSpan? WednesdayTo { get; set; }

    // Thursday
    public TimeSpan? ThursdayFrom { get; set; }
    public TimeSpan? ThursdayTo { get; set; }

    // Friday
    public TimeSpan? FridayFrom { get; set; }
    public TimeSpan? FridayTo { get; set; }

    // Saturday
    public TimeSpan? SaturdayFrom { get; set; }
    public TimeSpan? SaturdayTo { get; set; }

    // Sunday
    public TimeSpan? SundayFrom { get; set; }
    public TimeSpan? SundayTo { get; set; }

    [StringLength(4000)]
    public string? Comments { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime? ModifiedDate { get; set; }
}
