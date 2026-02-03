using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("reporter_profile_communications")]
public class ReporterProfileCommunication
{
    [Key]
    public int ReporterProfileId { get; set; }

    public int? CommunicationPreferenceId { get; set; }
    [ForeignKey("CommunicationPreferenceId")]
    public virtual CommunicationPreference? CommunicationPreference { get; set; }

    public int? ContactPreferenceId { get; set; }
    [ForeignKey("ContactPreferenceId")]
    public virtual ContactPreference? ContactPreference { get; set; }

    public DateTime? PreferredContactDate { get; set; }

    [ForeignKey("ReporterProfileId")]
    public virtual ReporterProfile? ReporterProfile { get; set; }
}
