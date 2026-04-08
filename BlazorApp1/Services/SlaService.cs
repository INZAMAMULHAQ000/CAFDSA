using BlazorApp1.Data;
using BlazorApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Services;

public class SlaService
{
    private readonly CafmDbContext _context;

    public SlaService(CafmDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Initialize SLA when a resource is assigned to a work order
    /// </summary>
    public async Task<bool> InitializeSLAOnAssignment(int workOrderId, string priority)
    {
        var workOrder = await _context.WorkOrders.FindAsync(workOrderId);
        if (workOrder == null) return false;

        // Prevent re-initialization
        if (workOrder.AssignedTime.HasValue) return false;

        var slaConfig = await _context.SLAPriorityConfigs
            .FirstOrDefaultAsync(s => s.Priority == priority && s.IsActive);

        if (slaConfig == null) return false;

        var now = DateTime.Now;
        workOrder.AssignedTime = now;

        // Calculate SLA due times
        workOrder.RespondDueTime = now.AddMinutes(slaConfig.RespondMinutes);
        workOrder.AttendDueTime = now.AddMinutes(slaConfig.AttendMinutes);
        
        if (slaConfig.ResolveMinutes.HasValue)
        {
            workOrder.ResolveDueTime = now.AddMinutes(slaConfig.ResolveMinutes.Value);
        }

        // Set initial status
        workOrder.RespondStatus = "PENDING";
        workOrder.AttendStatus = "PENDING";
        workOrder.ResolveStatus = slaConfig.ResolveMinutes.HasValue ? "PENDING" : null;

        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Record RESPOND event (when resource accepts the work order)
    /// </summary>
    public async Task<bool> RecordRespondEvent(int workOrderId)
    {
        var workOrder = await _context.WorkOrders.FindAsync(workOrderId);
        if (workOrder == null) return false;

        // Only record once
        if (workOrder.RespondActualTime.HasValue) return false;

        var now = DateTime.Now;
        workOrder.RespondActualTime = now;

        // Check if breached
        if (workOrder.RespondDueTime.HasValue)
        {
            workOrder.RespondStatus = now <= workOrder.RespondDueTime.Value ? "OK" : "BREACHED";
        }

        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Record ATTEND event (when LoC changes to "On Site")
    /// </summary>
    public async Task<bool> RecordAttendEvent(int workOrderId)
    {
        var workOrder = await _context.WorkOrders.FindAsync(workOrderId);
        if (workOrder == null) return false;

        // Only record once
        if (workOrder.AttendActualTime.HasValue) return false;

        var now = DateTime.Now;
        workOrder.AttendActualTime = now;

        // Check if breached
        if (workOrder.AttendDueTime.HasValue)
        {
            workOrder.AttendStatus = now <= workOrder.AttendDueTime.Value ? "OK" : "BREACHED";
        }

        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Record RESOLVE event (when work order is completed)
    /// </summary>
    public async Task<bool> RecordResolveEvent(int workOrderId)
    {
        var workOrder = await _context.WorkOrders.FindAsync(workOrderId);
        if (workOrder == null) return false;

        // Only record once
        if (workOrder.ResolveActualTime.HasValue) return false;

        var now = DateTime.Now;
        workOrder.ResolveActualTime = now;

        // Check if breached (only if ResolveDueTime exists - P4 doesn't have resolve SLA)
        if (workOrder.ResolveDueTime.HasValue)
        {
            workOrder.ResolveStatus = now <= workOrder.ResolveDueTime.Value ? "OK" : "BREACHED";
        }

        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Get SLA configuration for a priority
    /// </summary>
    public async Task<SLAPriorityConfig?> GetSLAConfig(string priority)
    {
        return await _context.SLAPriorityConfigs
            .FirstOrDefaultAsync(s => s.Priority == priority && s.IsActive);
    }

    /// <summary>
    /// Calculate remaining time for a due time
    /// </summary>
    public TimeSpan? GetRemainingTime(DateTime? dueTime)
    {
        if (!dueTime.HasValue) return null;
        return dueTime.Value - DateTime.Now;
    }

    /// <summary>
    /// Get color indicator based on remaining time percentage
    /// </summary>
    public string GetTimerColor(DateTime? dueTime)
    {
        if (!dueTime.HasValue) return "gray";

        var remaining = GetRemainingTime(dueTime);
        if (!remaining.HasValue) return "gray";

        if (remaining.Value.TotalSeconds <= 0) return "red";

        var total = dueTime.Value - (DateTime.Now - remaining.Value);
        var percentRemaining = (remaining.Value.TotalSeconds / total.TotalSeconds) * 100;

        if (percentRemaining > 20) return "green";
        return "orange";
    }

    /// <summary>
    /// Format remaining time as string
    /// </summary>
    public string FormatRemainingTime(DateTime? dueTime)
    {
        if (!dueTime.HasValue) return "N/A";

        var remaining = GetRemainingTime(dueTime);
        if (!remaining.HasValue) return "N/A";

        if (remaining.Value.TotalSeconds <= 0)
        {
            var overdue = TimeSpan.FromSeconds(Math.Abs(remaining.Value.TotalSeconds));
            return $"-{overdue.Hours:D2}:{overdue.Minutes:D2}:{overdue.Seconds:D2}";
        }

        return $"{remaining.Value.Hours:D2}:{remaining.Value.Minutes:D2}:{remaining.Value.Seconds:D2}";
    }

    // ====================================================
    // LEGACY COMPATIBILITY METHODS (for existing code)
    // ====================================================

    /// <summary>
    /// Legacy method - Initialize SLA (non-async version for compatibility)
    /// </summary>
    public void InitializeSla(WorkOrder task)
    {
        // This is a synchronous wrapper - actual initialization happens on assignment
        // No-op for compatibility with existing code
    }

    /// <summary>
    /// Legacy method - Monitor SLA for breaches
    /// </summary>
    public async Task<bool> MonitorSla(WorkOrder task)
    {
        // Check if any SLA times need to be updated
        bool changed = false;

        // If no assigned time, nothing to monitor
        if (!task.AssignedTime.HasValue) return false;

        var now = DateTime.Now;

        // Check Respond SLA
        if (task.RespondDueTime.HasValue && !task.RespondActualTime.HasValue && task.RespondStatus == "PENDING")
        {
            if (now > task.RespondDueTime.Value)
            {
                task.RespondStatus = "BREACHED";
                changed = true;
            }
        }

        // Check Attend SLA
        if (task.AttendDueTime.HasValue && !task.AttendActualTime.HasValue && task.AttendStatus == "PENDING")
        {
            if (now > task.AttendDueTime.Value)
            {
                task.AttendStatus = "BREACHED";
                changed = true;
            }
        }

        // Check Resolve SLA
        if (task.ResolveDueTime.HasValue && !task.ResolveActualTime.HasValue && task.ResolveStatus == "PENDING")
        {
            if (now > task.ResolveDueTime.Value)
            {
                task.ResolveStatus = "BREACHED";
                changed = true;
            }
        }

        if (changed)
        {
            await _context.SaveChangesAsync();
        }

        return changed;
    }

    /// <summary>
    /// Legacy method - Update SLA status
    /// </summary>
    public void UpdateSLAStatus(WorkOrder task)
    {
        // This is handled by the event-driven methods now
        // No-op for compatibility
    }
}
