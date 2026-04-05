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
        // New System-Driven SLA: Starts on Assignment
        if (task.AssignedUserId.HasValue)
        {
            task.AssignedDate = DateTime.UtcNow;
            task.RespondBy = task.AssignedDate.Value.AddHours(1);
            task.ResolveBy = task.AssignedDate.Value.AddHours(24);
            task.SLAStatus = "Within SLA";
        }
        else
        {
            task.AssignedDate = null;
            task.RespondBy = null;
            task.ResolveBy = null;
            task.SLAStatus = "Within SLA";
        }
    }

    public void UpdateSLAStatus(WorkOrder task)
    {
        if (task.AssignedUserId == null || !task.RespondBy.HasValue || !task.ResolveBy.HasValue)
        {
            return;
        }

        var now = DateTime.UtcNow;
        var oldStatus = task.SLAStatus;

        if (now > task.ResolveBy)
        {
            task.SLAStatus = "Resolution Breached";
        }
        else if (now > task.RespondBy)
        {
            task.SLAStatus = "Response Breached";
        }
        else
        {
            task.SLAStatus = "Within SLA";
        }
    }

    public async Task<bool> CheckAndLogBreaches(WorkOrder task)
    {
        var oldStatus = task.SLAStatus;
        UpdateSLAStatus(task);

        if (oldStatus != task.SLAStatus)
        {
            if (task.SLAStatus == "Response Breached")
            {
                await LogSlaEvent(task.Id, "SLA Response Breached");
            }
            else if (task.SLAStatus == "Resolution Breached")
            {
                await LogSlaEvent(task.Id, "SLA Resolution Breached");
            }
            return true;
        }

        return false;
    }

    private async Task LogSlaEvent(int workOrderId, string description)
    {
        if (workOrderId == 0) return;

        using var context = _dbFactory.CreateDbContext();
        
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

