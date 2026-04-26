namespace BlazorApp1.Models;

public class WorkOrderReportDto
{
    // Basic Info
    public int Id { get; set; }
    public string WorkOrderNumber { get; set; } = string.Empty;
    public string ReportedByName { get; set; } = string.Empty;
    public string ReportedByEmail { get; set; } = string.Empty;
    public string ReportedByPhone { get; set; } = string.Empty;

    public string AffectedPersonName { get; set; } = string.Empty;
    public string AffectedPersonEmail { get; set; } = string.Empty;
    public string AffectedPersonPhone { get; set; } = string.Empty;

    public string LoggedByName { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string ServiceType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Discipline { get; set; } = string.Empty;
    public string ContractTitle { get; set; } = string.Empty;
    public string ContractReference { get; set; } = string.Empty;

    // SLA Config for this priority
    public int? SlaRespondMinutes { get; set; }
    public int? SlaAttendMinutes { get; set; }
    public int? SlaResolveMinutes { get; set; }

    // Reporter Details
    public string ReporterEmail { get; set; } = string.Empty;
    public string ReporterPhone { get; set; } = string.Empty;
    public string ReporterJobTitle { get; set; } = string.Empty;
    public string ReporterCompany { get; set; } = string.Empty;

    // Location Hierarchy
    public string BuildingName { get; set; } = string.Empty;
    public string FloorName { get; set; } = string.Empty;
    public string RoomName { get; set; } = string.Empty;
    public string AssetName { get; set; } = string.Empty;

    // SLA Timeline
    public DateTime? ReportedTime { get; set; }
    public DateTime? CreatedTime { get; set; }
    public DateTime? AssignedTime { get; set; }
    public DateTime? RespondedTime { get; set; }
    public DateTime? AttendedTime { get; set; }
    public DateTime? ResolvedTime { get; set; }

    // SLA Due Times & Statuses
    public DateTime? RespondDueTime { get; set; }
    public DateTime? AttendDueTime { get; set; }
    public DateTime? ResolveDueTime { get; set; }
    public string? RespondStatus { get; set; }
    public string? AttendStatus { get; set; }
    public string? ResolveStatus { get; set; }

    // Descriptions
    public string IssueDescription { get; set; } = string.Empty;
    public string ProblemNotes { get; set; } = string.Empty;
    public string CustomerReview { get; set; } = string.Empty;

    // Resources
    public string LeadResourceName { get; set; } = string.Empty;
    public List<string> SupportResources { get; set; } = new();
    public string AssignedByName { get; set; } = string.Empty;
    public DateTime? AssignedByTime { get; set; }
    public List<WorkOrderReportResourceDto> Resources { get; set; } = new();

    // Actions
    public List<WorkOrderReportActionDto> Actions { get; set; } = new();

    // Action Images
    public List<WorkOrderReportActionImageDto> ActionImages { get; set; } = new();

    // Documents
    public List<WorkOrderReportDocumentDto> Documents { get; set; } = new();

    // Materials
    public List<WorkOrderReportMaterialDto> Materials { get; set; } = new();

    // Closure
    public DateTime? ClosedDateTime { get; set; }
    public string VerifiedBy { get; set; } = string.Empty;

    // Variations (VWO)
    public bool IsVariation { get; set; }
    public List<WorkOrderReportVariationDto> Variations { get; set; } = new();
    public decimal TotalVariationAmount => Variations.Sum(v => v.Amount);

    // Variation Audit Logs (Transactions/history)
    public List<WorkOrderReportVariationAuditLogDto> AuditLogs { get; set; } = new();
}

public class WorkOrderReportVariationDto
{
    public int Id { get; set; }
    public string WorkOrderNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string QuoteStatus { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public DateTime? CreatedDate { get; set; }

    // Nested details for parent report
    public List<WorkOrderReportActionDto> Actions { get; set; } = new();
    public List<WorkOrderReportVariationAuditLogDto> AuditLogs { get; set; } = new();
}

public class WorkOrderReportVariationAuditLogDto
{
    public string Action { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string? FieldName { get; set; }
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public string? Notes { get; set; }
}

public class WorkOrderReportResourceDto
{
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime AssignedDate { get; set; }
}

public class WorkOrderReportActionDto
{
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime Actioned { get; set; }
    public string? CompletedBy { get; set; }
    public DateTime? CompletedDate { get; set; }
    public string? Comments { get; set; }
    public string? Remarks { get; set; }
}

public class WorkOrderReportDocumentDto
{
    public string FileName { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public string UploadedBy { get; set; } = string.Empty;
    public DateTime UploadedDate { get; set; }
}

public class WorkOrderReportMaterialDto
{
    public string MaterialName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public DateTime? IssuedTime { get; set; }
    public DateTime? UsedTime { get; set; }
}

public class WorkOrderReportActionImageDto
{
    public string ActionName { get; set; } = string.Empty;
    public string ImageType { get; set; } = "Before"; // Before/After
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string UploadedBy { get; set; } = string.Empty;
    public DateTime UploadedDate { get; set; }
}
