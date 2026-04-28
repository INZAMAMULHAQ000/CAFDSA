using Microsoft.EntityFrameworkCore;
using BlazorApp1.Data;
using BlazorApp1.Components;
using BlazorApp1.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSignalR();

builder.Services.AddDbContextFactory<CafmDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();
builder.Services.AddScoped<BlazorApp1.Services.NotificationService>();
builder.Services.AddScoped<BlazorApp1.Services.NotificationDispatcher>();
builder.Services.AddScoped<BlazorApp1.Services.AuthService>();
builder.Services.AddScoped<BlazorApp1.Services.SlaService>();
builder.Services.AddScoped<BlazorApp1.Services.PpmService>();
builder.Services.AddScoped<BlazorApp1.Services.PpmBulkService>();
builder.Services.AddScoped<BlazorApp1.Services.PpmScheduleMatrixService>();
builder.Services.AddScoped<BlazorApp1.Services.PpmMatrixExportService>();
builder.Services.AddScoped<BlazorApp1.Services.PpmExportService>();
builder.Services.AddScoped<BlazorApp1.Services.HierarchyMaintenanceService>();
builder.Services.AddScoped<BlazorApp1.Services.AssetExportService>();
builder.Services.AddScoped<BlazorApp1.Services.PpmWorkOrderService>();
builder.Services.AddScoped<BlazorApp1.Services.JobPlanningService>();
builder.Services.AddScoped<BlazorApp1.Services.CorrectiveMaintenanceService>();
builder.Services.AddScoped<BlazorApp1.Services.PersonService>();
builder.Services.AddHostedService<BlazorApp1.Services.PpmActivationService>();



var app = builder.Build();

// Initialize Development Seed Data
if (app.Environment.IsDevelopment())
{
    var contextFactory = app.Services.GetRequiredService<IDbContextFactory<CafmDbContext>>();
    using var context = contextFactory.CreateDbContext();
    BlazorApp1.Data.DevDataSeeder.Seed(context);
}


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapHub<BlazorApp1.Hubs.NotificationHub>("/notificationHub");

// Work Order Report API
app.MapGet("/api/workorders/{id}/report", async (int id, IDbContextFactory<CafmDbContext> dbFactory) =>
{
    using var db = dbFactory.CreateDbContext();

    var wo = await db.WorkOrders
        .Include(w => w.ReporterProfile)
        .Include(w => w.AssignedUser)
        .Include(w => w.WorkOrderResources).ThenInclude(r => r.UserAccount)
        .Include(w => w.Materials).ThenInclude(m => m.UsedByUser)
        .Include(w => w.AssignmentHistories).ThenInclude(h => h.ChangedByUser)
        .Include(w => w.Building)
        .Include(w => w.Location)
        .Include(w => w.ActionImages).ThenInclude(i => i.Action)
        .Include(w => w.ActionImages).ThenInclude(i => i.UploadedByUser)
        .FirstOrDefaultAsync(w => w.Id == id);

    if (wo == null) return Results.NotFound();
    if (wo.Status != "Closed") return Results.BadRequest("Report only available for closed work orders.");

    var leadResource = wo.WorkOrderResources.FirstOrDefault(r => r.Role == "Lead");
    var supportResources = wo.WorkOrderResources
        .Where(r => r.Role != "Lead")
        .Select(r => r.UserAccount?.FullName ?? "-")
        .ToList();

    var firstAssignment = wo.AssignmentHistories.OrderBy(h => h.ChangedDate).FirstOrDefault();

    var locationParts = new[] { wo.Building?.Name, wo.Location?.Name }
        .Where(s => !string.IsNullOrEmpty(s));

    var dto = new WorkOrderReportDto
    {
        Id = wo.Id,
        WorkOrderNumber = wo.TaskNumber,
        ReportedByName = wo.ReporterProfile != null
            ? $"{wo.ReporterProfile.FirstName} {wo.ReporterProfile.Surname}".Trim()
            : wo.Reporter,
        LoggedByName = wo.LoggedBy,
        Priority = wo.Priority,
        Description = wo.Description,
        Category = wo.Category,
        Location = wo.Location?.Name ?? string.Empty,
        ReportedTime = wo.ReportedTime ?? wo.ReportedDate,
        CreatedTime = wo.CreatedTime,
        AssignedTime = wo.AssignedTime,
        RespondedTime = wo.RespondActualTime,
        AttendedTime = wo.AttendActualTime,
        ResolvedTime = wo.ResolveActualTime ?? wo.FinishedDate,
        RespondDueTime = wo.RespondDueTime,
        AttendDueTime = wo.AttendDueTime,
        ResolveDueTime = wo.ResolveDueTime,
        RespondStatus = wo.RespondStatus,
        AttendStatus = wo.AttendStatus,
        ResolveStatus = wo.ResolveStatus,
        IssueDescription = wo.Description,
        ProblemNotes = wo.Problem,
        CustomerReview = wo.CustomerReview ?? string.Empty,
        LeadResourceName = leadResource?.UserAccount?.FullName ?? "-",
        SupportResources = supportResources,
        AssignedByName = firstAssignment?.ChangedByUser?.FullName ?? "-",
        AssignedByTime = firstAssignment?.ChangedDate,
        ClosedDateTime = wo.FinishedDate,
        VerifiedBy = wo.AssignedUser?.FullName ?? "-",
        Actions = wo.Actions.Select(a => new WorkOrderReportActionDto
        {
            Name = a.Name,
            Status = a.Status,
            Actioned = a.Actioned,
            CompletedBy = a.CompletedByUser?.FullName,
            CompletedDate = a.CompletedDate,
            Comments = a.Comments,
            Remarks = a.Remarks
        }).ToList(),
        Materials = wo.Materials.Select(m => new WorkOrderReportMaterialDto
        {
            MaterialName = m.ItemName,
            Quantity = m.QuantityUsed,
            Unit = m.Unit ?? string.Empty,
            IssuedTime = null,
            UsedTime = m.UsedDate
        }).ToList(),
        ActionImages = wo.ActionImages.Select(i => new WorkOrderReportActionImageDto
        {
            ActionName = i.Action?.Name ?? "General",
            ImageType = i.ImageType,
            FileName = i.FileName,
            FilePath = i.FilePath,
            UploadedBy = i.UploadedByUser?.FullName ?? "-",
            UploadedDate = i.UploadedDate
        }).ToList()
    };

    return Results.Ok(dto);
});

// PPM Job Plan API
app.MapGet("/api/ppm/{ppmId}/jobplan", async (int ppmId, BlazorApp1.Services.JobPlanningService jobPlanningService) =>
{
    var result = await jobPlanningService.GetJobPlanByPpmIdAsync(ppmId);
    if (result == null) return Results.NotFound(new { message = "No job plan configured" });
    return Results.Ok(result);
});

// ============================================================
// VARIATION WORK ORDER API  (V2 → V7)
// ============================================================

// ── Helper: resolve caller's user ID from query-string ──────
// Endpoints accept ?userId=N so the Blazor page can pass the
// authenticated user's ID without a full auth middleware stack.

// GET  /api/workorders/{parentId}/variations
// Returns all non-deleted variation WOs for a parent.
app.MapGet("/api/workorders/{parentId}/variations", async (int parentId, IDbContextFactory<CafmDbContext> dbFactory) =>
{
    using var db = dbFactory.CreateDbContext();

    var parent = await db.WorkOrders
        .AsNoTracking()
        .FirstOrDefaultAsync(w => w.Id == parentId);

    if (parent == null)
        return Results.NotFound(new { message = "Parent Work Order not found." });

    // Only RM, non-variation parents can have variations
    if (parent.IsVariation ||
        !string.Equals((parent.ServiceType ?? "").Trim(), "RM", StringComparison.OrdinalIgnoreCase))
    {
        return Results.Ok(Array.Empty<VariationWorkOrderListDto>());
    }

    var variations = await db.WorkOrders
        .AsNoTracking()
        .Where(w => w.ParentWorkOrderId == parentId && w.IsVariation && !w.IsDeleted)
        .OrderByDescending(w => w.CreatedTime)
        .ThenByDescending(w => w.ReportedTime)
        .ThenByDescending(w => w.ReportedDate)
        .Select(w => new VariationWorkOrderListDto
        {
            Id = w.Id,
            TaskNumber = w.TaskNumber,
            Status = w.Status,
            QuoteAmount = w.QuoteAmount,
            QuoteStatus = string.IsNullOrWhiteSpace(w.QuoteStatus) ? "\u2014" : w.QuoteStatus,
            JobStatus = string.IsNullOrWhiteSpace(w.JobStatus) ? "\u2014" : w.JobStatus,
            PaymentStatus = string.IsNullOrWhiteSpace(w.PaymentStatus) ? "\u2014" : w.PaymentStatus,
            CreatedDate = w.CreatedTime ?? w.ReportedTime ?? w.ReportedDate
        })
        .ToListAsync();

    return Results.Ok(variations);
});

// POST /api/workorders/{parentId}/create-variation?userId=N
// Creates a new Variation WO.  Requires Admin or Manager role.
app.MapPost("/api/workorders/{parentId}/create-variation", async (
    int parentId,
    BlazorApp1.Models.VariationWorkOrderCreateDto dto,
    IDbContextFactory<CafmDbContext> dbFactory,
    HttpContext httpContext) =>
{
    using var db = dbFactory.CreateDbContext();
    using var transaction = await db.Database.BeginTransactionAsync();

    try
    {
        // ── PERMISSION CHECK (V7 Step 1) ────────────────────────────────
        int.TryParse(httpContext.Request.Query["userId"], out int callerId);
        UserAccount? caller = callerId > 0
            ? await db.UserAccounts.AsNoTracking().FirstOrDefaultAsync(u => u.UserID == callerId)
            : null;

        bool callerCanCreate = caller != null &&
            (caller.AccountProfile is "Admin" or "Manager" ||
             caller.IntuitiveUserRole is "Admin" or "Manager");

        if (!callerCanCreate)
            return Results.Json(new { message = "Only Admins and Managers can create Variation Work Orders." },
                statusCode: 403);

        // ── PARENT VALIDATION ────────────────────────────────────────────
        var parentWo = await db.WorkOrders.FirstOrDefaultAsync(w => w.Id == parentId);
        if (parentWo == null)
            return Results.NotFound(new { message = "Parent Work Order not found." });

        // V7 Edge Case 1: Parent WO is Closed → block
        if (string.Equals(parentWo.Status, "Closed", StringComparison.OrdinalIgnoreCase))
            return Results.Json(
                new { message = "This work order is already closed. You cannot raise a variation against a closed work order." },
                statusCode: 422);

        // V7 Step 5: No variation-of-variation
        if (parentWo.IsVariation)
            return Results.BadRequest(new { message = "A variation cannot be raised against another variation. Please select the original work order." });

        // Must be RM or CM
        bool isRm = string.Equals((parentWo.ServiceType ?? "").Trim(), "RM", StringComparison.OrdinalIgnoreCase);
        bool isCm = string.Equals((parentWo.ServiceType ?? "").Trim(), "CM", StringComparison.OrdinalIgnoreCase);
        
        if (!isRm && !isCm)
            return Results.BadRequest(new { message = "Variations are only supported for Reactive Maintenance (RM) and Corrective Maintenance (CM) work orders." });

        // V7 Edge Case 2: Duplicate spam warning — count active variations
        int existingCount = await db.WorkOrders
            .CountAsync(w => w.ParentWorkOrderId == parentId && w.IsVariation && !w.IsDeleted);
        // Allow creation but include a warning in the response if there are already 5+
        bool duplicateWarning = existingCount >= 5;

        // ── GENERATE TASK NUMBER ─────────────────────────────────────────
        var lastWo = await db.WorkOrders.OrderByDescending(w => w.Id).FirstOrDefaultAsync();
        int newId = (lastWo?.Id ?? 0) + 1;
        string newTaskNumber = "WO-" + newId.ToString("D6");

        // ── CREATE VARIATION WO ──────────────────────────────────────────
        var variationWo = new WorkOrder
        {
            ParentWorkOrderId = parentId,
            IsVariation = true,
            TaskNumber = newTaskNumber,
            TaskId = newTaskNumber,

            // Copy from parent
            AssetId = parentWo.AssetId,
            LocationId = parentWo.LocationId,
            BuildingId = parentWo.BuildingId,
            FloorId = parentWo.FloorId,
            RoomId = parentWo.RoomId,

            ReporterProfileId = parentWo.ReporterProfileId,
            Reporter = parentWo.Reporter,
            Email = parentWo.Email,
            PhoneNo = parentWo.PhoneNo,

            ReportedByName = parentWo.ReportedByName,
            ReportedByEmail = parentWo.ReportedByEmail,
            ReportedByPhone = parentWo.ReportedByPhone,

            AffectedPersonName = parentWo.AffectedPersonName,
            AffectedPersonEmail = parentWo.AffectedPersonEmail,
            AffectedPersonPhone = parentWo.AffectedPersonPhone,

            ContractId = parentWo.ContractId,
            Department = parentWo.Department,
            Discipline = parentWo.Discipline,
            Item = parentWo.Item,
            Description = parentWo.Description,

            // Required Defaults
            ServiceType = isCm ? "CM" : "RM", // Preserve parent service type
            Status = string.IsNullOrWhiteSpace(dto.Status) ? "Quote to be shared" : dto.Status,
            HistoryStatus = "New",
            TaskType = parentWo.TaskType,
            Priority = parentWo.Priority,
            LevelOfCompletion = "New Work Order",
            LoggedBy = caller?.FullName ?? "System",
            ReportedDate = DateTime.Now,
            CreatedTime = DateTime.Now,
            ReportedTime = DateTime.Now,

            // Variation specific fields
            QuoteNo = dto.QuoteNo,
            QuoteDate = dto.QuoteDate,
            QuoteDescription = dto.QuoteDescription,
            QuoteAmount = dto.QuoteAmount,
            QuoteStatus = dto.QuoteStatus,
            ApprovalDate = dto.ApprovalDate,
            ResourceType = dto.ResourceType,
            JobStatus = dto.JobStatus,
            JobCompletionDate = dto.JobCompletionDate,
            JcrStatus = dto.JcrStatus,
            InvoiceNo = dto.InvoiceNo,
            PaymentStatus = dto.PaymentStatus
        };

        db.WorkOrders.Add(variationWo);

        // Update parent status
        if (!string.Equals(parentWo.Status, "Closed", StringComparison.OrdinalIgnoreCase))
            parentWo.Status = "Variation Raised";

        await db.SaveChangesAsync();

        // ── AUDIT LOG: Created (V7 Step 2) ──────────────────────────────
        db.VariationAuditLogs.Add(new VariationAuditLog
        {
            VariationWorkOrderId = variationWo.Id,
            Action = "Created",
            UserId = callerId > 0 ? callerId : null,
            UserName = caller?.FullName ?? "System",
            Timestamp = DateTime.UtcNow,
            FieldName = "Status",
            OldValue = null,
            NewValue = variationWo.Status,
            Notes = $"Variation WO created against parent {parentWo.TaskNumber}"
        });

        await db.SaveChangesAsync();
        await transaction.CommitAsync();

        return Results.Ok(new
        {
            variationWorkOrderId = variationWo.Id,
            parentWorkOrderId = parentWo.Id,
            message = "Variation Work Order created successfully",
            duplicateWarning = duplicateWarning
                ? $"Note: This parent already has {existingCount} active variations. Please confirm this is intentional."
                : null
        });
    }
    catch (Exception ex)
    {
        await transaction.RollbackAsync();
        return Results.Problem("An error occurred while creating the variation: " + ex.Message);
    }
});

// PUT /api/workorders/{id}/variation?userId=N
// Updates a Variation WO with full validation, permission checks, and audit logging.
app.MapPut("/api/workorders/{id}/variation", async (
    int id,
    BlazorApp1.Models.VariationWorkOrderUpdateDto dto,
    IDbContextFactory<CafmDbContext> dbFactory,
    HttpContext httpContext) =>
{
    using var db = dbFactory.CreateDbContext();
    using var transaction = await db.Database.BeginTransactionAsync();

    try
    {
        // ── PERMISSION CHECK ─────────────────────────────────────────────
        int.TryParse(httpContext.Request.Query["userId"], out int callerId);
        UserAccount? caller = callerId > 0
            ? await db.UserAccounts.AsNoTracking().FirstOrDefaultAsync(u => u.UserID == callerId)
            : null;

        bool isTechnician = caller != null &&
            (caller.AccountProfile is "Technician" || caller.IntuitiveUserRole is "Technician");
        bool canManage = caller != null &&
            (caller.AccountProfile is "Admin" or "Manager" ||
             caller.IntuitiveUserRole is "Admin" or "Manager");

        if (caller == null)
            return Results.Json(new { message = "You must be logged in to update a Variation Work Order." }, statusCode: 401);

        if (isTechnician)
            return Results.Json(new { message = "Technicians can view Variation Work Orders but cannot make changes." }, statusCode: 403);

        if (!canManage)
            return Results.Json(new { message = "Only Admins and Managers can update Variation Work Orders." }, statusCode: 403);

        // ── LOAD RECORD ──────────────────────────────────────────────────
        var wo = await db.WorkOrders.FirstOrDefaultAsync(w => w.Id == id && w.IsVariation);
        if (wo == null)
            return Results.NotFound(new { message = "Variation Work Order not found." });

        if (wo.IsDeleted)
            return Results.Json(new { message = "This Variation Work Order has been removed and can no longer be edited." }, statusCode: 410);

        // ── LOCK: Paid/Closed WOs are read-only (V5 Step 7) ─────────────
        if (wo.Status is "Paid" or "Closed")
            return Results.Json(new { message = "This Variation Work Order is closed and locked. No further changes are allowed." }, statusCode: 422);

        // ── WORKFLOW VALIDATION (V5 + V7) ────────────────────────────────
        // Rule: Quote must have an amount before progressing
        if (dto.QuoteStatus is "Approved" or "Sent" && (dto.QuoteAmount == null || dto.QuoteAmount <= 0))
            return Results.Json(new { message = "Please enter a Quote Amount before changing the Quote Status." }, statusCode: 422);

        // Rule: Only Admin/Manager can approve a quote
        if (dto.QuoteStatus == "Approved" && !canManage)
            return Results.Json(new { message = "Only a Manager or Admin can approve a quote." }, statusCode: 403);

        // Rule: Job fields require approved quote
        if (!string.IsNullOrEmpty(dto.JobStatus) && wo.QuoteStatus != "Approved" && dto.QuoteStatus != "Approved")
            return Results.Json(new { message = "You must approve the quote before starting the job." }, statusCode: 422);

        // Rule: Invoice requires completed job
        if (!string.IsNullOrEmpty(dto.InvoiceNo) && dto.JobStatus != "Completed" && wo.JobStatus != "Completed")
            return Results.Json(new { message = "You can only raise an invoice after the job is completed." }, statusCode: 422);

        // Rule: Payment requires invoice
        if (!string.IsNullOrEmpty(dto.PaymentStatus) && string.IsNullOrEmpty(dto.InvoiceNo) && string.IsNullOrEmpty(wo.InvoiceNo))
            return Results.Json(new { message = "Please enter an Invoice Number before updating the payment status." }, statusCode: 422);

        // Rule: Closed requires Paid
        if (dto.Status == "Closed" && dto.PaymentStatus != "Paid" && wo.PaymentStatus != "Paid")
            return Results.Json(new { message = "The work order can only be closed after payment is marked as Paid." }, statusCode: 422);

        // ── CAPTURE OLD VALUES FOR AUDIT ─────────────────────────────────
        var auditEntries = new List<VariationAuditLog>();

        void TrackChange(string field, string? oldVal, string? newVal)
        {
            if (string.Equals(oldVal ?? "", newVal ?? "", StringComparison.Ordinal)) return;
            auditEntries.Add(new VariationAuditLog
            {
                VariationWorkOrderId = wo.Id,
                Action = field switch
                {
                    "Status" => "StatusChanged",
                    "QuoteStatus" or "QuoteAmount" or "QuoteNo" or "QuoteDescription" => "QuoteUpdated",
                    "PaymentStatus" or "InvoiceNo" => "PaymentUpdated",
                    _ => "Updated"
                },
                UserId = callerId > 0 ? callerId : null,
                UserName = caller?.FullName ?? "System",
                Timestamp = DateTime.UtcNow,
                FieldName = field,
                OldValue = oldVal,
                NewValue = newVal
            });
        }

        // ── APPLY CHANGES ────────────────────────────────────────────────
        TrackChange("Status", wo.Status, dto.Status);
        TrackChange("QuoteNo", wo.QuoteNo, dto.QuoteNo);
        TrackChange("QuoteDate", wo.QuoteDate?.ToString("O"), dto.QuoteDate?.ToString("O"));
        TrackChange("QuoteDescription", wo.QuoteDescription, dto.QuoteDescription);
        TrackChange("QuoteAmount", wo.QuoteAmount?.ToString(), dto.QuoteAmount?.ToString());
        TrackChange("QuoteStatus", wo.QuoteStatus, dto.QuoteStatus);
        TrackChange("ApprovalDate", wo.ApprovalDate?.ToString("O"), dto.ApprovalDate?.ToString("O"));
        TrackChange("ResourceType", wo.ResourceType, dto.ResourceType);
        TrackChange("JobStatus", wo.JobStatus, dto.JobStatus);
        TrackChange("JobCompletionDate", wo.JobCompletionDate?.ToString("O"), dto.JobCompletionDate?.ToString("O"));
        TrackChange("JcrStatus", wo.JcrStatus, dto.JcrStatus);
        TrackChange("InvoiceNo", wo.InvoiceNo, dto.InvoiceNo);
        TrackChange("PaymentStatus", wo.PaymentStatus, dto.PaymentStatus);

        wo.Status = dto.Status ?? wo.Status;
        wo.QuoteNo = dto.QuoteNo;
        wo.QuoteDate = dto.QuoteDate;
        wo.QuoteDescription = dto.QuoteDescription;
        wo.QuoteAmount = dto.QuoteAmount;
        wo.QuoteStatus = dto.QuoteStatus;
        wo.ApprovalDate = dto.ApprovalDate;
        wo.ResourceType = dto.ResourceType;
        wo.JobStatus = dto.JobStatus;
        wo.JobCompletionDate = dto.JobCompletionDate;
        wo.JcrStatus = dto.JcrStatus;
        wo.InvoiceNo = dto.InvoiceNo;
        wo.PaymentStatus = dto.PaymentStatus;

        if (auditEntries.Any())
            db.VariationAuditLogs.AddRange(auditEntries);

        await db.SaveChangesAsync();
        await transaction.CommitAsync();

        return Results.Ok(new { message = "Variation Work Order updated successfully." });
    }
    catch (Exception ex)
    {
        await transaction.RollbackAsync();
        return Results.Problem("An error occurred while updating the variation: " + ex.Message);
    }
});

// DELETE /api/workorders/{id}/variation?userId=N
// Soft-deletes a Variation WO. Financial/audit trace is preserved.
app.MapDelete("/api/workorders/{id}/variation", async (
    int id,
    IDbContextFactory<CafmDbContext> dbFactory,
    HttpContext httpContext) =>
{
    using var db = dbFactory.CreateDbContext();

    int.TryParse(httpContext.Request.Query["userId"], out int callerId);
    UserAccount? caller = callerId > 0
        ? await db.UserAccounts.AsNoTracking().FirstOrDefaultAsync(u => u.UserID == callerId)
        : null;

    bool isAdmin = caller != null &&
        (caller.AccountProfile == "Admin" || caller.IntuitiveUserRole == "Admin");

    if (!isAdmin)
        return Results.Json(new { message = "Only Admins can remove a Variation Work Order." }, statusCode: 403);

    var wo = await db.WorkOrders.FirstOrDefaultAsync(w => w.Id == id && w.IsVariation);
    if (wo == null)
        return Results.NotFound(new { message = "Variation Work Order not found." });

    if (wo.IsDeleted)
        return Results.Json(new { message = "This Variation Work Order has already been removed." }, statusCode: 410);

    // Soft delete — never hard delete (V7 Step 3)
    wo.IsDeleted = true;
    wo.DeletedAt = DateTime.UtcNow;
    wo.DeletedByUserId = callerId > 0 ? callerId : null;

    db.VariationAuditLogs.Add(new VariationAuditLog
    {
        VariationWorkOrderId = wo.Id,
        Action = "Deleted",
        UserId = callerId > 0 ? callerId : null,
        UserName = caller?.FullName ?? "System",
        Timestamp = DateTime.UtcNow,
        FieldName = "IsDeleted",
        OldValue = "false",
        NewValue = "true",
        Notes = "Soft-deleted by Admin. Financial record preserved."
    });

    await db.SaveChangesAsync();
    return Results.Ok(new { message = "Variation Work Order has been removed. The financial record is preserved for audit purposes." });
});

// GET /api/workorders/{id}/variation/audit
// Returns the full audit trail for a Variation WO.
app.MapGet("/api/workorders/{id}/variation/audit", async (
    int id,
    IDbContextFactory<CafmDbContext> dbFactory,
    HttpContext httpContext) =>
{
    using var db = dbFactory.CreateDbContext();

    int.TryParse(httpContext.Request.Query["userId"], out int callerId);
    UserAccount? caller = callerId > 0
        ? await db.UserAccounts.AsNoTracking().FirstOrDefaultAsync(u => u.UserID == callerId)
        : null;

    bool canView = caller != null &&
        (caller.AccountProfile is "Admin" or "Manager" ||
         caller.IntuitiveUserRole is "Admin" or "Manager");

    if (!canView)
        return Results.Json(new { message = "Only Admins and Managers can view the audit trail." }, statusCode: 403);

    var logs = await db.VariationAuditLogs
        .AsNoTracking()
        .Where(a => a.VariationWorkOrderId == id)
        .OrderByDescending(a => a.Timestamp)
        .Select(a => new
        {
            a.Id,
            a.Action,
            a.UserName,
            a.Timestamp,
            a.FieldName,
            a.OldValue,
            a.NewValue,
            a.Notes
        })
        .ToListAsync();

    return Results.Ok(logs);
});

// GET /api/variation/consistency-check
// V7 Step 5: Data consistency validation — Admin only.
app.MapGet("/api/variation/consistency-check", async (
    IDbContextFactory<CafmDbContext> dbFactory,
    HttpContext httpContext) =>
{
    using var db = dbFactory.CreateDbContext();

    int.TryParse(httpContext.Request.Query["userId"], out int callerId);
    UserAccount? caller = callerId > 0
        ? await db.UserAccounts.AsNoTracking().FirstOrDefaultAsync(u => u.UserID == callerId)
        : null;

    bool isAdmin = caller != null &&
        (caller.AccountProfile == "Admin" || caller.IntuitiveUserRole == "Admin");

    if (!isAdmin)
        return Results.Json(new { message = "Only Admins can run consistency checks." }, statusCode: 403);

    // Check 1: Variations without a ParentId
    var orphaned = await db.WorkOrders
        .AsNoTracking()
        .Where(w => w.IsVariation && w.ParentWorkOrderId == null)
        .Select(w => new { w.Id, w.TaskNumber })
        .ToListAsync();

    // Check 2: Variations pointing to another variation
    var variationIds = await db.WorkOrders
        .AsNoTracking()
        .Where(w => w.IsVariation)
        .Select(w => w.Id)
        .ToListAsync();

    var chainedVariations = await db.WorkOrders
        .AsNoTracking()
        .Where(w => w.IsVariation && w.ParentWorkOrderId != null && variationIds.Contains(w.ParentWorkOrderId!.Value))
        .Select(w => new { w.Id, w.TaskNumber, w.ParentWorkOrderId })
        .ToListAsync();

    return Results.Ok(new
    {
        orphanedVariations = orphaned,
        chainedVariations = chainedVariations,
        isHealthy = !orphaned.Any() && !chainedVariations.Any(),
        summary = $"{orphaned.Count} orphaned, {chainedVariations.Count} chained (variation-of-variation) records found."
    });
});

// ====================================================
// CORRECTIVE MAINTENANCE (CM) API ENDPOINTS
// ====================================================

// POST /api/cm/create?userId=N
// Technician creates a new CM Work Order
app.MapPost("/api/cm/create", async (
    BlazorApp1.Models.CorrectiveMaintenanceCreateDto dto,
    IDbContextFactory<CafmDbContext> dbFactory,
    BlazorApp1.Services.CorrectiveMaintenanceService cmService,
    HttpContext httpContext) =>
{
    try
    {
        // Get caller
        int.TryParse(httpContext.Request.Query["userId"], out int callerId);
        if (callerId == 0)
            return Results.Json(new { message = "User ID is required." }, statusCode: 400);

        using var db = dbFactory.CreateDbContext();
        var caller = await db.UserAccounts.AsNoTracking().FirstOrDefaultAsync(u => u.UserID == callerId);
        if (caller == null)
            return Results.Json(new { message = "User not found." }, statusCode: 404);

        // Technicians, Resources, Admins, and Managers can create CM
        bool canCreate = caller.AccountProfile is "Technician" or "Resource" or "Admin" or "Manager" ||
                        caller.IntuitiveUserRole is "Technician" or "Resource" or "Admin" or "Manager";

        if (!canCreate)
            return Results.Json(new { message = "Only Technicians, Resources, Admins, and Managers can create CM Work Orders." }, statusCode: 403);

        var workOrder = await cmService.CreateCorrectiveWorkOrder(
            callerId,
            dto.AssetId,
            dto.Description,
            dto.IsNonContract,
            dto.Priority,
            dto.Remarks);

        return Results.Ok(new
        {
            workOrderId = workOrder.Id,
            taskNumber = workOrder.TaskNumber,
            message = "Corrective Work Order created successfully and is pending review."
        });
    }
    catch (Exception ex)
    {
        return Results.Problem("An error occurred while creating the CM Work Order: " + ex.Message);
    }
});

// POST /api/cm/{id}/approve?userId=N
// Admin approves a CM Work Order
app.MapPost("/api/cm/{id}/approve", async (
    int id,
    IDbContextFactory<CafmDbContext> dbFactory,
    BlazorApp1.Services.CorrectiveMaintenanceService cmService,
    HttpContext httpContext) =>
{
    try
    {
        int.TryParse(httpContext.Request.Query["userId"], out int callerId);
        if (callerId == 0)
            return Results.Json(new { message = "User ID is required." }, statusCode: 400);

        using var db = dbFactory.CreateDbContext();
        var caller = await db.UserAccounts.AsNoTracking().FirstOrDefaultAsync(u => u.UserID == callerId);
        if (caller == null)
            return Results.Json(new { message = "User not found." }, statusCode: 404);

        bool canApprove = caller.AccountProfile is "Admin" or "Manager" ||
                         caller.IntuitiveUserRole is "Admin" or "Manager";

        if (!canApprove)
            return Results.Json(new { message = "Only Admins and Managers can approve CM Work Orders." }, statusCode: 403);

        var success = await cmService.ApproveCorrectiveWorkOrder(id, callerId);
        if (!success)
            return Results.NotFound(new { message = "CM Work Order not found." });

        return Results.Ok(new { message = "CM Work Order approved successfully." });
    }
    catch (Exception ex)
    {
        return Results.Problem("An error occurred while approving the CM Work Order: " + ex.Message);
    }
});

// POST /api/cm/{id}/reject?userId=N
// Admin rejects a CM Work Order
app.MapPost("/api/cm/{id}/reject", async (
    int id,
    BlazorApp1.Models.CorrectiveMaintenanceRejectDto dto,
    IDbContextFactory<CafmDbContext> dbFactory,
    BlazorApp1.Services.CorrectiveMaintenanceService cmService,
    HttpContext httpContext) =>
{
    try
    {
        int.TryParse(httpContext.Request.Query["userId"], out int callerId);
        if (callerId == 0)
            return Results.Json(new { message = "User ID is required." }, statusCode: 400);

        using var db = dbFactory.CreateDbContext();
        var caller = await db.UserAccounts.AsNoTracking().FirstOrDefaultAsync(u => u.UserID == callerId);
        if (caller == null)
            return Results.Json(new { message = "User not found." }, statusCode: 404);

        bool canReject = caller.AccountProfile is "Admin" or "Manager" ||
                        caller.IntuitiveUserRole is "Admin" or "Manager";

        if (!canReject)
            return Results.Json(new { message = "Only Admins and Managers can reject CM Work Orders." }, statusCode: 403);

        var success = await cmService.RejectCorrectiveWorkOrder(id, callerId, dto.RejectionReason);
        if (!success)
            return Results.NotFound(new { message = "CM Work Order not found." });

        return Results.Ok(new { message = "CM Work Order rejected successfully." });
    }
    catch (Exception ex)
    {
        return Results.Problem("An error occurred while rejecting the CM Work Order: " + ex.Message);
    }
});

// POST /api/cm/{id}/assign?userId=N
// Admin assigns a technician to an approved CM Work Order (SLA starts here)
app.MapPost("/api/cm/{id}/assign", async (
    int id,
    BlazorApp1.Models.CorrectiveMaintenanceAssignDto dto,
    IDbContextFactory<CafmDbContext> dbFactory,
    BlazorApp1.Services.CorrectiveMaintenanceService cmService,
    HttpContext httpContext) =>
{
    try
    {
        int.TryParse(httpContext.Request.Query["userId"], out int callerId);
        if (callerId == 0)
            return Results.Json(new { message = "User ID is required." }, statusCode: 400);

        using var db = dbFactory.CreateDbContext();
        var caller = await db.UserAccounts.AsNoTracking().FirstOrDefaultAsync(u => u.UserID == callerId);
        if (caller == null)
            return Results.Json(new { message = "User not found." }, statusCode: 404);

        bool canAssign = caller.AccountProfile is "Admin" or "Manager" ||
                        caller.IntuitiveUserRole is "Admin" or "Manager";

        if (!canAssign)
            return Results.Json(new { message = "Only Admins and Managers can assign CM Work Orders." }, statusCode: 403);

        var success = await cmService.AssignCorrectiveWorkOrder(id, dto.AssignedUserId, callerId);
        if (!success)
            return Results.NotFound(new { message = "CM Work Order not found." });

        return Results.Ok(new { message = "CM Work Order assigned successfully. SLA is now active." });
    }
    catch (Exception ex)
    {
        return Results.Problem("An error occurred while assigning the CM Work Order: " + ex.Message);
    }
});

// POST /api/cm/{id}/start?userId=N
// Technician starts work on assigned CM
app.MapPost("/api/cm/{id}/start", async (
    int id,
    IDbContextFactory<CafmDbContext> dbFactory,
    BlazorApp1.Services.CorrectiveMaintenanceService cmService,
    HttpContext httpContext) =>
{
    try
    {
        int.TryParse(httpContext.Request.Query["userId"], out int callerId);
        if (callerId == 0)
            return Results.Json(new { message = "User ID is required." }, statusCode: 400);

        var success = await cmService.StartCorrectiveWorkOrder(id, callerId);
        if (!success)
            return Results.NotFound(new { message = "CM Work Order not found." });

        return Results.Ok(new { message = "CM Work Order started successfully." });
    }
    catch (Exception ex)
    {
        return Results.Problem("An error occurred while starting the CM Work Order: " + ex.Message);
    }
});

// POST /api/cm/{id}/complete?userId=N
// Technician marks CM as completed
app.MapPost("/api/cm/{id}/complete", async (
    int id,
    BlazorApp1.Models.CorrectiveMaintenanceCompleteDto dto,
    IDbContextFactory<CafmDbContext> dbFactory,
    BlazorApp1.Services.CorrectiveMaintenanceService cmService,
    HttpContext httpContext) =>
{
    try
    {
        int.TryParse(httpContext.Request.Query["userId"], out int callerId);
        if (callerId == 0)
            return Results.Json(new { message = "User ID is required." }, statusCode: 400);

        var success = await cmService.CompleteCorrectiveWorkOrder(id, callerId, dto.CompletionNotes);
        if (!success)
            return Results.NotFound(new { message = "CM Work Order not found." });

        return Results.Ok(new { message = "CM Work Order completed and is pending verification." });
    }
    catch (Exception ex)
    {
        return Results.Problem("An error occurred while completing the CM Work Order: " + ex.Message);
    }
});

// POST /api/cm/{id}/verify?userId=N
// Admin verifies completed CM
app.MapPost("/api/cm/{id}/verify", async (
    int id,
    IDbContextFactory<CafmDbContext> dbFactory,
    BlazorApp1.Services.CorrectiveMaintenanceService cmService,
    HttpContext httpContext) =>
{
    try
    {
        int.TryParse(httpContext.Request.Query["userId"], out int callerId);
        if (callerId == 0)
            return Results.Json(new { message = "User ID is required." }, statusCode: 400);

        using var db = dbFactory.CreateDbContext();
        var caller = await db.UserAccounts.AsNoTracking().FirstOrDefaultAsync(u => u.UserID == callerId);
        if (caller == null)
            return Results.Json(new { message = "User not found." }, statusCode: 404);

        bool canVerify = caller.AccountProfile is "Admin" or "Manager" ||
                        caller.IntuitiveUserRole is "Admin" or "Manager";

        if (!canVerify)
            return Results.Json(new { message = "Only Admins and Managers can verify CM Work Orders." }, statusCode: 403);

        var success = await cmService.VerifyCorrectiveWorkOrder(id, callerId);
        if (!success)
            return Results.NotFound(new { message = "CM Work Order not found." });

        return Results.Ok(new { message = "CM Work Order verified successfully." });
    }
    catch (Exception ex)
    {
        return Results.Problem("An error occurred while verifying the CM Work Order: " + ex.Message);
    }
});

// POST /api/cm/{id}/close?userId=N
// Admin closes verified CM
app.MapPost("/api/cm/{id}/close", async (
    int id,
    IDbContextFactory<CafmDbContext> dbFactory,
    BlazorApp1.Services.CorrectiveMaintenanceService cmService,
    HttpContext httpContext) =>
{
    try
    {
        int.TryParse(httpContext.Request.Query["userId"], out int callerId);
        if (callerId == 0)
            return Results.Json(new { message = "User ID is required." }, statusCode: 400);

        using var db = dbFactory.CreateDbContext();
        var caller = await db.UserAccounts.AsNoTracking().FirstOrDefaultAsync(u => u.UserID == callerId);
        if (caller == null)
            return Results.Json(new { message = "User not found." }, statusCode: 404);

        bool canClose = caller.AccountProfile is "Admin" or "Manager" ||
                       caller.IntuitiveUserRole is "Admin" or "Manager";

        if (!canClose)
            return Results.Json(new { message = "Only Admins and Managers can close CM Work Orders." }, statusCode: 403);

        var success = await cmService.CloseCorrectiveWorkOrder(id, callerId);
        if (!success)
            return Results.NotFound(new { message = "CM Work Order not found." });

        return Results.Ok(new { message = "CM Work Order closed successfully." });
    }
    catch (Exception ex)
    {
        return Results.Problem("An error occurred while closing the CM Work Order: " + ex.Message);
    }
});

// GET /api/cm/pending-review
// Get all CM Work Orders pending admin review
app.MapGet("/api/cm/pending-review", async (
    IDbContextFactory<CafmDbContext> dbFactory,
    BlazorApp1.Services.CorrectiveMaintenanceService cmService) =>
{
    try
    {
        var workOrders = await cmService.GetPendingReviewWorkOrders();
        return Results.Ok(workOrders);
    }
    catch (Exception ex)
    {
        return Results.Problem("An error occurred while fetching pending CM Work Orders: " + ex.Message);
    }
});

// GET /api/cm/assigned?userId=N
// Get CM Work Orders assigned to a technician
app.MapGet("/api/cm/assigned", async (
    IDbContextFactory<CafmDbContext> dbFactory,
    BlazorApp1.Services.CorrectiveMaintenanceService cmService,
    HttpContext httpContext) =>
{
    try
    {
        int.TryParse(httpContext.Request.Query["userId"], out int userId);
        if (userId == 0)
            return Results.Json(new { message = "User ID is required." }, statusCode: 400);

        var workOrders = await cmService.GetAssignedWorkOrders(userId);
        return Results.Ok(workOrders);
    }
    catch (Exception ex)
    {
        return Results.Problem("An error occurred while fetching assigned CM Work Orders: " + ex.Message);
    }
});

// GET /api/cm/{id}
// Get CM Work Order details
app.MapGet("/api/cm/{id}", async (
    int id,
    IDbContextFactory<CafmDbContext> dbFactory,
    BlazorApp1.Services.CorrectiveMaintenanceService cmService) =>
{
    try
    {
        var workOrder = await cmService.GetWorkOrderDetails(id);
        if (workOrder == null)
            return Results.NotFound(new { message = "CM Work Order not found." });

        return Results.Ok(workOrder);
    }
    catch (Exception ex)
    {
        return Results.Problem("An error occurred while fetching CM Work Order details: " + ex.Message);
    }
});

// ====================================================
// PEOPLE MANAGEMENT API ENDPOINTS
// ====================================================

// POST /api/people
// Create a Person with multiple roles, role-specific details, and optional login
app.MapPost("/api/people", async (
    BlazorApp1.Models.DTOs.CreatePersonDto dto,
    BlazorApp1.Services.PersonService personService) =>
{
    try
    {
        var result = await personService.CreatePersonAsync(dto);
        return Results.Ok(result);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
    catch (Exception ex)
    {
        return Results.Problem("An error occurred while creating the person: " + ex.Message);
    }
});

app.Run();
