using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

/// <summary>
/// Audit trail for all significant changes to Variation Work Orders.
/// Records who changed what, when, and what the old/new values were.
/// </summary>
public class VariationAuditLog
{
    [Key]
    public int Id { get; set; }

    /// <summary>The Variation Work Order this log entry belongs to.</summary>
    [Required]
    public int VariationWorkOrderId { get; set; }

    [ForeignKey("VariationWorkOrderId")]
    public WorkOrder? VariationWorkOrder { get; set; }

    /// <summary>
    /// Action type: Created | QuoteUpdated | StatusChanged | PaymentUpdated | Deleted
    /// </summary>
    [Required]
    [StringLength(100)]
    public string Action { get; set; } = string.Empty;

    /// <summary>The user who performed the action.</summary>
    public int? UserId { get; set; }

    [ForeignKey("UserId")]
    public UserAccount? User { get; set; }

    /// <summary>Display name snapshot (in case user is later deleted).</summary>
    [StringLength(200)]
    public string UserName { get; set; } = string.Empty;

    /// <summary>UTC timestamp of the action.</summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>The field that changed (e.g. "QuoteStatus", "Status", "PaymentStatus").</summary>
    [StringLength(100)]
    public string? FieldName { get; set; }

    /// <summary>Value before the change.</summary>
    public string? OldValue { get; set; }

    /// <summary>Value after the change.</summary>
    public string? NewValue { get; set; }

    /// <summary>Optional free-text note (e.g. reason for deletion).</summary>
    public string? Notes { get; set; }
}
