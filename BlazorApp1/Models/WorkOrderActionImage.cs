using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

public class WorkOrderActionImage
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int WorkOrderId { get; set; }

    [ForeignKey("WorkOrderId")]
    public virtual WorkOrder? WorkOrder { get; set; }

    // Null = general WO image not tied to a specific action
    public int? ActionId { get; set; }

    [ForeignKey("ActionId")]
    public virtual WorkOrderAction? Action { get; set; }

    /// <summary>"Before" or "After"</summary>
    [Required]
    [StringLength(10)]
    public string ImageType { get; set; } = "Before";

    [Required]
    public string FileName { get; set; } = string.Empty;

    [Required]
    public string FilePath { get; set; } = string.Empty;

    public int UploadedByUserId { get; set; }

    [ForeignKey("UploadedByUserId")]
    public virtual UserAccount? UploadedByUser { get; set; }

    public DateTime UploadedDate { get; set; } = DateTime.UtcNow;
}
