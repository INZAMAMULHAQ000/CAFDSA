using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("contact_preferences")]
public class ContactPreference
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; } = string.Empty;
}
