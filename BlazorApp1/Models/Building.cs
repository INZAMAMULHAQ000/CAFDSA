using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

public class Building
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // Mapped to BuildingName in DB for consistency with user request if needed, but existing code uses Name. Let's stick to Name in C# and BuildingName in DB if specified.
    [Required]
    [StringLength(200)]
    public string BuildingCode { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime? ModifiedDate { get; set; }

    // Navigation properties
    [Required]
    public int LocationId { get; set; }
    [ForeignKey("LocationId")]
    public virtual Location? Location { get; set; }

    public virtual BuildingGeneral? General { get; set; }
    public virtual BuildingDetails? Details { get; set; }
    public virtual BuildingGeographic? Geographic { get; set; }
    public virtual BuildingOther? Other { get; set; }
    public virtual BuildingNote? Notes { get; set; }
    public virtual ICollection<Floor> Floors { get; set; } = new List<Floor>();
}

