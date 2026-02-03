using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("reporter_profiles")]
public class ReporterProfile
{
    public int Id { get; set; }

    // Personnel Details
    [Required]
    public string FirstName { get; set; } = string.Empty;


    [Required]
    public string Surname { get; set; } = string.Empty;


    public string? Title { get; set; }
    public string? JobTitle { get; set; }
    public string? StaffId { get; set; }
    public string? ContactClass { get; set; }
    public string? Company { get; set; }
    public string? UserAccount { get; set; }
    public string? DreamscapeUser { get; set; }
    public string? Client { get; set; }

    // Contact Details
    public string? Office { get; set; }
    public string? Mobile { get; set; }
    public string? Home { get; set; }
    public string? Fax { get; set; }
    public string? Other { get; set; }
    public string? Bleeper { get; set; }


    [EmailAddress]
    public string? Email1 { get; set; }


    [EmailAddress]
    public string? Email2 { get; set; }


    public string? LdapId { get; set; }
    public string? PictureUrl { get; set; }


    [MaxLength(255)]
    public string? Address { get; set; }
    public string? Postcode { get; set; }
    public string? Country { get; set; }

    public bool IsProfileComplete { get; set; } = true; // Default to true, quick-add will set to false

    public int? BuildingId { get; set; }
    [ForeignKey("BuildingId")]
    public virtual Building? Building { get; set; }

    public int? LocationId { get; set; }
    [ForeignKey("LocationId")]
    public virtual Location? Location { get; set; }

    public string FullName => $"{FirstName} {Surname}".Trim();
    public virtual ReporterProfileGeneral? General { get; set; }
    public virtual ReporterProfileEmployment? Employment { get; set; }
    public virtual ReporterProfileNote? Notes { get; set; }
    public virtual ReporterProfileCommunication? Communication { get; set; }
}
