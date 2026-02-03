using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("communication_preferences")]
public class CommunicationPreference
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; } = string.Empty;
}
