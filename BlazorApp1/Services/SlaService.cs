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
        if (task.AssignedUserId.HasValue)
        {
            var now = DateTime.UtcNow;
            task.AssignedDate = now;

            // Check if Reactive Maintenance (RM) — strict 60-min total SLA
            bool isReactiveMaintenance = task.ServiceType == "RM";

            if (isReactiveMaintenance)
            {
                // Reactive: Entire job must be done in 60 minutes
                // Response = 15 min (attend), Resolution = 60 min (complete)
                task.ResponseDueDate = now.AddMinutes(15);
                task.ResolutionDueDate = now.AddMinutes(60);

                // Reactive SLA countdown = 60 mins
                task.SLAStartTime = now;
                task.SLADueTime = now.AddMinutes(60);
                task.Priority = "Critical";
            }
            else
            {
                // Standard SLA: 1h Response, 4h Resolution
                task.ResponseDueDate = now.AddHours(1);
                task.ResolutionDueDate = now.AddHours(4);
                task.SLAStartTime = null;
                task.SLADueTime = null;
            }

            // Initialize Breach Flags
            task.IsResponseBreached = false;
            task.IsResolutionBreached = false;
            task.IsResponseWarningSent = false;
            task.IsResolutionWarningSent = false;

            // Legacy compatibility
            task.RespondBy = task.ResponseDueDate;
            task.ResolveBy = task.ResolutionDueDate;
            task.SLAStatus = "Within SLA";
        }
        else
        {
            task.AssignedDate = null;
            task.ResponseDueDate = null;
            task.ResolutionDueDate = null;
            task.SLAStartTime = null;
            task.SLADueTime = null;
            task.RespondBy = null;
            task.ResolveBy = null;
            task.SLAStatus = "Within SLA";
        }
    }

    public async Task<bool> MonitorSla(WorkOrder task)
    {
        if (task.AssignedUserId == null || !task.ResponseDueDate.HasValue || !task.ResolutionDueDate.HasValue)
        {
            return false;
        }

        var now = DateTime.UtcNow;
        bool changed = false;

        // 1. Dynamic Reactive SLA Monitoring (RM = 60 min hard limit)
        if (task.ServiceType == "RM" && task.SLADueTime.HasValue && !task.SLAStatus.Contains("Breached"))
        {
            if (now > task.SLADueTime.Value)
            {
                task.SLAStatus = "Reactive Breached";
                task.IsResolutionBreached = true;
                await LogSlaEvent(task.Id, "60-Min Reactive SLA Breached");
                await NotifySlaBreach(task, "60-Min Reactive");
                changed = true;
            }
        }
 
        // 2. Response SLA Monitoring
        if (!task.IsResponseBreached)
        {
            if (now > task.ResponseDueDate.Value)
            {
                task.IsResponseBreached = true;
                task.SLAStatus = "Response Breached";
                await LogSlaEvent(task.Id, "Response SLA Breached");
                await NotifySlaBreach(task, "Response");
                changed = true;
            }
            else if (!task.IsResponseWarningSent && task.AssignedDate.HasValue)
            {
                // Warning Stage: 75% of SLA time
                var duration = task.ResponseDueDate.Value - task.AssignedDate.Value;
                var warningTime = task.AssignedDate.Value.Add(duration * 0.75);
                if (now >= warningTime)
                {
                    task.IsResponseWarningSent = true;
                    await LogSlaEvent(task.Id, "Response SLA nearing breach");
                    await NotifySlaWarning(task, "Response");
                    changed = true;
                }
            }
        }

        // 2. Resolution SLA Monitoring
        if (!task.IsResolutionBreached)
        {
            if (now > task.ResolutionDueDate.Value)
            {
                task.IsResolutionBreached = true;
                task.SLAStatus = "Resolution Breached";
                await LogSlaEvent(task.Id, "Resolution SLA Breached");
                await NotifySlaBreach(task, "Resolution");
                changed = true;
            }
            else if (!task.IsResolutionWarningSent && task.AssignedDate.HasValue)
            {
                // Warning Stage: 75% of SLA time
                var duration = task.ResolutionDueDate.Value - task.AssignedDate.Value;
                var warningTime = task.AssignedDate.Value.Add(duration * 0.75);
                if (now >= warningTime)
                {
                    task.IsResolutionWarningSent = true;
                    await LogSlaEvent(task.Id, "Resolution SLA nearing breach");
                    await NotifySlaWarning(task, "Resolution");
                    changed = true;
                }
            }
        }

        return changed;
    }

    private async Task NotifySlaBreach(WorkOrder task, string type)
    {
        var title = $"{type} SLA Breached!";
        var message = $"Work Order #{task.TaskNumber} has breached its {type} SLA.";
        await BroadcastToAssignedAndAdmins(task, title, message, "SLA");
    }

    private async Task NotifySlaWarning(WorkOrder task, string type)
    {
        var title = $"{type} SLA Nearing Breach";
        var message = $"Work Order #{task.TaskNumber} is at 75% of its {type} SLA time.";
        await BroadcastToAssignedAndAdmins(task, title, message, "SLA");
    }

    private async Task BroadcastToAssignedAndAdmins(WorkOrder task, string title, string message, string category)
    {
        using var context = _dbFactory.CreateDbContext();
        
        // Notify Assigned User
        if (task.AssignedUserId.HasValue)
        {
            await _notificationService.CreateNotification(task.AssignedUserId.Value, title, message, category, task.Id);
        }

        // Notify Additional Resources
        var resourceIds = await context.WorkOrderResources
            .Where(r => r.WorkOrderId == task.Id && r.UserId != task.AssignedUserId)
            .Select(r => r.UserId)
            .ToListAsync();

        foreach (var resourceId in resourceIds)
        {
            await _notificationService.CreateNotification(resourceId, title, message, category, task.Id);
        }

        // Notify Admins
        var admins = await context.UserAccounts
            .Where(u => u.AccountProfile == "Admin" || u.IntuitiveUserRole == "Admin")
            .Select(u => u.UserID)
            .ToListAsync();

        foreach (var adminId in admins)
        {
            if (adminId != task.AssignedUserId && !resourceIds.Contains(adminId))
            {
                await _notificationService.CreateNotification(adminId, title, message, category, task.Id);
            }
        }
    }

    public async Task<bool> CheckAndLogBreaches(WorkOrder task)
    {
        // Now unified into MonitorSla
        return await MonitorSla(task);
    }

    public void UpdateSLAStatus(WorkOrder task)
    {
        // Status is now updated inside MonitorSla or via Initialize
        if (task.SLAStatus == "Reactive Breached") return; // Keep it
        if (task.IsResolutionBreached) task.SLAStatus = "Resolution Breached";
        else if (task.IsResponseBreached) task.SLAStatus = "Response Breached";
        else task.SLAStatus = "Within SLA";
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
                EventType = "SLA Event",
                Description = description,
                CreatedDate = DateTime.UtcNow
            });
            await context.SaveChangesAsync();
        }
    }
}

