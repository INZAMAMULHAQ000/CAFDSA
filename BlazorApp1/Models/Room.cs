using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

public class Room
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(400)]
    public string RoomCode { get; set; } = string.Empty;

    [Required]
    public int FloorId { get; set; }

    [ForeignKey("FloorId")]
    public Floor? Floor { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedDate { get; set; }

    // Navigation
    public virtual ICollection<Asset> Assets { get; set; } = new List<Asset>();
}
