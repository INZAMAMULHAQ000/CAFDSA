using BlazorApp1.Data;
using BlazorApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Services;

public class NotificationDispatcher
{
    private readonly IDbContextFactory<CafmDbContext> _contextFactory;
    private readonly NotificationService _notificationService;

    public NotificationDispatcher(
        IDbContextFactory<CafmDbContext> contextFactory,
        NotificationService notificationService)
    {
        _contextFactory = contextFactory;
        _notificationService = notificationService;
    }

    private async Task<List<int>> GetAllInvolvedUserIds(int workOrderId, int excludeUserId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        
        var involvedIds = new HashSet<int>();
        
        var wo = await context.WorkOrders.FindAsync(workOrderId);
        if (wo != null && wo.AssignedUserId.HasValue && wo.AssignedUserId.Value != excludeUserId)
        {
            involvedIds.Add(wo.AssignedUserId.Value);
        }
        
        var resourceUserIds = await context.WorkOrderResources
            .Where(r => r.WorkOrderId == workOrderId && r.UserId != excludeUserId)
            .Select(r => r.UserId)
            .ToListAsync();
        
        foreach (var uid in resourceUserIds)
        {
            involvedIds.Add(uid);
        }
        
        var adminIds = await context.UserAccounts
            .Where(u => (u.AccountProfile == "Admin" || u.IntuitiveUserRole == "Admin") && u.UserID != excludeUserId)
            .Select(u => u.UserID)
            .ToListAsync();
        
        foreach (var aid in adminIds)
        {
            involvedIds.Add(aid);
        }
        
        return involvedIds.ToList();
    }

    private async Task NotifyAllInvolved(int workOrderId, string title, string message, string type, int excludeUserId)
    {
        var userIds = await GetAllInvolvedUserIds(workOrderId, excludeUserId);
        
        foreach (var uid in userIds)
        {
            await _notificationService.CreateNotification(uid, title, message, type, workOrderId);
        }
    }

    private async Task NotifyAllResources(int workOrderId, string title, string message, string type, int excludeUserId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        
        var wo = await context.WorkOrders.FindAsync(workOrderId);
        if (wo != null && wo.AssignedUserId.HasValue && wo.AssignedUserId.Value != excludeUserId)
        {
            await _notificationService.CreateNotification(wo.AssignedUserId.Value, title, message, type, workOrderId);
        }
        
        var resourceUserIds = await context.WorkOrderResources
            .Where(r => r.WorkOrderId == workOrderId && r.UserId != excludeUserId)
            .Select(r => r.UserId)
            .ToListAsync();
        
        foreach (var uid in resourceUserIds)
        {
            await _notificationService.CreateNotification(uid, title, message, type, workOrderId);
        }
    }

    public async Task NotifyAssignment(int assignedUserId, string taskNumber, int workOrderId)
    {
        await _notificationService.CreateNotification(
            assignedUserId,
            "New Task Assigned",
            $"You have been assigned to WorkOrder {taskNumber}.",
            "Assignment",
            workOrderId);
    }

    public async Task NotifyUnassigned(int unassignedUserId, string taskNumber, int workOrderId)
    {
        await _notificationService.CreateNotification(
            unassignedUserId,
            "Unassigned from Task",
            $"You have been unassigned from WorkOrder {taskNumber}.",
            "Assignment",
            workOrderId);
    }

    public async Task NotifyLocChanged(int assignedUserId, string taskNumber, int workOrderId, int oldLoc, int newLoc)
    {
        var action = newLoc switch
        {
            > 0 when oldLoc == 0 => "accepted and started working on",
            100 => "completed",
            _ => "updated"
        };
        
        await _notificationService.CreateNotification(
            assignedUserId,
            $"WorkOrder {action}",
            $"WorkOrder {taskNumber} LOC changed from {oldLoc}% to {newLoc}%.",
            "Status",
            workOrderId);
    }

    public async Task NotifyAdminsOfResourceAction(string taskNumber, int workOrderId, string action, int actorUserId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        var adminIds = await context.UserAccounts
            .Where(u => u.AccountProfile == "Admin" || u.IntuitiveUserRole == "Admin")
            .Select(u => u.UserID)
            .ToListAsync();

        foreach (var adminId in adminIds)
        {
            if (adminId != actorUserId)
            {
                await _notificationService.CreateNotification(
                    adminId,
                    $"Resource Action: {taskNumber}",
                    action,
                    "General",
                    workOrderId);
            }
        }
    }

    public async Task NotifyAllOfWOUpdate(string taskNumber, int workOrderId, string title, string message, string type, int actorUserId)
    {
        await NotifyAllInvolved(workOrderId, title, message, type, actorUserId);
    }

    public async Task NotifyAllResourcesOfAdminAction(string taskNumber, int workOrderId, string title, string message, string type, int actorUserId)
    {
        await NotifyAllResources(workOrderId, title, message, type, actorUserId);
    }

    public async Task NotifyAdminsOfCompletion(string taskNumber, int workOrderId, int actorUserId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        
        var wo = await context.WorkOrders.FindAsync(workOrderId);
        var notifiedIds = new HashSet<int>();
        
        if (wo != null && wo.AssignedUserId.HasValue && wo.AssignedUserId.Value != actorUserId)
        {
            notifiedIds.Add(wo.AssignedUserId.Value);
            await _notificationService.CreateNotification(
                wo.AssignedUserId.Value,
                "Task Completed",
                $"WorkOrder {taskNumber} has been marked as Completed.",
                "Status",
                workOrderId);
        }
        
        var resourceUserIds = await context.WorkOrderResources
            .Where(r => r.WorkOrderId == workOrderId && r.UserId != actorUserId)
            .Select(r => r.UserId)
            .ToListAsync();
        
        foreach (var uid in resourceUserIds)
        {
            if (notifiedIds.Add(uid))
            {
                await _notificationService.CreateNotification(
                    uid,
                    "Task Completed",
                    $"WorkOrder {taskNumber} has been marked as Completed.",
                    "Status",
                    workOrderId);
            }
        }
        
        var adminIds = await context.UserAccounts
            .Where(u => u.AccountProfile == "Admin" || u.IntuitiveUserRole == "Admin")
            .Select(u => u.UserID)
            .ToListAsync();

        foreach (var adminId in adminIds)
        {
            if (adminId != actorUserId && notifiedIds.Add(adminId))
            {
                await _notificationService.CreateNotification(
                    adminId,
                    "Task Completed",
                    $"WorkOrder {taskNumber} has been marked as Completed.",
                    "Status",
                    workOrderId);
            }
        }
    }

    public async Task NotifyPriorityChanged(int assignedUserId, string taskNumber, int workOrderId, string oldPriority, string newPriority)
    {
        await _notificationService.CreateNotification(
            assignedUserId,
            "Priority Changed",
            $"WorkOrder {taskNumber} priority changed from '{oldPriority}' to '{newPriority}'.",
            "General",
            workOrderId);
    }

    public async Task NotifyDueDateChanged(int assignedUserId, string taskNumber, int workOrderId, DateTime? oldDate, DateTime? newDate)
    {
        var oldStr = oldDate?.ToString("yyyy-MM-dd") ?? "none";
        var newStr = newDate?.ToString("yyyy-MM-dd") ?? "none";
        
        await _notificationService.CreateNotification(
            assignedUserId,
            "Due Date Changed",
            $"WorkOrder {taskNumber} due date changed from {oldStr} to {newStr}.",
            "General",
            workOrderId);
    }

    public async Task NotifyResourceAdded(int resourceUserId, string taskNumber, int workOrderId)
    {
        await _notificationService.CreateNotification(
            resourceUserId,
            "Added as Resource",
            $"You have been added as a resource to WorkOrder {taskNumber}.",
            "Assignment",
            workOrderId);
    }

    public async Task NotifyResourceRemoved(int resourceUserId, string taskNumber, int workOrderId)
    {
        await _notificationService.CreateNotification(
            resourceUserId,
            "Removed as Resource",
            $"You have been removed from WorkOrder {taskNumber}.",
            "Assignment",
            workOrderId);
    }

    public async Task NotifyTimerStarted(int assignedUserId, string taskNumber, int workOrderId)
    {
        await _notificationService.CreateNotification(
            assignedUserId,
            "Timer Started",
            $"Work timer started for WorkOrder {taskNumber}.",
            "General",
            workOrderId);
    }

    public async Task NotifyTimerStopped(int assignedUserId, string taskNumber, int workOrderId, decimal hours)
    {
        await _notificationService.CreateNotification(
            assignedUserId,
            "Timer Stopped",
            $"Work timer stopped for WorkOrder {taskNumber}. Total: {hours:F2} hours.",
            "General",
            workOrderId);
    }

    public async Task NotifyDescriptionChanged(int assignedUserId, string taskNumber, int workOrderId)
    {
        await _notificationService.CreateNotification(
            assignedUserId,
            "Task Description Updated",
            $"The description for WorkOrder {taskNumber} has been updated.",
            "General",
            workOrderId);
    }

    public async Task NotifyDocumentUploaded(int workOrderId, string taskNumber, string fileName, int excludeUserId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        var notifiedIds = new HashSet<int>();
        
        var wo = await context.WorkOrders.FindAsync(workOrderId);
        if (wo != null && wo.AssignedUserId.HasValue && wo.AssignedUserId.Value != excludeUserId)
        {
            notifiedIds.Add(wo.AssignedUserId.Value);
            await _notificationService.CreateNotification(
                wo.AssignedUserId.Value,
                "New Document Added",
                $"A new document '{fileName}' has been added to WorkOrder {taskNumber}.",
                "Document",
                workOrderId);
        }
        
        var resourceUserIds = await context.WorkOrderResources
            .Where(r => r.WorkOrderId == workOrderId && r.UserId != excludeUserId)
            .Select(r => r.UserId)
            .ToListAsync();
        
        foreach (var uid in resourceUserIds)
        {
            if (notifiedIds.Add(uid))
            {
                await _notificationService.CreateNotification(
                    uid,
                    "New Document Added",
                    $"A new document '{fileName}' has been added to WorkOrder {taskNumber}.",
                    "Document",
                    workOrderId);
            }
        }
    }

    public async Task NotifyRequirementAdded(int workOrderId, string taskNumber, string description, int excludeUserId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        var notifiedIds = new HashSet<int>();
        
        var wo = await context.WorkOrders.FindAsync(workOrderId);
        if (wo != null && wo.AssignedUserId.HasValue && wo.AssignedUserId.Value != excludeUserId)
        {
            notifiedIds.Add(wo.AssignedUserId.Value);
            await _notificationService.CreateNotification(
                wo.AssignedUserId.Value,
                "New Requirement Added",
                $"A new requirement '{description}' has been added to WorkOrder {taskNumber}.",
                "Requirement",
                workOrderId);
        }
        
        var resourceUserIds = await context.WorkOrderResources
            .Where(r => r.WorkOrderId == workOrderId && r.UserId != excludeUserId)
            .Select(r => r.UserId)
            .ToListAsync();
        
        foreach (var uid in resourceUserIds)
        {
            if (notifiedIds.Add(uid))
            {
                await _notificationService.CreateNotification(
                    uid,
                    "New Requirement Added",
                    $"A new requirement '{description}' has been added to WorkOrder {taskNumber}.",
                    "Requirement",
                    workOrderId);
            }
        }
    }

    public async Task NotifyVwoMilestone(int workOrderId, string taskNumber, string milestone, int actorUserId)
    {
        string title = "";
        string message = "";
        string type = "Status";

        switch (milestone)
        {
            case "Quote Approved":
                title = "VWO Quote Approved";
                message = $"The quote for Variation Work Order {taskNumber} has been officially approved.";
                type = "Approval";
                break;
            case "Quote Rejected":
                title = "VWO Quote Rejected";
                message = $"The quote for Variation Work Order {taskNumber} has been rejected.";
                type = "Approval";
                break;
            case "Job Completed":
                title = "VWO Job Completed";
                message = $"The work for Variation Work Order {taskNumber} is now marked as Completed.";
                break;
            case "Payment Received":
                title = "VWO Payment Received";
                message = $"Payment for Variation Work Order {taskNumber} has been confirmed (Paid).";
                type = "Payment";
                break;
        }

        if (!string.IsNullOrEmpty(title))
        {
            await NotifyAllInvolved(workOrderId, title, message, type, actorUserId);
        }
    }
}
