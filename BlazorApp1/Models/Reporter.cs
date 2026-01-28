using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models;

public class Reporter
{
    public int Id { get; set; }
    
    [Required]
    public string FirstName { get; set; } = string.Empty;
    
    public string LastName { get; set; } = string.Empty;
    
    public string Telephone { get; set; } = string.Empty;
    
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    public int? BuildingId { get; set; }
    public Building? Building { get; set; }
    
    public int? LocationId { get; set; }
    public Location? Location { get; set; }
    
    public string StaffId { get; set; } = string.Empty;
    
    public string Address { get; set; } = string.Empty;

    public string FullName => $"{FirstName} {LastName}".Trim();
}
