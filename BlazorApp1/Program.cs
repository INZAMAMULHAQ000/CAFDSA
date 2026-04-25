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

// Variation Work Order API (V2.md)
app.MapGet("/api/workorders/{parentId}/variations", async (int parentId, IDbContextFactory<CafmDbContext> dbFactory) =>
{
    using var db = dbFactory.CreateDbContext();

    var parent = await db.WorkOrders
        .AsNoTracking()
        .FirstOrDefaultAsync(w => w.Id == parentId);

    if (parent == null)
    {
        return Results.NotFound(new { message = "Parent Work Order not found." });
    }

    // Variations are only supported for RM parent work orders (and parent must not itself be a variation).
    if (parent.IsVariation ||
        !string.Equals((parent.ServiceType ?? "").Trim(), "RM", StringComparison.OrdinalIgnoreCase))
    {
        return Results.Ok(Array.Empty<VariationWorkOrderListDto>());
    }

    var variations = await db.WorkOrders
        .AsNoTracking()
        .Where(w => w.ParentWorkOrderId == parentId && w.IsVariation)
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

app.MapPost("/api/workorders/{parentId}/create-variation", async (int parentId, BlazorApp1.Models.VariationWorkOrderCreateDto dto, IDbContextFactory<CafmDbContext> dbFactory) =>
{
    using var db = dbFactory.CreateDbContext();
    using var transaction = await db.Database.BeginTransactionAsync();

    try
    {
        // 1. Parent must exist
        var parentWo = await db.WorkOrders.FirstOrDefaultAsync(w => w.Id == parentId);
        if (parentWo == null)
        {
            return Results.NotFound(new { message = "Parent Work Order not found." });
        }

        // 2. Parent must NOT be variation
        if (parentWo.IsVariation)
        {
            return Results.BadRequest(new { message = "Variation cannot create another variation." });
        }

        // 3. Parent must be RM
        if (!string.Equals((parentWo.ServiceType ?? "").Trim(), "RM", StringComparison.OrdinalIgnoreCase))
        {
            return Results.BadRequest(new { message = "Variation allowed only for RM Work Orders" });
        }

        // Generate new Task Number
        var lastWo = await db.WorkOrders.OrderByDescending(w => w.Id).FirstOrDefaultAsync();
        int newId = (lastWo?.Id ?? 0) + 1;
        string newTaskNumber = "WO-" + newId.ToString("D6");

        // Create Variation WO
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
            ServiceType = "RM",
            Status = string.IsNullOrWhiteSpace(dto.Status) ? "Quote to be shared" : dto.Status,
            HistoryStatus = "New",
            TaskType = parentWo.TaskType,
            Priority = parentWo.Priority,
            LevelOfCompletion = "New Work Order",
            LoggedBy = "System",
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
        
        // Optional: Update parent WO
        if (parentWo.Status != "Closed")
        {
            parentWo.Status = "Variation Raised";
        }

        await db.SaveChangesAsync();
        await transaction.CommitAsync();

        return Results.Ok(new
        {
            variationWorkOrderId = variationWo.Id,
            parentWorkOrderId = parentWo.Id,
            message = "Variation Work Order created successfully"
        });
    }
    catch (Exception ex)
    {
        await transaction.RollbackAsync();
        return Results.Problem("An error occurred while creating variation: " + ex.Message);
    }
});

app.Run();
