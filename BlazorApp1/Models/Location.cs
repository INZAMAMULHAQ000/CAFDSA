using System.ComponentModel.DataAnnotations;
namespace BlazorApp1.Models;

public class Location
{
    public int Id { get; set; }
    public string? Floor { get; set; }
    public string? Description { get; set; }
    public string Name { get; set; } = string.Empty; // Mapping "Location No" to "Name" or adding LocationNo
    public string? LocationNo { get; set; }
    [Required]
    [StringLength(50)]
    public string LocationCode { get; set; } = string.Empty;
    public LocationGeneral? General { get; set; }
    public LocationOther? Other { get; set; }
    public LocationNote? Notes { get; set; }

    // Child buildings
    public virtual ICollection<Building> Buildings { get; set; } = new List<Building>();
}
