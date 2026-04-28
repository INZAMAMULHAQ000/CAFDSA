using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("UserAccounts")]
public class UserAccount
{
    [Key]
    public int UserId { get; set; }

    [Required]
    public int PersonId { get; set; }

    [Required]
    [StringLength(100)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string PasswordHash { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public bool MustChangePassword { get; set; } = true;

    public DateTime? LastLoginAt { get; set; }

    // Navigation Properties
    [ForeignKey(nameof(PersonId))]
    public Person Person { get; set; } = null!;
}
