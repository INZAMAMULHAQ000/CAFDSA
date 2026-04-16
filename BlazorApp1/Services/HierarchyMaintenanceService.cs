using BlazorApp1.Models;
using BlazorApp1.Data;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Services;

public class HierarchyMaintenanceService
{
    private readonly IDbContextFactory<CafmDbContext> _dbContextFactory;

    public HierarchyMaintenanceService(IDbContextFactory<CafmDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    /// <summary>
    /// Performs a "Senior Architect" Reset: Wipes all operational/transactional data 
    /// to provide a perfectly clean slate for Phase 2 hierarchy seeding.
    /// </summary>
    public async Task<string> ResetHierarchyAsync()
    {
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        using var transaction = await dbContext.Database.BeginTransactionAsync();

        try
        {
            // --- STEP 1: WIPE TRANSACTIONAL DATA (The "Leaf" dependencies) ---
            // These tables reference Locations/Buildings and must go first.
            
            await dbContext.Notifications.ExecuteDeleteAsync();
            await dbContext.WorkOrderMaterials.ExecuteDeleteAsync();
            await dbContext.WorkOrderActionImages.ExecuteDeleteAsync();
            await dbContext.WorkOrderActions.ExecuteDeleteAsync();
            await dbContext.WorkOrderEvents.ExecuteDeleteAsync();
            await dbContext.TimeRecords.ExecuteDeleteAsync(); // DbSet name: TimeRecords
            await dbContext.WorkOrderResources.ExecuteDeleteAsync();
            await dbContext.WorkOrderAssignmentHistories.ExecuteDeleteAsync(); // DbSet name: WorkOrderAssignmentHistories
            await dbContext.WorkOrderRequirements.ExecuteDeleteAsync();
            await dbContext.WorkOrderDocuments.ExecuteDeleteAsync();
            await dbContext.WorkOrders.ExecuteDeleteAsync();

            // --- STEP 2: WIPE PERSONNEL DATA (Reporter & Profiles) ---
            // These often have deep links to Buildings/Locations.
            
            await dbContext.Reporters.ExecuteDeleteAsync();
            await dbContext.ReporterProfilesEmployment.ExecuteDeleteAsync();
            await dbContext.ReporterProfilesGeneral.ExecuteDeleteAsync();
            await dbContext.ReporterProfilesNotes.ExecuteDeleteAsync();
            await dbContext.ReporterProfilesCommunications.ExecuteDeleteAsync();
            await dbContext.ReporterProfiles.ExecuteDeleteAsync();

            // --- STEP 3: WIPE HIERARCHY & PLANS ---
            
            await dbContext.PpmPlans.ExecuteDeleteAsync();
            await dbContext.Assets.ExecuteDeleteAsync();
            await dbContext.Rooms.ExecuteDeleteAsync();
            await dbContext.Floors.ExecuteDeleteAsync();

            // Clear Building & Location Detail Tables
            await dbContext.BuildingsGeneral.ExecuteDeleteAsync();
            await dbContext.BuildingsDetails.ExecuteDeleteAsync();
            await dbContext.BuildingsGeographic.ExecuteDeleteAsync();
            await dbContext.BuildingsOther.ExecuteDeleteAsync();
            await dbContext.BuildingsNotes.ExecuteDeleteAsync();

            await dbContext.LocationsGeneral.ExecuteDeleteAsync();
            await dbContext.LocationsOther.ExecuteDeleteAsync();
            await dbContext.LocationsNotes.ExecuteDeleteAsync();

            // Strict hierarchy: delete order ensures no constraint violations

            await dbContext.Buildings.ExecuteDeleteAsync();
            await dbContext.Locations.ExecuteDeleteAsync();

            // --- STEP 4: SEED CLEAN HIERARCHY (PHASE 2 SPEC) ---
            
            var loc001 = new Location { Name = "Main Location", LocationCode = "LOC001" };
            dbContext.Locations.Add(loc001);
            await dbContext.SaveChangesAsync();

            var bd01 = new Building { Name = "Building 01", BuildingCode = "LOC001-BD-01", LocationId = loc001.Id };
            var bd02 = new Building { Name = "Building 02", BuildingCode = "LOC001-BD-02", LocationId = loc001.Id };
            dbContext.Buildings.AddRange(bd01, bd02);
            await dbContext.SaveChangesAsync();

            var f03 = new Floor { Name = "Floor 03", FloorCode = "LOC001-BD-01-F03", BuildingId = bd01.Id };
            dbContext.Floors.Add(f03);
            await dbContext.SaveChangesAsync();

            var r01 = new Room { Name = "Room 01", RoomCode = "LOC001-BD-01-F03-R01", FloorId = f03.Id };
            dbContext.Rooms.Add(r01);
            await dbContext.SaveChangesAsync();

            var asset79 = new Asset { AssetName = "HVAC Unit", AssetCode = "LOC001-BD-01-F03-R01-HVAC-79", RoomId = r01.Id };
            dbContext.Assets.Add(asset79);
            await dbContext.SaveChangesAsync();

            await transaction.CommitAsync();
            return "SUCCESS: Full Operational Reset and Hierarchy Seeding completed. Environment is now Clean.";
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return $"FATAL ERROR: {ex.Message}";
        }
    }

    /// <summary>
    /// Phase 3: Integrity Validation.
    /// Checks for NULL or Duplicate 'Code' fields across the hierarchy.
    /// Returns a report of any violations.
    /// </summary>
    public async Task<string> ValidateHierarchyIntegrityAsync()
    {
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var report = new System.Text.StringBuilder();
        report.AppendLine("=== Hierarchy Integrity Report ===");

        // Check Locations
        var locNulls = await dbContext.Locations.CountAsync(l => string.IsNullOrEmpty(l.LocationCode));
        var locDupes = await dbContext.Locations.GroupBy(l => l.LocationCode).Where(g => g.Count() > 1).CountAsync();
        if (locNulls > 0) report.AppendLine($"- Locations: {locNulls} NULL codes found.");
        if (locDupes > 0) report.AppendLine($"- Locations: {locDupes} duplicate codes found.");

        // Check Buildings
        var bldNulls = await dbContext.Buildings.CountAsync(b => string.IsNullOrEmpty(b.BuildingCode));
        var bldDupes = await dbContext.Buildings.GroupBy(b => b.BuildingCode).Where(g => g.Count() > 1).CountAsync();
        if (bldNulls > 0) report.AppendLine($"- Buildings: {bldNulls} NULL codes found.");
        if (bldDupes > 0) report.AppendLine($"- Buildings: {bldDupes} duplicate codes found.");

        // Check Floors
        var flrNulls = await dbContext.Floors.CountAsync(f => string.IsNullOrEmpty(f.FloorCode));
        var flrDupes = await dbContext.Floors.GroupBy(f => f.FloorCode).Where(g => g.Count() > 1).CountAsync();
        if (flrNulls > 0) report.AppendLine($"- Floors: {flrNulls} NULL codes found.");
        if (flrDupes > 0) report.AppendLine($"- Floors: {flrDupes} duplicate codes found.");

        // Check Rooms
        var rmNulls = await dbContext.Rooms.CountAsync(r => string.IsNullOrEmpty(r.RoomCode));
        var rmDupes = await dbContext.Rooms.GroupBy(r => r.RoomCode).Where(g => g.Count() > 1).CountAsync();
        if (rmNulls > 0) report.AppendLine($"- Rooms: {rmNulls} NULL codes found.");
        if (rmDupes > 0) report.AppendLine($"- Rooms: {rmDupes} duplicate codes found.");

        // Check Assets
        var astNulls = await dbContext.Assets.CountAsync(a => string.IsNullOrEmpty(a.AssetCode));
        var astDupes = await dbContext.Assets.GroupBy(a => a.AssetCode).Where(g => g.Count() > 1).CountAsync();
        if (astNulls > 0) report.AppendLine($"- Assets: {astNulls} NULL codes found.");
        if (astDupes > 0) report.AppendLine($"- Assets: {astDupes} duplicate codes found.");

        if (report.Length <= "=== Hierarchy Integrity Report ===\r\n".Length + 2)
            return "SUCCESS: No integrity violations found. Database is ready for Phase 3 constraints.";

        return report.ToString();
    }
}
