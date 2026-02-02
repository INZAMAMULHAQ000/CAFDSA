using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("reporter_profile_employment")]
public class ReporterProfileEmployment
{
    [Key]
    public int ReporterProfileId { get; set; }

    [ForeignKey("ReporterProfileId")]
    public ReporterProfile? ReporterProfile { get; set; }

    public int? DepartmentId { get; set; }
    [ForeignKey("DepartmentId")]
    public virtual Department? Department { get; set; }

    public int? ElementId { get; set; }
    [ForeignKey("ElementId")]
    public virtual Element? Element { get; set; }

    public int? BuildingId { get; set; }
    [ForeignKey("BuildingId")]
    public virtual Building? Building { get; set; }

    public int? DeptGroupId { get; set; }
    [ForeignKey("DeptGroupId")]
    public virtual DeptGroup? DeptGroup { get; set; }

    public int? ManagerId { get; set; }
    [ForeignKey("ManagerId")]
    public virtual ReporterProfile? Manager { get; set; }

    public int? LocationId { get; set; }
    [ForeignKey("LocationId")]
    public virtual Location? Location { get; set; }

    public int? CostCentreId { get; set; }
    [ForeignKey("CostCentreId")]
    public virtual CostCentre? CostCentre { get; set; }

    public int? CostCodeId { get; set; }
    [ForeignKey("CostCodeId")]
    public virtual CostCode? CostCode { get; set; }
}
