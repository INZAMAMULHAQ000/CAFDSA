using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models;

public class WorkOrder
{
    public int Id { get; set; }
    
    [Display(Name = "Task Number")]
    public string TaskNumber { get; set; } = string.Empty; // Auto generated
    
    [Display(Name = "Task ID")]
    public string TaskId { get; set; } = string.Empty; // Auto generated
    
    public string LoggedBy { get; set; } = "System User";
    
    public DateTime ReportedDate { get; set; } = DateTime.Now;
    
    public string Reporter { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNo { get; set; } = string.Empty;
    
    public string TaskType { get; set; } = "Maintenance"; 
    
    public string Description { get; set; } = string.Empty;
    
    public string Status { get; set; } = "Open";
    public string HistoryStatus { get; set; } = "New";
    
    public string Category { get; set; } = "IT"; 
    public string Problem { get; set; } = string.Empty; 
    public string Priority { get; set; } = "Medium"; 
    public string LevelOfCompletion { get; set; } = "Not Started"; 
    
    public DateTime? DueDate { get; set; }
    
    public int? BuildingId { get; set; }
    public Building? Building { get; set; }
    
    public int? LocationId { get; set; }
    public Location? Location { get; set; }
    
    public int? ContractId { get; set; }
    public Contract? Contract { get; set; }
    
    public string Discipline { get; set; } = "IT"; 
    
    public string FromDepartment { get; set; } = string.Empty;
    public string ToDepartment { get; set; } = string.Empty;
    
    public string AssetCode { get; set; } = string.Empty;
    public string AssetName { get; set; } = string.Empty;
    
    public string FaultCode { get; set; } = string.Empty;
    public string CostCentre { get; set; } = string.Empty;
    public string Compliance { get; set; } = string.Empty;
    public string ServType { get; set; } = string.Empty;
    public string CostCode { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public string UserDefined { get; set; } = string.Empty;
    public string Item { get; set; } = string.Empty;
    public string ReqId { get; set; } = string.Empty;

    public TimeSpan? TimeTaken { get; set; }
    public string InvoiceStatus { get; set; } = "Pending";

    // Calculated field
    public string TimeLeft => DueDate.HasValue ? (DueDate.Value - DateTime.Now).ToString(@"dd\.hh\:mm") : "N/A";
}
