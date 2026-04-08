using BlazorApp1.Data;
using BlazorApp1.Models;
using BlazorApp1.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BlazorApp1.Tests;

/// <summary>
/// Integration Gap Tests for SLA Tracking Assignment Fix
/// 
/// These tests document the expected behavior after the UI integration fixes are implemented.
/// They verify that the service layer works correctly and establish the baseline for integration testing.
/// 
/// **Status**: Service layer tests PASS - bugs are in UI integration layer (TaskDetail.razor, SLASidebar.razor)
/// 
/// **Validates: Requirements 2.1, 2.2, 2.3, 2.4, 2.5, 2.6, 2.7, 2.8**
/// </summary>
public class SLATrackingIntegrationGapTests : IDisposable
{
    private readonly CafmDbContext _context;
    private readonly SlaService _slaService;

    public SLATrackingIntegrationGapTests()
    {
        var options = new DbContextOptionsBuilder<CafmDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new CafmDbContext(options);
        _slaService = new SlaService(_context);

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
    /// Integration Gap 1: SelectAssignee Method
    /// 
    /// **Service Layer**: ✅ InitializeSLAOnAssignment works correctly
    /// **UI Integration**: ❌ TaskDetail.razor SelectAssignee method needs to:
    ///   1. Call await SlaService.InitializeSLAOnAssignment(task.Id, task.Priority)
    ///   2. Reload work order from database to get updated SLA fields
    ///   3. Load SLA config: currentSLAConfig = await SlaService.GetSLAConfig(task.Priority)
    ///   4. Call StateHasChanged() to trigger UI update
    /// </summary>
    [Fact]
    public async Task ServiceLayer_InitializeSLAOnAssignment_WorksCorrectly()
    {
        // Arrange
        var workOrder = new WorkOrder
        {
            TaskNumber = "WO-TEST-001",
            Description = "Test Assignment Flow",
            Priority = "P1",
            Status = "New"
        };
        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        // Act - This is what SelectAssignee SHOULD do
        var success = await _slaService.InitializeSLAOnAssignment(workOrder.Id, workOrder.Priority);
        var updatedWorkOrder = await _context.WorkOrders.FindAsync(workOrder.Id);
        var slaConfig = await _slaService.GetSLAConfig(workOrder.Priority);

        // Assert - Verify service layer works
        Assert.True(success);
        Assert.NotNull(updatedWorkOrder!.AssignedTime);
        Assert.NotNull(updatedWorkOrder.RespondDueTime);
        Assert.NotNull(updatedWorkOrder.AttendDueTime);
        Assert.NotNull(slaConfig);
    }

    /// <summary>
    /// Integration Gap 2: Page Load SLA Config
    /// 
    /// **Service Layer**: ✅ GetSLAConfig works correctly
    /// **UI Integration**: ❌ TaskDetail.razor OnInitializedAsync needs to:
    ///   1. Check if task.AssignedTime.HasValue && !string.IsNullOrEmpty(task.Priority)
    ///   2. If true, call currentSLAConfig = await SlaService.GetSLAConfig(task.Priority)
    /// </summary>
    [Fact]
    public async Task ServiceLayer_GetSLAConfig_WorksCorrectly()
    {
        // Arrange - Simulate page load with assigned work order
        var workOrder = new WorkOrder
        {
            TaskNumber = "WO-TEST-002",
            Description = "Test Page Load",
            Priority = "P2",
            Status = "In Progress",
            AssignedTime = DateTime.Now.AddHours(-1),
            RespondDueTime = DateTime.Now.AddMinutes(30),
            AttendDueTime = DateTime.Now.AddMinutes(60)
        };
        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        // Act - This is what OnInitializedAsync SHOULD do
        var loadedWorkOrder = await _context.WorkOrders.FindAsync(workOrder.Id);
        SLAPriorityConfig? slaConfig = null;
        
        if (loadedWorkOrder!.AssignedTime.HasValue && !string.IsNullOrEmpty(loadedWorkOrder.Priority))
        {
            slaConfig = await _slaService.GetSLAConfig(loadedWorkOrder.Priority);
        }

        // Assert - Verify service layer works
        Assert.NotNull(slaConfig);
        Assert.Equal("P2", slaConfig.Priority);
    }

    /// <summary>
    /// Integration Gap 3: LOC Update Attend Event
    /// 
    /// **Service Layer**: ✅ RecordAttendEvent works correctly
    /// **UI Integration**: ❌ TaskDetail.razor SetLocFromLookup needs to:
    ///   1. Check if name == "On Site"
    ///   2. If true and task.Id != 0 && task.AssignedTime.HasValue && !task.AttendActualTime.HasValue
    ///   3. Call await SlaService.RecordAttendEvent(task.Id)
    ///   4. Reload work order and call StateHasChanged()
    /// </summary>
    [Fact]
    public async Task ServiceLayer_RecordAttendEvent_WorksCorrectly()
    {
        // Arrange
        var workOrder = new WorkOrder
        {
            TaskNumber = "WO-TEST-003",
            Description = "Test Attend Event",
            Priority = "P1",
            Status = "In Progress",
            LevelOfCompletion = "Travelling",
            AssignedTime = DateTime.Now.AddMinutes(-5),
            RespondDueTime = DateTime.Now.AddMinutes(5),
            AttendDueTime = DateTime.Now.AddMinutes(10),
            RespondStatus = "PENDING",
            AttendStatus = "PENDING"
        };
        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        // Act - This is what SetLocFromLookup SHOULD do when LOC = "On Site"
        workOrder.LevelOfCompletion = "On Site";
        await _context.SaveChangesAsync();
        
        var success = await _slaService.RecordAttendEvent(workOrder.Id);
        var updatedWorkOrder = await _context.WorkOrders.FindAsync(workOrder.Id);

        // Assert - Verify service layer works
        Assert.True(success);
        Assert.NotNull(updatedWorkOrder!.AttendActualTime);
        Assert.Contains(updatedWorkOrder.AttendStatus, new[] { "OK", "BREACHED" });
    }

    /// <summary>
    /// Integration Gap 4: Priority Selection Config Load
    /// 
    /// **Service Layer**: ✅ GetSLAConfig works correctly
    /// **UI Integration**: ❌ TaskDetail.razor SetPriorityFromLookup needs to:
    ///   1. After setting task.Priority = code
    ///   2. Call currentSLAConfig = await SlaService.GetSLAConfig(code)
    ///   3. Call StateHasChanged()
    /// </summary>
    [Fact]
    public async Task ServiceLayer_PrioritySelection_LoadsConfig()
    {
        // Act - This is what SetPriorityFromLookup SHOULD do
        var selectedPriority = "P3";
        var slaConfig = await _slaService.GetSLAConfig(selectedPriority);

        // Assert - Verify service layer works
        Assert.NotNull(slaConfig);
        Assert.Equal("P3", slaConfig.Priority);
        Assert.Equal(180, slaConfig.RespondMinutes);
        Assert.Equal(360, slaConfig.AttendMinutes);
        Assert.Equal(1440, slaConfig.ResolveMinutes);
    }

    /// <summary>
    /// Integration Gap 5: Breach Detection Timer
    /// 
    /// **Service Layer**: ✅ MonitorSla works correctly
    /// **UI Integration**: ❌ TaskDetail.razor needs to:
    ///   1. Add private Timer? _slaMonitorTimer field
    ///   2. In OnAfterRenderAsync (firstRender), if task.AssignedTime.HasValue, start timer (10 seconds)
    ///   3. Timer callback: await SlaService.MonitorSla(task), if changed reload and StateHasChanged()
    ///   4. Dispose timer in DisposeAsync
    /// </summary>
    [Fact]
    public async Task ServiceLayer_MonitorSla_DetectsBreaches()
    {
        // Arrange - Work order with breached respond SLA
        var workOrder = new WorkOrder
        {
            TaskNumber = "WO-TEST-004",
            Description = "Test Breach Detection",
            Priority = "P1",
            Status = "In Progress",
            AssignedTime = DateTime.Now.AddMinutes(-10),
            RespondDueTime = DateTime.Now.AddMinutes(-5), // Breached
            AttendDueTime = DateTime.Now.AddMinutes(5),
            RespondStatus = "PENDING",
            AttendStatus = "PENDING"
        };
        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        // Act - This is what the timer callback SHOULD do
        var changed = await _slaService.MonitorSla(workOrder);
        await _context.SaveChangesAsync(); // MonitorSla saves changes
        var updatedWorkOrder = await _context.WorkOrders.FindAsync(workOrder.Id);

        // Assert - Verify service layer works
        Assert.True(changed);
        Assert.Equal("BREACHED", updatedWorkOrder!.RespondStatus);
        Assert.Equal("PENDING", updatedWorkOrder.AttendStatus);
    }

    /// <summary>
    /// Integration Gap 6: Timer Calculation and Formatting
    /// 
    /// **Service Layer**: ✅ GetRemainingTime and FormatRemainingTime work correctly
    /// **UI Integration**: ❌ SLASidebar.razor needs to:
    ///   1. Add private Timer? _refreshTimer field
    ///   2. In OnAfterRenderAsync (firstRender), if WorkOrder.AssignedTime.HasValue, start timer (1 second)
    ///   3. Timer callback: InvokeAsync(StateHasChanged)
    ///   4. Dispose timer in DisposeAsync
    /// </summary>
    [Fact]
    public async Task ServiceLayer_TimerCalculation_WorksCorrectly()
    {
        // Arrange
        var dueTime = DateTime.Now.AddMinutes(5);

        // Act - This is what the UI SHOULD use for display
        var remainingTime1 = _slaService.GetRemainingTime(dueTime);
        var formattedTime1 = _slaService.FormatRemainingTime(dueTime);

        await Task.Delay(2000); // Wait 2 seconds

        var remainingTime2 = _slaService.GetRemainingTime(dueTime);
        var formattedTime2 = _slaService.FormatRemainingTime(dueTime);

        // Assert - Verify service layer works
        Assert.NotNull(remainingTime1);
        Assert.NotNull(remainingTime2);
        Assert.True(remainingTime2 < remainingTime1);
        Assert.NotEqual(formattedTime1, formattedTime2);
        Assert.Matches(@"^\d{2}:\d{2}:\d{2}$", formattedTime1);
    }

    /// <summary>
    /// Integration Gap 7: Header Bar Field References
    /// 
    /// **Expected Behavior**: Header bar should use RespondDueTime and ResolveDueTime (new SLA engine)
    /// **Current Bug**: Header bar uses ResponseDueDate and ResolutionDueDate (old SLA engine)
    /// 
    /// **UI Integration**: ❌ TaskDetail.razor header bar needs to:
    ///   1. Replace task.ResponseDueDate with task.RespondDueTime
    ///   2. Replace task.ResolutionDueDate with task.ResolveDueTime
    ///   3. Update GetSlaColor and GetTimeLeft methods to use new fields
    /// </summary>
    [Fact]
    public async Task ServiceLayer_NewSLAFields_ArePopulated()
    {
        // Arrange
        var workOrder = new WorkOrder
        {
            TaskNumber = "WO-TEST-005",
            Description = "Test New SLA Fields",
            Priority = "P2",
            Status = "New"
        };
        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        // Act
        await _slaService.InitializeSLAOnAssignment(workOrder.Id, workOrder.Priority);
        var updatedWorkOrder = await _context.WorkOrders.FindAsync(workOrder.Id);

        // Assert - Verify new SLA engine fields are populated
        Assert.NotNull(updatedWorkOrder!.RespondDueTime); // New field
        Assert.NotNull(updatedWorkOrder.ResolveDueTime);  // New field
        Assert.Null(updatedWorkOrder.ResponseDueDate);    // Old field (should not be used)
        Assert.Null(updatedWorkOrder.ResolutionDueDate);  // Old field (should not be used)
    }

    /// <summary>
    /// Integration Gap 8: P4 Priority No Resolve SLA
    /// 
    /// **Expected Behavior**: P4 work orders should not have ResolveDueTime
    /// **Preservation Requirement**: This behavior must be maintained
    /// </summary>
    [Fact]
    public async Task ServiceLayer_P4Priority_NoResolveSLA()
    {
        // Arrange
        var workOrder = new WorkOrder
        {
            TaskNumber = "WO-TEST-006",
            Description = "Test P4 Priority",
            Priority = "P4",
            Status = "New"
        };
        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        // Act
        await _slaService.InitializeSLAOnAssignment(workOrder.Id, workOrder.Priority);
        var updatedWorkOrder = await _context.WorkOrders.FindAsync(workOrder.Id);

        // Assert - Verify P4 has no resolve SLA
        Assert.NotNull(updatedWorkOrder!.RespondDueTime);
        Assert.NotNull(updatedWorkOrder.AttendDueTime);
        Assert.Null(updatedWorkOrder.ResolveDueTime); // P4 should not have resolve SLA
        Assert.Null(updatedWorkOrder.ResolveStatus);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
