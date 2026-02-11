using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

public class Priority
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty; // Formerly Description

    [Required]
    [StringLength(50)]
    public string Code { get; set; } = string.Empty;

    public int SchedulingWeight { get; set; }

    public int? PreSchedulingSlaTypeId { get; set; }
    [ForeignKey("PreSchedulingSlaTypeId")]
    public SlaType? PreSchedulingSlaType { get; set; }

    public int? PostSchedulingSlaTypeId { get; set; }
    [ForeignKey("PostSchedulingSlaTypeId")]
    public SlaType? PostSchedulingSlaType { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public string CreatedBy { get; set; } = "System";
    public DateTime? ModifiedDate { get; set; }
    public string? ModifiedBy { get; set; }
    public bool IsActive { get; set; } = true;
}
