using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

public class Asset
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string AssetCode { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string AssetName { get; set; } = string.Empty;

    [Required]
    public int RoomId { get; set; }

    [ForeignKey("RoomId")]
    public Room? Room { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedDate { get; set; }
}
