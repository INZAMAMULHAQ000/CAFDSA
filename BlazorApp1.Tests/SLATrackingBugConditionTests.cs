using BlazorApp1.Data;
using BlazorApp1.Models;
using BlazorApp1.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BlazorApp1.Tests;

/// <summary>
/// Bug Condition Exploration Tests for SLA Tracking Assignment Fix
/// 
/// **CRITICAL**: These tests MUST FAIL on unfixed code - failure confirms the bugs exist
/// **DO NOT attempt to fix the test or the code when it fails**
/// **NOTE**: These tests encode the expected behavior - they will validate the fix when they pass after implementation
/// **GOAL**: Surface counterexamples that demonstrate the 8 defects exist
/// 
/// **Validates: Requirements 2.1, 2.2, 2.3, 2.4, 2.5, 2.6, 2.7, 2.8**
/// </summary>
public class SLATrackingBugConditionTests : IDisposable
{
    private readonly CafmDbContext _context;
    private readonly SlaService _slaService;

    public SLATrackingBugConditionTests()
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
    /// Defect 1: Assignment Timestamp Not Captured
    /// 
    /// **Expected Behavior (Requirement 2.1)**: 
    /// WHEN a resource is assigned to a work order 
    /// THEN the system SHALL capture the current timestamp in the AssignedTime field
    /// 
    /// **Bug Condition**: AssignedTime remains null after assignment
    /// </summary>
    [Fact]
    public async Task Defect1_AssignmentTimestamp_ShouldBeCaptured()
    {
        // Arrange
        var workOrder = new WorkOrder
        {
            TaskNumber = "WO-12345",
            Description = "Test Work Order",
            Priority = "P1",
            Status = "New"
        };
        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        var user = new UserAccount
        {
            FullName = "John Smith",
            AccountProfile = "Resource"
        };
        _context.UserAccounts.Add(user);
        await _context.SaveChangesAsync();

        // Act - Simulate assignment
        var success = await _slaService.InitializeSLAOnAssignment(workOrder.Id, workOrder.Priority);

        // Reload work order
        var updatedWorkOrder = await _context.WorkOrders.FindAsync(workOrder.Id);

        // Assert - Expected Behavior
        Assert.True(success, "SLA initialization should succeed");
        Assert.NotNull(updatedWorkOrder!.AssignedTime);
        Assert.True(updatedWorkOrder.AssignedTime.HasValue, "AssignedTime should be captured");
        Assert.True((DateTime.Now - updatedWorkOrder.AssignedTime.Value).TotalSeconds < 5, 
            "AssignedTime should be recent (within 5 seconds)");
    }

    /// <summary>
    /// Defect 2: SLA Due Times Not Calculated
    /// 
    /// **Expected Behavior (Requirement 2.2)**: 
    /// WHEN a work order has been assigned and has a priority 
    /// THEN the system SHALL calculate and display Response SLA and Resolution SLA times
    /// 
    /// **Bug Condition**: RespondDueTime and AttendDueTime remain null after assignment
    /// </summary>
    [Fact]
    public async Task Defect2_SLADueTimes_ShouldBeCalculated()
    {
        // Arrange
        var workOrder = new WorkOrder
        {
            TaskNumber = "WO-12346",
            Description = "Test Work Order P2",
            Priority = "P2",
            Status = "New"
        };
        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        // Act - Initialize SLA
        var success = await _slaService.InitializeSLAOnAssignment(workOrder.Id, workOrder.Priority);

        // Reload work order
        var updatedWorkOrder = await _context.WorkOrders.FindAsync(workOrder.Id);

        // Assert - Expected Behavior
        Assert.True(success, "SLA initialization should succeed");
        Assert.NotNull(updatedWorkOrder!.RespondDueTime);
        Assert.NotNull(updatedWorkOrder.AttendDueTime);
        Assert.NotNull(updatedWorkOrder.ResolveDueTime);

        // Verify calculations are correct (P2: 30min respond, 60min attend, 240min resolve)
        var assignedTime = updatedWorkOrder.AssignedTime!.Value;
        Assert.Equal(assignedTime.AddMinutes(30), updatedWorkOrder.RespondDueTime!.Value, TimeSpan.FromSeconds(1));
        Assert.Equal(assignedTime.AddMinutes(60), updatedWorkOrder.AttendDueTime!.Value, TimeSpan.FromSeconds(1));
        Assert.Equal(assignedTime.AddMinutes(240), updatedWorkOrder.ResolveDueTime!.Value, TimeSpan.FromSeconds(1));
    }

    /// <summary>
    /// Defect 3: SLA Configuration Not Loaded on Assignment
    /// 
    /// **Expected Behavior (Requirement 2.3)**: 
    /// WHEN a work order is assigned 
    /// THEN the sidebar SHALL display the SLA configuration table
    /// 
    /// **Bug Condition**: SLA config is not loaded, preventing sidebar display
    /// </summary>
    [Fact]
    public async Task Defect3_SLAConfig_ShouldBeLoadedOnAssignment()
    {
        // Arrange
        var workOrder = new WorkOrder
        {
            TaskNumber = "WO-12347",
            Description = "Test Work Order P1",
            Priority = "P1",
            Status = "New"
        };
        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        // Act - Initialize SLA and load config
        await _slaService.InitializeSLAOnAssignment(workOrder.Id, workOrder.Priority);
        var slaConfig = await _slaService.GetSLAConfig(workOrder.Priority);

        // Assert - Expected Behavior
        Assert.NotNull(slaConfig);
        Assert.Equal("P1", slaConfig.Priority);
        Assert.Equal(5, slaConfig.RespondMinutes);
        Assert.Equal(10, slaConfig.AttendMinutes);
        Assert.Equal(60, slaConfig.ResolveMinutes);
    }

    /// <summary>
    /// Defect 4: Priority Selection Does Not Load SLA Config
    /// 
    /// **Expected Behavior (Requirement 2.4)**: 
    /// WHEN a user selects a priority for a work order 
    /// THEN the system SHALL load the corresponding SLA configuration
    /// 
    /// **Bug Condition**: Priority selection does not trigger SLA config loading
    /// </summary>
    [Fact]
    public async Task Defect4_PrioritySelection_ShouldLoadSLAConfig()
    {
        // Arrange - Simulate priority selection
        var selectedPriority = "P3";

        // Act - Load SLA config for selected priority
        var slaConfig = await _slaService.GetSLAConfig(selectedPriority);

        // Assert - Expected Behavior
        Assert.NotNull(slaConfig);
        Assert.Equal("P3", slaConfig.Priority);
        Assert.Equal(180, slaConfig.RespondMinutes);
        Assert.Equal(360, slaConfig.AttendMinutes);
        Assert.Equal(1440, slaConfig.ResolveMinutes);
    }

    /// <summary>
    /// Defect 5: Attend Event Not Recorded on LOC Update
    /// 
    /// **Expected Behavior (Requirement 2.5)**: 
    /// WHEN the resource updates the LOC to "On Site" 
    /// THEN the system SHALL call SlaService.RecordAttendEvent to capture the attend timestamp
    /// 
    /// **Bug Condition**: AttendActualTime remains null after LOC update to "On Site"
    /// </summary>
    [Fact]
    public async Task Defect5_AttendEvent_ShouldBeRecordedOnLOCUpdate()
    {
        // Arrange
        var workOrder = new WorkOrder
        {
            TaskNumber = "WO-12348",
            Description = "Test Work Order for Attend",
            Priority = "P1",
            Status = "New",
            LevelOfCompletion = "Travelling"
        };
        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        // Initialize SLA
        await _slaService.InitializeSLAOnAssignment(workOrder.Id, workOrder.Priority);

        // Act - Simulate LOC update to "On Site"
        workOrder.LevelOfCompletion = "On Site";
        await _context.SaveChangesAsync();

        // Record attend event
        var success = await _slaService.RecordAttendEvent(workOrder.Id);

        // Reload work order
        var updatedWorkOrder = await _context.WorkOrders.FindAsync(workOrder.Id);

        // Assert - Expected Behavior
        Assert.True(success, "Attend event recording should succeed");
        Assert.NotNull(updatedWorkOrder!.AttendActualTime);
        Assert.True(updatedWorkOrder.AttendActualTime.HasValue, "AttendActualTime should be captured");
        Assert.Contains(updatedWorkOrder.AttendStatus, new[] { "OK", "BREACHED" });
    }

    /// <summary>
    /// Defect 6: Breach Detection Not Working
    /// 
    /// **Expected Behavior (Requirement 2.6)**: 
    /// WHEN an SLA timer exceeds its configured limit 
    /// THEN the system SHALL display "BREACHED" in red color and update the status field
    /// 
    /// **Bug Condition**: Status remains "PENDING" instead of changing to "BREACHED"
    /// </summary>
    [Fact]
    public async Task Defect6_BreachDetection_ShouldUpdateStatus()
    {
        // Arrange - Create work order with past RespondDueTime
        var workOrder = new WorkOrder
        {
            TaskNumber = "WO-12349",
            Description = "Test Work Order for Breach",
            Priority = "P1",
            Status = "New",
            AssignedTime = DateTime.Now.AddMinutes(-10), // Assigned 10 minutes ago
            RespondDueTime = DateTime.Now.AddMinutes(-5), // Due 5 minutes ago (breached)
            AttendDueTime = DateTime.Now.AddMinutes(5),
            ResolveDueTime = DateTime.Now.AddMinutes(50),
            RespondStatus = "PENDING",
            AttendStatus = "PENDING",
            ResolveStatus = "PENDING"
        };
        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        // Act - Monitor SLA for breaches
        var changed = await _slaService.MonitorSla(workOrder);

        // Reload work order
        var updatedWorkOrder = await _context.WorkOrders.FindAsync(workOrder.Id);

        // Assert - Expected Behavior
        Assert.True(changed, "MonitorSla should detect changes");
        Assert.Equal("BREACHED", updatedWorkOrder!.RespondStatus);
        Assert.Equal("PENDING", updatedWorkOrder.AttendStatus); // Not breached yet
    }

    /// <summary>
    /// Defect 7: SLA Config Not Loaded on Page Load
    /// 
    /// **Expected Behavior (Requirement 2.7)**: 
    /// WHEN the work order detail page loads with an assigned work order 
    /// THEN the system SHALL load the SLA configuration from the database
    /// 
    /// **Bug Condition**: SLA config is not loaded on page load
    /// </summary>
    [Fact]
    public async Task Defect7_PageLoad_ShouldLoadSLAConfig()
    {
        // Arrange - Create assigned work order
        var workOrder = new WorkOrder
        {
            TaskNumber = "WO-12350",
            Description = "Test Work Order Already Assigned",
            Priority = "P2",
            Status = "In Progress",
            AssignedTime = DateTime.Now.AddHours(-1),
            RespondDueTime = DateTime.Now.AddMinutes(30),
            AttendDueTime = DateTime.Now.AddMinutes(60),
            ResolveDueTime = DateTime.Now.AddMinutes(240)
        };
        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        // Act - Simulate page load: check if work order is assigned and load config
        var loadedWorkOrder = await _context.WorkOrders.FindAsync(workOrder.Id);
        SLAPriorityConfig? slaConfig = null;

        if (loadedWorkOrder!.AssignedTime.HasValue && !string.IsNullOrEmpty(loadedWorkOrder.Priority))
        {
            slaConfig = await _slaService.GetSLAConfig(loadedWorkOrder.Priority);
        }

        // Assert - Expected Behavior
        Assert.NotNull(slaConfig);
        Assert.Equal("P2", slaConfig.Priority);
    }

    /// <summary>
    /// Defect 8: Timer Auto-Refresh Not Implemented
    /// 
    /// **Expected Behavior (Requirement 2.8)**: 
    /// WHEN the SLA sidebar component renders 
    /// THEN it SHALL implement a timer that refreshes every second
    /// 
    /// **Bug Condition**: Countdown timers display static values
    /// 
    /// NOTE: This test verifies the calculation logic works correctly.
    /// The actual UI timer refresh is tested through integration tests.
    /// </summary>
    [Fact]
    public async Task Defect8_TimerCalculation_ShouldUpdateCountdown()
    {
        // Arrange
        var workOrder = new WorkOrder
        {
            TaskNumber = "WO-12351",
            Description = "Test Work Order for Timer",
            Priority = "P1",
            Status = "In Progress",
            AssignedTime = DateTime.Now.AddMinutes(-2),
            RespondDueTime = DateTime.Now.AddMinutes(3), // 3 minutes remaining
            AttendDueTime = DateTime.Now.AddMinutes(8),
            ResolveDueTime = DateTime.Now.AddMinutes(58)
        };
        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        // Act - Calculate remaining time at two different points
        var remainingTime1 = _slaService.GetRemainingTime(workOrder.RespondDueTime);
        var formattedTime1 = _slaService.FormatRemainingTime(workOrder.RespondDueTime);

        // Wait 2 seconds
        await Task.Delay(2000);

        var remainingTime2 = _slaService.GetRemainingTime(workOrder.RespondDueTime);
        var formattedTime2 = _slaService.FormatRemainingTime(workOrder.RespondDueTime);

        // Assert - Expected Behavior
        Assert.NotNull(remainingTime1);
        Assert.NotNull(remainingTime2);
        Assert.True(remainingTime2 < remainingTime1, "Remaining time should decrease");
        Assert.NotEqual(formattedTime1, formattedTime2); // Formatted time should change
        
        // Verify format is correct (HH:MM:SS)
        Assert.Matches(@"^\d{2}:\d{2}:\d{2}$", formattedTime1);
        Assert.Matches(@"^\d{2}:\d{2}:\d{2}$", formattedTime2);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
