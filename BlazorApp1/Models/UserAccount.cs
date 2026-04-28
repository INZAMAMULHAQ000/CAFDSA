using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("user_accounts")]
public class UserAccount
{
    [Key]
    public int UserID { get; set; }

    [Required]
    [StringLength(100)]
    public string LoginName { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Email { get; set; }

    [StringLength(100)]
    public string? LDAPAccount { get; set; }

    [StringLength(100)]
    public string? Password { get; set; }

    [StringLength(255)]
    public string? Description { get; set; }

    public bool UseWindowsAuth { get; set; } = false;

    public bool AccountDisabled { get; set; } = false;

    public bool LockedOut { get; set; } = false;

    public bool GuestAccount { get; set; } = false;

    public bool IntuitiveUser { get; set; } = false;

    public bool IntuitiveContractFiltersEnabled { get; set; } = false;

    public bool ForceChangePassword { get; set; } = false;

    public bool PasswordNeverExpires { get; set; } = false;

    [StringLength(100)]
    public string? TranslationSet { get; set; }

    [StringLength(100)]
    public string? DefaultDatabase { get; set; }

    [StringLength(100)]
    public string? AccountProfile { get; set; }

    [StringLength(100)]
    public string? TimeZone { get; set; }

    [StringLength(100)]
    public string? Locale { get; set; }

    [StringLength(100)]
    public string? EvolutionGOUser { get; set; }

    [StringLength(100)]
    public string? IntuitiveUserRole { get; set; }

    public DateTime? ExpiryDate { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.Now;

    public DateTime ModifiedDate { get; set; } = DateTime.Now;

    // ====================================================
    // NOTIFICATION PREFERENCES
    // ====================================================
    public bool NotifyOnAssignment { get; set; } = true;
    public bool NotifyOnSLABreach { get; set; } = true;
    public bool NotifyOnCompletion { get; set; } = true;
    public bool NotifyOnDocument { get; set; } = true;
    public bool NotifyOnRequirement { get; set; } = true;

    // ====================================================
    // UI/VALIDATION HELPER (not in database)
    // ====================================================
    [NotMapped]
    public string? PasswordConfirmation { get; set; }

    // ====================================================
    // PEOPLE MANAGEMENT INTEGRATION
    // ====================================================
    // Nullable PersonId to link with People Master
    // Existing users will have NULL, new users from People Management will have PersonId
    public int? PersonId { get; set; }

    // Navigation Properties
    [ForeignKey(nameof(PersonId))]
    public Person? Person { get; set; }

    // Existing navigation properties
    public ICollection<WorkOrderTimeRecord> TimeRecords { get; set; } = new List<WorkOrderTimeRecord>();
    public ICollection<WorkOrderResource> WorkOrderResources { get; set; } = new List<WorkOrderResource>();
    public ICollection<WorkOrderDocument> Documents { get; set; } = new List<WorkOrderDocument>();
    public ICollection<WorkOrderMaterial> Materials { get; set; } = new List<WorkOrderMaterial>();
}
