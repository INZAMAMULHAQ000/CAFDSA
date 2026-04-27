using BlazorApp1.Data;
using BlazorApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Services;

/// <summary>
/// Service for managing Corrective Maintenance (CM) Work Orders.
/// CM WOs are technician-initiated issues that require admin approval before execution.
/// </summary>
public class CorrectiveMaintenanceService
{
    private readonly IDbContextFactory<CafmDbContext> _contextFactory;
    private readonly NotificationService _notificationService;
    private readonly SlaService _slaService;

    public CorrectiveMaintenanceService(
        IDbContextFactory<CafmDbContext> contextFactory,
        NotificationService notificationService,
        SlaService slaService)
    {
        _contextFactory = contextFactory;
        _notificationService = notificationService;
        _slaService = slaService;
    }

    /// <summary>
    /// Create a new CM Work Order (Technician-initiated).
    /// Status starts as "Pending Review" - no SLA starts yet.
    /// </summary>
    public async Task<WorkOrder> CreateCorrectiveWorkOrder(
        int technicianUserId,
        int assetId,
        string description,
        bool isNonContract,
        string priority,
        string? remarks = null)
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        // Get asset and location hierarchy
        var asset = await context.Assets
            .Include(a => a.Room)
            .ThenInclude(r => r!.Floor)
            .ThenInclude(f => f!.Building)
            .ThenInclude(b => b!.Location)
            .FirstOrDefaultAsync(a => a.Id == assetId);

        if (asset == null)
            throw new InvalidOperationException("Asset not found");

        // Get technician details
        var technician = await context.UserAccounts.FindAsync(technicianUserId);
        if (technician == null)
            throw new InvalidOperationException("Technician not found");

        // Generate task number
        var taskNumber = await GenerateTaskNumber(context);

        var workOrder = new WorkOrder
        {
            TaskNumber = taskNumber,
            TaskId = taskNumber,
            ServiceType = "CM",
            Status = "Pending Review",
            Priority = priority,
            Description = description,
            Problem = isNonContract ? "Non-Contract Work" : "Contract Work",
            CustomerReview = remarks,
            
            // Asset and location hierarchy
            AssetId = assetId,
            AssetCode = asset.AssetCode,
            AssetName = asset.AssetName,
            RoomId = asset.RoomId,
            FloorId = asset.Room?.FloorId,
            BuildingId = asset.Room?.Floor?.BuildingId,
            LocationId = asset.Room?.Floor?.Building?.LocationId,
            
            // Raised by technician
            LoggedBy = technician.FullName,
            ReportedDate = DateTime.Now,
            CreatedTime = DateTime.Now,
            ReportedTime = DateTime.Now,
            
            // Flags
            IsVariation = false,
            WorkOrderType = "CM",
            
            // SLA not started yet
            AssignedTime = null,
            RespondDueTime = null,
            AttendDueTime = null,
            ResolveDueTime = null,
            RespondStatus = null,
            AttendStatus = null,
            ResolveStatus = null
        };

        context.WorkOrders.Add(workOrder);
        await context.SaveChangesAsync();

        // Notify admins/managers about new CM for review
        await NotifyAdminsOfNewCM(context, workOrder);

        return workOrder;
    }

    /// <summary>
    /// Admin approves a CM Work Order.
    /// Moves status from "Pending Review" to "Approved".
    /// SLA does NOT start yet - only starts on assignment.
    /// </summary>
    public async Task<bool> ApproveCorrectiveWorkOrder(int workOrderId, int adminUserId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        var workOrder = await context.WorkOrders.FindAsync(workOrderId);
        if (workOrder == null || workOrder.ServiceType != "CM")
            return false;

        if (workOrder.Status != "Pending Review")
            throw new InvalidOperationException("Work order is not in Pending Review status");

        workOrder.Status = "Approved";
        workOrder.HistoryStatus = "Approved";

        await context.SaveChangesAsync();

        // Notify technician of approval
        var technician = await context.UserAccounts
            .FirstOrDefaultAsync(u => u.FullName == workOrder.LoggedBy);
        
        if (technician != null)
        {
            await _notificationService.CreateNotification(
                technician.UserID,
                "CM Work Order Approved",
                $"Your corrective work order {workOrder.TaskNumber} has been approved and is awaiting assignment.",
                "Status",
                workOrder.Id);
        }

        return true;
    }

    /// <summary>
    /// Admin rejects a CM Work Order.
    /// Moves status to "Rejected" and closes the loop.
    /// </summary>
    public async Task<bool> RejectCorrectiveWorkOrder(int workOrderId, int adminUserId, string? rejectionReason = null)
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        var workOrder = await context.WorkOrders.FindAsync(workOrderId);
        if (workOrder == null || workOrder.ServiceType != "CM")
            return false;

        if (workOrder.Status != "Pending Review")
            throw new InvalidOperationException("Work order is not in Pending Review status");

        workOrder.Status = "Rejected";
        workOrder.HistoryStatus = "Rejected";
        
        if (!string.IsNullOrEmpty(rejectionReason))
        {
            workOrder.CustomerReview = $"{workOrder.CustomerReview}\n\nRejection Reason: {rejectionReason}";
        }

        await context.SaveChangesAsync();

        // Notify technician of rejection
        var technician = await context.UserAccounts
            .FirstOrDefaultAsync(u => u.FullName == workOrder.LoggedBy);
        
        if (technician != null)
        {
            await _notificationService.CreateNotification(
                technician.UserID,
                "CM Work Order Rejected",
                $"Your corrective work order {workOrder.TaskNumber} has been rejected. {rejectionReason}",
                "Status",
                workOrder.Id);
        }

        return true;
    }

    /// <summary>
    /// Admin assigns a technician to an approved CM Work Order.
    /// THIS IS WHERE SLA STARTS (approval + assignment).
    /// </summary>
    public async Task<bool> AssignCorrectiveWorkOrder(int workOrderId, int assignedUserId, int adminUserId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        var workOrder = await context.WorkOrders.FindAsync(workOrderId);
        if (workOrder == null || workOrder.ServiceType != "CM")
            return false;

        if (workOrder.Status != "Approved")
            throw new InvalidOperationException("Work order must be approved before assignment");

        if (workOrder.AssignedUserId.HasValue)
            throw new InvalidOperationException("Work order is already assigned");

        workOrder.AssignedUserId = assignedUserId;
        workOrder.Status = "Assigned";
        workOrder.HistoryStatus = "Assigned";

        // Initialize SLA NOW (approval + assignment)
        await _slaService.InitializeSLAOnAssignment(workOrder.Id, workOrder.Priority);

        // Record assignment history
        var assignmentHistory = new WorkOrderAssignmentHistory
        {
            WorkOrderId = workOrder.Id,
            FromUserId = null, // No previous assignment
            ToUserId = assignedUserId,
            ChangedByUserId = adminUserId,
            ChangedDate = DateTime.Now
        };
        context.WorkOrderAssignmentHistories.Add(assignmentHistory);

        await context.SaveChangesAsync();

        // Notify assigned technician
        await _notificationService.CreateNotification(
            assignedUserId,
            "CM Work Order Assigned",
            $"You have been assigned corrective work order {workOrder.TaskNumber}. SLA is now active.",
            "Assignment",
            workOrder.Id);

        return true;
    }

    /// <summary>
    /// Technician starts work on assigned CM.
    /// </summary>
    public async Task<bool> StartCorrectiveWorkOrder(int workOrderId, int technicianUserId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        var workOrder = await context.WorkOrders.FindAsync(workOrderId);
        if (workOrder == null || workOrder.ServiceType != "CM")
            return false;

        if (workOrder.AssignedUserId != technicianUserId)
            throw new UnauthorizedAccessException("You are not assigned to this work order");

        if (workOrder.Status != "Assigned")
            throw new InvalidOperationException("Work order is not in Assigned status");

        workOrder.Status = "In Progress";
        workOrder.HistoryStatus = "In Progress";
        workOrder.JobStatus = "In Progress";

        // Record respond event for SLA
        await _slaService.RecordRespondEvent(workOrder.Id);

        await context.SaveChangesAsync();

        // Notify admins
        await NotifyAdminsOfStatusChange(context, workOrder, "started");

        return true;
    }

    /// <summary>
    /// Technician marks CM as completed.
    /// Moves to "Pending Verification" - admin must verify.
    /// </summary>
    public async Task<bool> CompleteCorrectiveWorkOrder(int workOrderId, int technicianUserId, string? completionNotes = null)
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        var workOrder = await context.WorkOrders.FindAsync(workOrderId);
        if (workOrder == null || workOrder.ServiceType != "CM")
            return false;

        if (workOrder.AssignedUserId != technicianUserId)
            throw new UnauthorizedAccessException("You are not assigned to this work order");

        if (workOrder.Status != "In Progress")
            throw new InvalidOperationException("Work order is not in In Progress status");

        workOrder.Status = "Pending Verification";
        workOrder.HistoryStatus = "Pending Verification";
        workOrder.JobStatus = "Completed";
        workOrder.JobCompletionDate = DateTime.Now;
        
        if (!string.IsNullOrEmpty(completionNotes))
        {
            workOrder.CustomerReview = $"{workOrder.CustomerReview}\n\nCompletion Notes: {completionNotes}";
        }

        // Record resolve event for SLA
        await _slaService.RecordResolveEvent(workOrder.Id);

        await context.SaveChangesAsync();

        // Notify admins for verification
        await NotifyAdminsOfStatusChange(context, workOrder, "completed and awaiting verification");

        return true;
    }

    /// <summary>
    /// Admin verifies completed CM Work Order.
    /// </summary>
    public async Task<bool> VerifyCorrectiveWorkOrder(int workOrderId, int adminUserId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        var workOrder = await context.WorkOrders.FindAsync(workOrderId);
        if (workOrder == null || workOrder.ServiceType != "CM")
            return false;

        if (workOrder.Status != "Pending Verification")
            throw new InvalidOperationException("Work order is not in Pending Verification status");

        workOrder.Status = "Verified";
        workOrder.HistoryStatus = "Verified";
        workOrder.JcrStatus = "Verified";

        await context.SaveChangesAsync();

        // Notify technician
        if (workOrder.AssignedUserId.HasValue)
        {
            await _notificationService.CreateNotification(
                workOrder.AssignedUserId.Value,
                "CM Work Order Verified",
                $"Your corrective work order {workOrder.TaskNumber} has been verified.",
                "Status",
                workOrder.Id);
        }

        return true;
    }

    /// <summary>
    /// Admin closes verified CM Work Order.
    /// Can only close if no open variation exists.
    /// </summary>
    public async Task<bool> CloseCorrectiveWorkOrder(int workOrderId, int adminUserId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        var workOrder = await context.WorkOrders
            .Include(w => w.VariationWorkOrders)
            .FirstOrDefaultAsync(w => w.Id == workOrderId);

        if (workOrder == null || workOrder.ServiceType != "CM")
            return false;

        if (workOrder.Status != "Verified")
            throw new InvalidOperationException("Work order must be verified before closing");

        // Check if any variation is still open
        var hasOpenVariation = workOrder.VariationWorkOrders
            .Any(v => !v.IsDeleted && v.Status != "Closed");

        if (hasOpenVariation)
            throw new InvalidOperationException("Cannot close CM with open variation work orders");

        workOrder.Status = "Closed";
        workOrder.HistoryStatus = "Closed";
        workOrder.FinishedDate = DateTime.Now;

        await context.SaveChangesAsync();

        // Notify technician
        if (workOrder.AssignedUserId.HasValue)
        {
            await _notificationService.CreateNotification(
                workOrder.AssignedUserId.Value,
                "CM Work Order Closed",
                $"Corrective work order {workOrder.TaskNumber} has been closed.",
                "Status",
                workOrder.Id);
        }

        return true;
    }

    /// <summary>
    /// Get all CM Work Orders pending review (for admin queue).
    /// </summary>
    public async Task<List<WorkOrder>> GetPendingReviewWorkOrders()
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        return await context.WorkOrders
            .Include(w => w.Asset)
            .Include(w => w.Building)
            .Where(w => w.ServiceType == "CM" && w.Status == "Pending Review" && !w.IsDeleted)
            .OrderBy(w => w.ReportedDate)
            .ToListAsync();
    }

    /// <summary>
    /// Get CM Work Orders assigned to a technician.
    /// </summary>
    public async Task<List<WorkOrder>> GetAssignedWorkOrders(int technicianUserId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        return await context.WorkOrders
            .Include(w => w.Asset)
            .Include(w => w.Building)
            .Where(w => w.ServiceType == "CM" 
                && w.AssignedUserId == technicianUserId 
                && w.Status != "Closed" 
                && w.Status != "Rejected"
                && !w.IsDeleted)
            .OrderBy(w => w.AssignedTime)
            .ToListAsync();
    }

    /// <summary>
    /// Get CM Work Order details with full hierarchy.
    /// </summary>
    public async Task<WorkOrder?> GetWorkOrderDetails(int workOrderId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        return await context.WorkOrders
            .Include(w => w.Asset)
            .Include(w => w.Room)
            .Include(w => w.Floor)
            .Include(w => w.Building)
            .Include(w => w.Location)
            .Include(w => w.AssignedUser)
            .Include(w => w.VariationWorkOrders)
            .FirstOrDefaultAsync(w => w.Id == workOrderId && w.ServiceType == "CM");
    }

    // ====================================================
    // PRIVATE HELPER METHODS
    // ====================================================

    private async Task<string> GenerateTaskNumber(CafmDbContext context)
    {
        var lastWorkOrder = await context.WorkOrders
            .Where(w => w.TaskNumber.StartsWith("CM-"))
            .OrderByDescending(w => w.Id)
            .FirstOrDefaultAsync();

        if (lastWorkOrder != null && int.TryParse(lastWorkOrder.TaskNumber.Replace("CM-", ""), out int lastNumber))
        {
            return $"CM-{(lastNumber + 1):D6}";
        }

        return "CM-000001";
    }

    private async Task NotifyAdminsOfNewCM(CafmDbContext context, WorkOrder workOrder)
    {
        var admins = await context.UserAccounts
            .Where(u => (u.AccountProfile == "Admin" || u.AccountProfile == "Manager") 
                && !u.AccountDisabled 
                && !u.LockedOut)
            .ToListAsync();

        foreach (var admin in admins)
        {
            await _notificationService.CreateNotification(
                admin.UserID,
                "New CM Work Order for Review",
                $"Corrective work order {workOrder.TaskNumber} has been raised by {workOrder.LoggedBy} and requires review.",
                "Status",
                workOrder.Id);
        }
    }

    private async Task NotifyAdminsOfStatusChange(CafmDbContext context, WorkOrder workOrder, string action)
    {
        var admins = await context.UserAccounts
            .Where(u => (u.AccountProfile == "Admin" || u.AccountProfile == "Manager") 
                && !u.AccountDisabled 
                && !u.LockedOut)
            .ToListAsync();

        foreach (var admin in admins)
        {
            await _notificationService.CreateNotification(
                admin.UserID,
                $"CM Work Order {action}",
                $"Corrective work order {workOrder.TaskNumber} has been {action}.",
                "Status",
                workOrder.Id);
        }
    }
}
