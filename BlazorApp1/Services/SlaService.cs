using BlazorApp1.Models;
using BlazorApp1.Data;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Services;

public class SlaService
{
    private readonly IDbContextFactory<CafmDbContext> _dbFactory;
    private readonly NotificationService _notificationService;

    public SlaService(IDbContextFactory<CafmDbContext> dbFactory, NotificationService notificationService)
    {
        _dbFactory = dbFactory;
        _notificationService = notificationService;
    }

    public void InitializeSla(WorkOrder task)
    {
        // PHASE 2: Default SLA rules (hardcoded)
        // Response SLA = 2 hours from ReportedDate
        // Resolution SLA = 24 hours from ReportedDate
        task.ResponseDueDate = task.ReportedDate.AddHours(2);
        task.ResolutionDueDate = task.ReportedDate.AddHours(24);
    }

    public async Task<bool> CheckAndLogBreaches(WorkOrder task)
    {
        bool changed = false;

        // Retroactive Initialization: If SLA dates are missing (older tickets), set them now
        if (task.ResponseDueDate == null || task.ResolutionDueDate == null)
        {
            InitializeSla(task);
            changed = true;
        }

        var now = DateTime.Now;

        // PHASE 4 & 5: Breach Detection & Event Logging
        // Response SLA
        if (!task.IsResponseBreached && task.ResponseDueDate.HasValue && now > task.ResponseDueDate.Value && task.RespondDate == null)
        {
            task.IsResponseBreached = true;
            await LogSlaBreach(task.Id, "Response SLA breached");
            if (task.AssignedUserId.HasValue)
            {
                await _notificationService.CreateNotification(task.AssignedUserId.Value, "Response SLA Breach", $"WorkOrder {task.TaskNumber} has breached its response SLA.", "SLA", task.Id);
            }
            changed = true;
        }

        // Resolution SLA
        if (!task.IsResolutionBreached && task.ResolutionDueDate.HasValue && now > task.ResolutionDueDate.Value && task.FinishedDate == null)
        {
            task.IsResolutionBreached = true;
            await LogSlaBreach(task.Id, "Resolution SLA breached");
            if (task.AssignedUserId.HasValue)
            {
                await _notificationService.CreateNotification(task.AssignedUserId.Value, "Resolution SLA Breach", $"WorkOrder {task.TaskNumber} has breached its resolution SLA.", "SLA", task.Id);
            }
            changed = true;
        }

        return changed;
    }

    private async Task LogSlaBreach(int workOrderId, string description)
    {
        if (workOrderId == 0) return;

        using var context = _dbFactory.CreateDbContext();
        
        // IMPORTANT: Only log ONCE (avoid duplicates)
        bool alreadyLogged = await context.WorkOrderEvents
            .AnyAsync(e => e.WorkOrderId == workOrderId && e.Description == description);

        if (!alreadyLogged)
        {
            context.WorkOrderEvents.Add(new WorkOrderEvent
            {
                WorkOrderId = workOrderId,
                EventType = "SLA Breach",
                Description = description,
                CreatedDate = DateTime.UtcNow
            });
            await context.SaveChangesAsync();
        }
    }
}
