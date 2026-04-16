using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

public class Floor
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(300)]
    public string FloorCode { get; set; } = string.Empty;

    [Required]
    public int BuildingId { get; set; }

    [ForeignKey("BuildingId")]
    public Building? Building { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedDate { get; set; }

    // Navigation
    public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();
}
