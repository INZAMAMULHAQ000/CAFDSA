using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models;

[Table("contract_options", Schema = "dbo")]
public class ContractOption
{
    [Key]
    public int ContractOptionId { get; set; }

    [Required]
    public int ContractId { get; set; }
    
    [ForeignKey("ContractId")]
    public virtual Contract? Contract { get; set; }

    // Task Options rules
    public bool UseTimeRecordsForMarkedAsCompleteDate { get; set; }
    public bool MakeTimesheetReferenceCompulsory { get; set; }

    public int? TaskEventMatrixId { get; set; }
    [ForeignKey("TaskEventMatrixId")]
    public virtual TaskEventMatrix? TaskEventMatrix { get; set; }

    public bool EnableRequestedStatusForNewBreakdownTasks { get; set; }

    public int? DefaultLevelOfCompletionId { get; set; }
    [ForeignKey("DefaultLevelOfCompletionId")]
    public virtual LevelOfCompletion? DefaultLevelOfCompletion { get; set; }

    public int? AutoSendTasksToGatewayId { get; set; }
    [ForeignKey("AutoSendTasksToGatewayId")]
    public virtual ContractGatewayOption? AutoSendTasksToGateway { get; set; }

    public int? DefaultCostCalculationTypeId { get; set; }
    [ForeignKey("DefaultCostCalculationTypeId")]
    public virtual ContractCostCalcType? DefaultCostCalculationType { get; set; }

    // Task Appointment Options
    public bool EnableAppointments { get; set; }

    public int? AutoDespatchAppointmentsId { get; set; }
    [ForeignKey("AutoDespatchAppointmentsId")]
    public virtual ContractAutoDespatchOption? AutoDespatchAppointments { get; set; }

    // PPM Options
    public int? FirstDayOfWeekId { get; set; }
    [ForeignKey("FirstDayOfWeekId")]
    public virtual WeekDay? FirstDayOfWeek { get; set; }

    public int? FirstMonthOfYearId { get; set; }
    [ForeignKey("FirstMonthOfYearId")]
    public virtual MonthOfYear? FirstMonthOfYear { get; set; }

    public int BuildDormantPpmsYearsInAdvance { get; set; } = 0;
    
    public bool PromptBeforeReschedulingShiftablePpms { get; set; }

    public int? PpmIssueTemplateId { get; set; }
    [ForeignKey("PpmIssueTemplateId")]
    public virtual PpmIssueTemplate? PpmIssueTemplate { get; set; }
}
