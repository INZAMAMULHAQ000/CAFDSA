using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("reporter_profiles_general")]
public class ReporterProfileGeneral
{
    [Key]
    public int ReporterProfileId { get; set; }

    [ForeignKey("ReporterProfileId")]
    public ReporterProfile? ReporterProfile { get; set; }

    public string? EmployeeType { get; set; }
    public string? DeskStatus { get; set; }
    public string? Team { get; set; }
    public int DirectoryQty { get; set; }
    public DateTime? JoiningDate { get; set; }
    public bool IsFirstAider { get; set; }
    public bool IsFireWarden { get; set; }
    public string? SecurityNo { get; set; }
    public string? PhotoIdNo { get; set; }
    public string? CarRegistration1 { get; set; }
    public string? CarRegistration2 { get; set; }
    public string? CarPark { get; set; }

    public string? Position { get; set; }
    public string? Grade { get; set; }
    public string? GridReference { get; set; }
    public string? DeskNo { get; set; }
    public DateTime? LeavingDate { get; set; }
    public DateTime? FirstAidExpiry { get; set; }
    public DateTime? SecNoExpiry { get; set; }
    public string? Photograph { get; set; }
}
