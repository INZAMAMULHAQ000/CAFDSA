using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("reporter_profile_notes")]
public class ReporterProfileNote
{
    [Key]
    public int ReporterProfileId { get; set; }

    public string? AdditionalNeeds { get; set; }
    public string? Notes { get; set; }
    public bool ImportantFlag { get; set; }

    [ForeignKey("ReporterProfileId")]
    public virtual ReporterProfile? ReporterProfile { get; set; }
}
