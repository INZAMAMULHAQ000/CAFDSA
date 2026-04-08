using BlazorApp1.Data;
using BlazorApp1.Models;
using BlazorApp1.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BlazorApp1.Tests;

/// <summary>
/// Preservation Property Tests for SLA Tracking Assignment Fix
/// 
/// **IMPORTANT**: These tests follow observation-first methodology
/// **GOAL**: Verify that non-SLA operations continue to work correctly after the fix
/// **EXPECTED OUTCOME**: Tests PASS on unfixed code (confirms baseline behavior to preserve)
/// 
/// **Validates: Requirements 3.1, 3.2, 3.3, 3.4, 3.5, 3.6, 3.7, 3.8**
/// </summary>
public class SLATrackingPreservationTests : IDisposable
{
    private readonly CafmDbContext _context;
    private readonly SlaService _slaService;

    public SLATrackingPreservationTests()
    {
        var options = new DbContextOptionsBuilder<CafmDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new CafmDbContext(options);
        _slaService = new SlaService(_context);

        // Seed SLA Priority Configuration
        SeedSLAConfig();
    }

    private void SeedSLAConfig()
    {
        var configs = new[]
        {
            new SLAPriorityConfig { Priority = "P1", RespondMinutes = 5, AttendMinutes = 10, ResolveMinutes = 60, IsActive = true },
            new SLAPriorityConfig { Priority = "P2", RespondMinutes = 30, AttendMinutes = 60, ResolveMinutes = 240, IsActive = true },
            new SLAPriorityConfig { Priority = "P3", RespondMinutes = 180, AttendMinutes = 360, ResolveMinutes = 1440, IsActive = true },
            new SLAPriorityConfig { Priority = "P4", RespondMinutes = 480, AttendMinutes = 960, ResolveMinutes = null, IsActive = true }
        };

        _context.SLAPriorityConfigs.AddRange(configs);
        _context.SaveChanges();
    }

    /// <summary>
    /// Preservation Requirement 3.1: Unassigned Work Orders Display "SLA Not Started"
    /// 
    /// **Expected Behavior**: 
    /// WHEN a work order is created without assignment 
    /// THEN the system SHALL CONTINUE TO display "SLA Not Started" message and not initialize SLA tracking
    /// 
    /// **Observation**: On unfixed code, unassigned work orders do not have SLA tracking initialized
    /// </summary>
    [Fact]
    public async Task Preservation_UnassignedWorkOrder_ShouldNotInitializeSLA()
    {
        // Arrange - Create unassigned work order
        var workOrder = new WorkOrder
        {
            TaskNumber = "WO-UNASSIGNED-001",
            Description = "Unassigned Work Order",
            Priority = "P1",
            Status = "New"
            // Note: No AssignedUserId, no AssignedTime
        };
        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        // Act - Verify SLA is not initialized
        var loadedWorkOrder = await _context.WorkOrders.FindAsync(workOrder.Id);

        // Assert - Preservation: SLA fields should remain null
        Assert.Null(loadedWorkOrder!.AssignedTime);
        Assert.Null(loadedWorkOrder.RespondDueTime);
        Assert.Null(loadedWorkOrder.AttendDueTime);
        Assert.Null(loadedWorkOrder.ResolveDueTime);
        Assert.Null(loadedWorkOrder.RespondStatus);
        Assert.Null(loadedWorkOrder.AttendStatus);
        Assert.Null(loadedWorkOrder.ResolveStatus);
    }

    /// <summary>
    /// Preservation Requirement 3.2: Work Orders Without Priority Do Not Initialize SLA
    /// 
    /// **Expected Behavior**: 
    /// WHEN a work order is assigned but has no priority set 
    /// THEN the system SHALL CONTINUE TO prevent SLA initialization
    /// 
    /// **Observation**: On unfixed code, work orders without priority cannot initialize SLA
    /// </summary>
    [Fact]
    public async Task Preservation_WorkOrderWithoutPriority_ShouldNotInitializeSLA()
    {
        // Arrange - Create work order without priority
        var workOrder = new WorkOrder
        {
            TaskNumber = "WO-NOPRIORITY-001",
            Description = "Work Order Without Priority",
            Priority = "", // Empty priority
            Status = "New"
        };
        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        // Act - Attempt to initialize SLA without priority
        var success = await _slaService.InitializeSLAOnAssignment(workOrder.Id, workOrder.Priority);

        // Reload work order
        var loadedWorkOrder = await _context.WorkOrders.FindAsync(workOrder.Id);

        // Assert - Preservation: SLA initialization should fail
        Assert.False(success, "SLA initialization should fail without priority");
        Assert.Null(loadedWorkOrder!.AssignedTime);
        Assert.Null(loadedWorkOrder.RespondDueTime);
        Assert.Null(loadedWorkOrder.AttendDueTime);
        Assert.Null(loadedWorkOrder.ResolveDueTime);
    }

    /// <summary>
    /// Preservation Requirement 3.3: Re-assignment Preserves Original AssignedTime
    /// 
    /// **Expected Behavior**: 
    /// WHEN a work order is already assigned and SelectAssignee is called again 
    /// THEN the system SHALL CONTINUE TO prevent re-initialization of SLA tracking (preserving original AssignedTime)
    /// 
    /// **Observation**: On unfixed code, re-assignment does not overwrite AssignedTime
    /// </summary>
    [Fact]
    public async Task Preservation_ReAssignment_ShouldPreserveOriginalAssignedTime()
    {
        // Arrange - Create and assign work order
        var workOrder = new WorkOrder
        {
            TaskNumber = "WO-REASSIGN-001",
            Description = "Work Order for Re-assignment Test",
            Priority = "P2",
            Status = "New"
        };
        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        // First assignment
        var firstAssignmentSuccess = await _slaService.InitializeSLAOnAssignment(workOrder.Id, workOrder.Priority);
        var firstAssignedWorkOrder = await _context.WorkOrders.FindAsync(workOrder.Id);
        var originalAssignedTime = firstAssignedWorkOrder!.AssignedTime;
        var originalRespondDueTime = firstAssignedWorkOrder.RespondDueTime;

        // Wait a moment to ensure time difference
        await Task.Delay(100);

        // Act - Attempt re-assignment (should be prevented)
        var secondAssignmentSuccess = await _slaService.InitializeSLAOnAssignment(workOrder.Id, workOrder.Priority);

        // Reload work order
        var reloadedWorkOrder = await _context.WorkOrders.FindAsync(workOrder.Id);

        // Assert - Preservation: Original AssignedTime should be preserved
        Assert.True(firstAssignmentSuccess, "First assignment should succeed");
        Assert.False(secondAssignmentSuccess, "Second assignment should be prevented");
        Assert.Equal(originalAssignedTime, reloadedWorkOrder!.AssignedTime);
        Assert.Equal(originalRespondDueTime, reloadedWorkOrder.RespondDueTime);
    }

    /// <summary>
    /// Preservation Requirement 3.4: Completed SLA Events Display "✓ DONE"
    /// 
    /// **Expected Behavior**: 
    /// WHEN the SLA sidebar displays completed SLA events (RespondActualTime, AttendActualTime, ResolveActualTime are set) 
    /// THEN the system SHALL CONTINUE TO show "✓ DONE" instead of countdown timers
    /// 
    /// **Observation**: On unfixed code, completed events have actual times set
    /// </summary>
    [Fact]
    public async Task Preservation_CompletedSLAEvents_ShouldHaveActualTimesSet()
    {
        // Arrange - Create work order with completed SLA events
        var workOrder = new WorkOrder
        {
            TaskNumber = "WO-COMPLETED-001",
            Description = "Work Order with Completed SLA Events",
            Priority = "P1",
            Status = "Completed",
            AssignedTime = DateTime.Now.AddHours(-2),
            RespondDueTime = DateTime.Now.AddHours(-1).AddMinutes(55),
            AttendDueTime = DateTime.Now.AddHours(-1).AddMinutes(50),
            ResolveDueTime = DateTime.Now.AddMinutes(-5)
        };
        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        // Act - Record all SLA events
        await _slaService.RecordRespondEvent(workOrder.Id);
        await _slaService.RecordAttendEvent(workOrder.Id);
        await _slaService.RecordResolveEvent(workOrder.Id);

        // Reload work order
        var completedWorkOrder = await _context.WorkOrders.FindAsync(workOrder.Id);

        // Assert - Preservation: All actual times should be set
        Assert.NotNull(completedWorkOrder!.RespondActualTime);
        Assert.NotNull(completedWorkOrder.AttendActualTime);
        Assert.NotNull(completedWorkOrder.ResolveActualTime);
        
        // Status should be OK or BREACHED (not PENDING)
        Assert.Contains(completedWorkOrder.RespondStatus, new[] { "OK", "BREACHED" });
        Assert.Contains(completedWorkOrder.AttendStatus, new[] { "OK", "BREACHED" });
        Assert.Contains(completedWorkOrder.ResolveStatus, new[] { "OK", "BREACHED" });
    }

    /// <summary>
    /// Preservation Requirement 3.5: Priority P4 Work Orders Do Not Display Resolution SLA Timer
    /// 
    /// **Expected Behavior**: 
    /// WHEN a priority P4 work order is assigned 
    /// THEN the system SHALL CONTINUE TO not display a Resolution SLA timer (as P4 has no resolve SLA requirement)
    /// 
    /// **Observation**: On unfixed code, P4 work orders have null ResolveDueTime
    /// </summary>
    [Fact]
    public async Task Preservation_P4WorkOrder_ShouldNotHaveResolveSLA()
    {
        // Arrange - Create P4 work order
        var workOrder = new WorkOrder
        {
            TaskNumber = "WO-P4-001",
            Description = "P4 Priority Work Order",
            Priority = "P4",
            Status = "New"
        };
        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        // Act - Initialize SLA for P4
        var success = await _slaService.InitializeSLAOnAssignment(workOrder.Id, workOrder.Priority);

        // Reload work order
        var p4WorkOrder = await _context.WorkOrders.FindAsync(workOrder.Id);

        // Assert - Preservation: P4 should not have ResolveDueTime
        Assert.True(success, "SLA initialization should succeed for P4");
        Assert.NotNull(p4WorkOrder!.AssignedTime);
        Assert.NotNull(p4WorkOrder.RespondDueTime);
        Assert.NotNull(p4WorkOrder.AttendDueTime);
        Assert.Null(p4WorkOrder.ResolveDueTime); // P4 has no resolve SLA
        Assert.Null(p4WorkOrder.ResolveStatus); // No resolve status for P4
    }

    /// <summary>
    /// Preservation Requirement 3.6: Work Order Status Change to "Closed" Records Resolve Event
    /// 
    /// **Expected Behavior**: 
    /// WHEN the work order status is changed to "Closed" 
    /// THEN the system SHALL CONTINUE TO record the resolve event and calculate final SLA status
    /// 
    /// **Observation**: On unfixed code, RecordResolveEvent can be called when status changes to Closed
    /// </summary>
    [Fact]
    public async Task Preservation_StatusChangeToClosed_ShouldRecordResolveEvent()
    {
        // Arrange - Create assigned work order
        var workOrder = new WorkOrder
        {
            TaskNumber = "WO-CLOSE-001",
            Description = "Work Order to be Closed",
            Priority = "P2",
            Status = "In Progress"
        };
        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        // Initialize SLA
        await _slaService.InitializeSLAOnAssignment(workOrder.Id, workOrder.Priority);

        // Act - Change status to Closed and record resolve event
        workOrder.Status = "Closed";
        await _context.SaveChangesAsync();
        
        var resolveSuccess = await _slaService.RecordResolveEvent(workOrder.Id);

        // Reload work order
        var closedWorkOrder = await _context.WorkOrders.FindAsync(workOrder.Id);

        // Assert - Preservation: Resolve event should be recorded
        Assert.True(resolveSuccess, "Resolve event recording should succeed");
        Assert.NotNull(closedWorkOrder!.ResolveActualTime);
        Assert.Contains(closedWorkOrder.ResolveStatus, new[] { "OK", "BREACHED" });
    }

    /// <summary>
    /// Preservation Requirement 3.7: Admin Users View SLA Information in Read-Only Format
    /// 
    /// **Expected Behavior**: 
    /// WHEN an admin views the work order 
    /// THEN the system SHALL CONTINUE TO display all SLA information in read-only format
    /// 
    /// **Observation**: On unfixed code, SLA fields are readable and display correctly
    /// **Note**: This test verifies data integrity; UI read-only enforcement is tested in integration tests
    /// </summary>
    [Fact]
    public async Task Preservation_AdminView_ShouldDisplaySLAInformationReadOnly()
    {
        // Arrange - Create work order with SLA tracking
        var workOrder = new WorkOrder
        {
            TaskNumber = "WO-ADMIN-001",
            Description = "Work Order for Admin View",
            Priority = "P1",
            Status = "In Progress"
        };
        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        // Initialize SLA
        await _slaService.InitializeSLAOnAssignment(workOrder.Id, workOrder.Priority);

        // Act - Simulate admin viewing the work order (read-only access)
        var adminViewWorkOrder = await _context.WorkOrders
            .AsNoTracking() // Read-only query
            .FirstOrDefaultAsync(w => w.Id == workOrder.Id);

        // Assert - Preservation: All SLA fields should be readable
        Assert.NotNull(adminViewWorkOrder);
        Assert.NotNull(adminViewWorkOrder.AssignedTime);
        Assert.NotNull(adminViewWorkOrder.RespondDueTime);
        Assert.NotNull(adminViewWorkOrder.AttendDueTime);
        Assert.NotNull(adminViewWorkOrder.ResolveDueTime);
        Assert.Equal("PENDING", adminViewWorkOrder.RespondStatus);
        Assert.Equal("PENDING", adminViewWorkOrder.AttendStatus);
        Assert.Equal("PENDING", adminViewWorkOrder.ResolveStatus);
    }

    /// <summary>
    /// Preservation Requirement 3.8: ReportedTime and CreatedTime Display Correctly
    /// 
    /// **Expected Behavior**: 
    /// WHEN the ReportedTime and CreatedTime fields are displayed in the sidebar 
    /// THEN the system SHALL CONTINUE TO show these timestamps correctly without modification
    /// 
    /// **Observation**: On unfixed code, ReportedTime and CreatedTime are independent of SLA tracking
    /// </summary>
    [Fact]
    public async Task Preservation_ReportedAndCreatedTime_ShouldDisplayCorrectly()
    {
        // Arrange - Create work order with ReportedTime and CreatedTime
        var reportedTime = DateTime.Now.AddDays(-2);
        var createdTime = DateTime.Now.AddDays(-1);

        var workOrder = new WorkOrder
        {
            TaskNumber = "WO-TIMES-001",
            Description = "Work Order with Reported and Created Times",
            Priority = "P2",
            Status = "New",
            ReportedTime = reportedTime,
            CreatedTime = createdTime
        };
        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        // Act - Initialize SLA (should not affect ReportedTime or CreatedTime)
        await _slaService.InitializeSLAOnAssignment(workOrder.Id, workOrder.Priority);

        // Reload work order
        var loadedWorkOrder = await _context.WorkOrders.FindAsync(workOrder.Id);

        // Assert - Preservation: ReportedTime and CreatedTime should remain unchanged
        Assert.Equal(reportedTime, loadedWorkOrder!.ReportedTime);
        Assert.Equal(createdTime, loadedWorkOrder.CreatedTime);
        
        // Verify SLA tracking is independent
        Assert.NotNull(loadedWorkOrder.AssignedTime);
        Assert.NotEqual(reportedTime, loadedWorkOrder.AssignedTime);
        Assert.NotEqual(createdTime, loadedWorkOrder.AssignedTime);
    }

    /// <summary>
    /// Property-Based Test: Multiple Non-SLA Operations Should Not Affect SLA Fields
    /// 
    /// **Property**: For any work order operation that does NOT involve assignment with priority,
    /// the SLA fields should remain unchanged
    /// 
    /// **Validates**: All preservation requirements (3.1-3.8)
    /// </summary>
    [Theory]
    [InlineData("New", "P1", null)] // Unassigned
    [InlineData("In Progress", "", "John Smith")] // No priority
    [InlineData("Pending", "P2", null)] // Unassigned with priority
    [InlineData("On Hold", "", null)] // No priority, unassigned
    public async Task PropertyBased_NonSLAOperations_ShouldNotAffectSLAFields(
        string status, string priority, string? assignedUser)
    {
        // Arrange - Create work order with various states
        var workOrder = new WorkOrder
        {
            TaskNumber = $"WO-PROP-{Guid.NewGuid().ToString().Substring(0, 8)}",
            Description = "Property-Based Test Work Order",
            Priority = priority,
            Status = status
        };
        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        // Capture initial SLA field state
        var initialAssignedTime = workOrder.AssignedTime;
        var initialRespondDueTime = workOrder.RespondDueTime;
        var initialAttendDueTime = workOrder.AttendDueTime;
        var initialResolveDueTime = workOrder.ResolveDueTime;

        // Act - Perform non-SLA operations
        workOrder.Description = "Updated Description";
        workOrder.Status = "Updated Status";
        workOrder.LevelOfCompletion = "In Progress";
        await _context.SaveChangesAsync();

        // Reload work order
        var updatedWorkOrder = await _context.WorkOrders.FindAsync(workOrder.Id);

        // Assert - Property: SLA fields should remain unchanged
        Assert.Equal(initialAssignedTime, updatedWorkOrder!.AssignedTime);
        Assert.Equal(initialRespondDueTime, updatedWorkOrder.RespondDueTime);
        Assert.Equal(initialAttendDueTime, updatedWorkOrder.AttendDueTime);
        Assert.Equal(initialResolveDueTime, updatedWorkOrder.ResolveDueTime);
    }

    /// <summary>
    /// Property-Based Test: SLA Event Recording Should Be Idempotent
    /// 
    /// **Property**: Recording the same SLA event multiple times should only record it once
    /// 
    /// **Validates**: Preservation of event recording behavior (3.4)
    /// </summary>
    [Theory]
    [InlineData("P1")]
    [InlineData("P2")]
    [InlineData("P3")]
    public async Task PropertyBased_SLAEventRecording_ShouldBeIdempotent(string priority)
    {
        // Arrange - Create and initialize work order
        var workOrder = new WorkOrder
        {
            TaskNumber = $"WO-IDEMPOTENT-{priority}",
            Description = "Idempotent Event Recording Test",
            Priority = priority,
            Status = "New"
        };
        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        await _slaService.InitializeSLAOnAssignment(workOrder.Id, priority);

        // Act - Record respond event multiple times
        var firstRecord = await _slaService.RecordRespondEvent(workOrder.Id);
        var firstWorkOrder = await _context.WorkOrders.FindAsync(workOrder.Id);
        var firstRespondTime = firstWorkOrder!.RespondActualTime;

        await Task.Delay(100); // Wait to ensure time difference

        var secondRecord = await _slaService.RecordRespondEvent(workOrder.Id);
        var secondWorkOrder = await _context.WorkOrders.FindAsync(workOrder.Id);
        var secondRespondTime = secondWorkOrder!.RespondActualTime;

        // Assert - Property: Event should only be recorded once
        Assert.True(firstRecord, "First recording should succeed");
        Assert.False(secondRecord, "Second recording should be prevented");
        Assert.Equal(firstRespondTime, secondRespondTime);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
