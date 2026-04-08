using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("SLAPriorityConfig")]
public class SLAPriorityConfig
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(10)]
    public string Priority { get; set; } = string.Empty; // P1, P2, P3, P4

    public int RespondMinutes { get; set; }
    public int AttendMinutes { get; set; }
    public int? ResolveMinutes { get; set; } // Nullable for P4

    public bool IsActive { get; set; } = true;

    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime? ModifiedDate { get; set; }
}
