using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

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

    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    [StringLength(100)]
    public string LDAPAccount { get; set; } = string.Empty;

    [StringLength(100)]
    public string Password { get; set; } = string.Empty;

    [NotMapped]
    [Compare("Password")]
    public string PasswordConfirmation { get; set; } = string.Empty;

    [StringLength(255)]
    public string Description { get; set; } = string.Empty;

    public bool UseWindowsAuth { get; set; }
    public bool AccountDisabled { get; set; }
    public bool LockedOut { get; set; }
    public bool GuestAccount { get; set; }
    public bool IntuitiveUser { get; set; }
    public bool IntuitiveContractFiltersEnabled { get; set; }
    public bool ForceChangePassword { get; set; }
    public bool PasswordNeverExpires { get; set; }

    [StringLength(100)]
    public string TranslationSet { get; set; } = string.Empty;

    [StringLength(100)]
    public string AccountProfile { get; set; } = string.Empty;

    [StringLength(100)]
    public string TimeZone { get; set; } = "GMT – Greenwich Mean Time";

    [StringLength(100)]
    public string IntuitiveUserRole { get; set; } = "No Selection";

    public DateTime? ExpiryDate { get; set; }

    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime ModifiedDate { get; set; } = DateTime.Now;

    // Notification Preferences
    public bool NotifyOnAssignment { get; set; } = true;
    public bool NotifyOnSLABreach { get; set; } = true;
    public bool NotifyOnCompletion { get; set; } = true;
    public bool NotifyOnDocument { get; set; } = true;
    public bool NotifyOnRequirement { get; set; } = true;

    public virtual ICollection<WorkOrderResource> WorkOrderResources { get; set; } = new List<WorkOrderResource>();
    public virtual ICollection<WorkOrderTimeRecord> TimeRecords { get; set; } = new List<WorkOrderTimeRecord>();
    public virtual ICollection<WorkOrderDocument> Documents { get; set; } = new List<WorkOrderDocument>();
    public virtual ICollection<WorkOrderMaterial> Materials { get; set; } = new List<WorkOrderMaterial>();
}
