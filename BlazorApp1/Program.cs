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

app.Run();
