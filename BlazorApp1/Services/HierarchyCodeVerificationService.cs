using BlazorApp1.Models;
using BlazorApp1.Data;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Services;

/// <summary>
/// Service to verify hierarchical code integrity.
/// Checks that all codes follow the proper prefix chain:
/// - Building: LocationCode-BuildingCode
/// - Floor: LocationCode-BuildingCode-FloorCode
/// - Room: LocationCode-BuildingCode-FloorCode-RoomCode
/// - Asset: LocationCode-BuildingCode-FloorCode-RoomCode-AssetCode
/// </summary>
public class HierarchyCodeVerificationService
{
    private readonly IDbContextFactory<CafmDbContext> _dbContextFactory;

    public HierarchyCodeVerificationService(IDbContextFactory<CafmDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    /// <summary>
    /// Verifies all hierarchical codes and returns a detailed report.
    /// </summary>
    public async Task<HierarchyVerificationReport> VerifyAsync()
    {
        using var dbContext = await _dbContextFactory.CreateDbContextAsync();
        var report = new HierarchyVerificationReport();

        // Load all hierarchy data
        var locations = await dbContext.Locations
            .Include(l => l.Buildings)
                .ThenInclude(b => b.Floors)
                    .ThenInclude(f => f.Rooms)
                        .ThenInclude(r => r.Assets)
            .ToListAsync();

        foreach (var location in locations)
        {
            if (string.IsNullOrEmpty(location.LocationCode))
            {
                report.NullCodes.Add(new CodeViolation
                {
                    EntityType = "Location",
                    Id = location.Id,
                    Name = location.Name,
                    Code = null,
                    Issue = "LocationCode is NULL or empty"
                });
                continue;
            }

            foreach (var building in location.Buildings)
            {
                // Check Building code
                VerifyBuildingCode(report, building, location.LocationCode);

                foreach (var floor in building.Floors)
                {
                    // Check Floor code
                    VerifyFloorCode(report, floor, building.BuildingCode, location.LocationCode);

                    foreach (var room in floor.Rooms)
                    {
                        // Check Room code
                        VerifyRoomCode(report, room, floor.FloorCode, location.LocationCode, building.BuildingCode);

                        foreach (var asset in room.Assets)
                        {
                            // Check Asset code
                            VerifyAssetCode(report, asset, room.RoomCode, floor.FloorCode, building.BuildingCode, location.LocationCode);
                        }
                    }
                }
            }
        }

        // Check for orphaned entities (not reachable from Location)
        await CheckOrphansAsync(report, dbContext);

        report.GeneratedAt = DateTime.UtcNow;
        return report;
    }

    private void VerifyBuildingCode(HierarchyVerificationReport report, Building building, string locationCode)
    {
        if (string.IsNullOrEmpty(building.BuildingCode))
        {
            report.NullCodes.Add(new CodeViolation
            {
                EntityType = "Building",
                Id = building.Id,
                Name = building.Name,
                Code = null,
                Issue = "BuildingCode is NULL or empty",
                ParentLocationCode = locationCode
            });
            return;
        }

        // Check if BuildingCode starts with LocationCode
        if (!building.BuildingCode.StartsWith(locationCode, StringComparison.OrdinalIgnoreCase))
        {
            report.PrefixViolations.Add(new CodeViolation
            {
                EntityType = "Building",
                Id = building.Id,
                Name = building.Name,
                Code = building.BuildingCode,
                Issue = $"BuildingCode '{building.BuildingCode}' does not start with LocationCode '{locationCode}'",
                ParentLocationCode = locationCode,
                ExpectedPrefix = $"{locationCode}-"
            });
        }
    }

    private void VerifyFloorCode(HierarchyVerificationReport report, Floor floor, string buildingCode, string locationCode)
    {
        if (string.IsNullOrEmpty(floor.FloorCode))
        {
            report.NullCodes.Add(new CodeViolation
            {
                EntityType = "Floor",
                Id = floor.Id,
                Name = floor.Name,
                Code = null,
                Issue = "FloorCode is NULL or empty",
                ParentBuildingCode = buildingCode,
                ParentLocationCode = locationCode
            });
            return;
        }

        // Check if FloorCode starts with BuildingCode (which already includes LocationCode)
        if (!floor.FloorCode.StartsWith(buildingCode, StringComparison.OrdinalIgnoreCase))
        {
            report.PrefixViolations.Add(new CodeViolation
            {
                EntityType = "Floor",
                Id = floor.Id,
                Name = floor.Name,
                Code = floor.FloorCode,
                Issue = $"FloorCode '{floor.FloorCode}' does not start with BuildingCode '{buildingCode}'",
                ParentBuildingCode = buildingCode,
                ParentLocationCode = locationCode,
                ExpectedPrefix = $"{buildingCode}-"
            });
        }
    }

    private void VerifyRoomCode(HierarchyVerificationReport report, Room room, string floorCode, string locationCode, string buildingCode)
    {
        if (string.IsNullOrEmpty(room.RoomCode))
        {
            report.NullCodes.Add(new CodeViolation
            {
                EntityType = "Room",
                Id = room.Id,
                Name = room.Name,
                Code = null,
                Issue = "RoomCode is NULL or empty",
                ParentFloorCode = floorCode,
                ParentBuildingCode = buildingCode,
                ParentLocationCode = locationCode
            });
            return;
        }

        // Check if RoomCode starts with FloorCode
        if (!room.RoomCode.StartsWith(floorCode, StringComparison.OrdinalIgnoreCase))
        {
            report.PrefixViolations.Add(new CodeViolation
            {
                EntityType = "Room",
                Id = room.Id,
                Name = room.Name,
                Code = room.RoomCode,
                Issue = $"RoomCode '{room.RoomCode}' does not start with FloorCode '{floorCode}'",
                ParentFloorCode = floorCode,
                ParentBuildingCode = buildingCode,
                ParentLocationCode = locationCode,
                ExpectedPrefix = $"{floorCode}-"
            });
        }
    }

    private void VerifyAssetCode(HierarchyVerificationReport report, Asset asset, string roomCode, string floorCode, string buildingCode, string locationCode)
    {
        if (string.IsNullOrEmpty(asset.AssetCode))
        {
            report.NullCodes.Add(new CodeViolation
            {
                EntityType = "Asset",
                Id = asset.Id,
                Name = asset.AssetName,
                Code = null,
                Issue = "AssetCode is NULL or empty",
                ParentRoomCode = roomCode,
                ParentFloorCode = floorCode,
                ParentBuildingCode = buildingCode,
                ParentLocationCode = locationCode
            });
            return;
        }

        // Check if AssetCode starts with RoomCode
        if (!asset.AssetCode.StartsWith(roomCode, StringComparison.OrdinalIgnoreCase))
        {
            report.PrefixViolations.Add(new CodeViolation
            {
                EntityType = "Asset",
                Id = asset.Id,
                Name = asset.AssetName,
                Code = asset.AssetCode,
                Issue = $"AssetCode '{asset.AssetCode}' does not start with RoomCode '{roomCode}'",
                ParentRoomCode = roomCode,
                ParentFloorCode = floorCode,
                ParentBuildingCode = buildingCode,
                ParentLocationCode = locationCode,
                ExpectedPrefix = $"{roomCode}-"
            });
        }
    }

    private async Task CheckOrphansAsync(HierarchyVerificationReport report, CafmDbContext dbContext)
    {
        // Check for Buildings without valid Location
        var orphanBuildings = await dbContext.Buildings
            .Where(b => !dbContext.Locations.Any(l => l.Id == b.LocationId))
            .ToListAsync();

        foreach (var building in orphanBuildings)
        {
            report.Orphans.Add(new CodeViolation
            {
                EntityType = "Building",
                Id = building.Id,
                Name = building.Name,
                Code = building.BuildingCode,
                Issue = $"Building has invalid LocationId {building.LocationId}"
            });
        }

        // Check for Floors without valid Building
        var orphanFloors = await dbContext.Floors
            .Where(f => !dbContext.Buildings.Any(b => b.Id == f.BuildingId))
            .ToListAsync();

        foreach (var floor in orphanFloors)
        {
            report.Orphans.Add(new CodeViolation
            {
                EntityType = "Floor",
                Id = floor.Id,
                Name = floor.Name,
                Code = floor.FloorCode,
                Issue = $"Floor has invalid BuildingId {floor.BuildingId}"
            });
        }

        // Check for Rooms without valid Floor
        var orphanRooms = await dbContext.Rooms
            .Where(r => !dbContext.Floors.Any(f => f.Id == r.FloorId))
            .ToListAsync();

        foreach (var room in orphanRooms)
        {
            report.Orphans.Add(new CodeViolation
            {
                EntityType = "Room",
                Id = room.Id,
                Name = room.Name,
                Code = room.RoomCode,
                Issue = $"Room has invalid FloorId {room.FloorId}"
            });
        }

        // Check for Assets without valid Room
        var orphanAssets = await dbContext.Assets
            .Where(a => !dbContext.Rooms.Any(r => r.Id == a.RoomId))
            .ToListAsync();

        foreach (var asset in orphanAssets)
        {
            report.Orphans.Add(new CodeViolation
            {
                EntityType = "Asset",
                Id = asset.Id,
                Name = asset.AssetName,
                Code = asset.AssetCode,
                Issue = $"Asset has invalid RoomId {asset.RoomId}"
            });
        }
    }

    /// <summary>
    /// Generates a human-readable summary of the verification report.
    /// </summary>
    public string GenerateSummary(HierarchyVerificationReport report)
    {
        var sb = new System.Text.StringBuilder();

        sb.AppendLine("=== HIERARCHY CODE VERIFICATION REPORT ===");
        sb.AppendLine($"Generated: {report.GeneratedAt:yyyy-MM-dd HH:mm:ss} UTC");
        sb.AppendLine();

        // Summary counts
        sb.AppendLine("--- SUMMARY ---");
        sb.AppendLine($"Total Prefix Violations: {report.PrefixViolations.Count}");
        sb.AppendLine($"Total NULL Codes: {report.NullCodes.Count}");
        sb.AppendLine($"Total Orphaned Records: {report.Orphans.Count}");
        sb.AppendLine($"Total Issues: {report.PrefixViolations.Count + report.NullCodes.Count + report.Orphans.Count}");
        sb.AppendLine();

        // Prefix Violations
        if (report.PrefixViolations.Count > 0)
        {
            sb.AppendLine("--- PREFIX VIOLATIONS ---");
            foreach (var violation in report.PrefixViolations.OrderBy(v => v.EntityType).ThenBy(v => v.Id))
            {
                sb.AppendLine($"[{violation.EntityType}] ID:{violation.Id} '{violation.Name}'");
                sb.AppendLine($"  Current Code: {violation.Code}");
                sb.AppendLine($"  Expected Prefix: {violation.ExpectedPrefix}");
                sb.AppendLine($"  Issue: {violation.Issue}");
                sb.AppendLine();
            }
        }

        // NULL Codes
        if (report.NullCodes.Count > 0)
        {
            sb.AppendLine("--- NULL/EMPTY CODES ---");
            foreach (var violation in report.NullCodes.OrderBy(v => v.EntityType).ThenBy(v => v.Id))
            {
                sb.AppendLine($"[{violation.EntityType}] ID:{violation.Id} '{violation.Name}'");
                sb.AppendLine($"  Issue: {violation.Issue}");
                sb.AppendLine();
            }
        }

        // Orphans
        if (report.Orphans.Count > 0)
        {
            sb.AppendLine("--- ORPHANED RECORDS ---");
            foreach (var violation in report.Orphans.OrderBy(v => v.EntityType).ThenBy(v => v.Id))
            {
                sb.AppendLine($"[{violation.EntityType}] ID:{violation.Id} '{violation.Name}' Code: {violation.Code}");
                sb.AppendLine($"  Issue: {violation.Issue}");
                sb.AppendLine();
            }
        }

        if (report.PrefixViolations.Count == 0 && report.NullCodes.Count == 0 && report.Orphans.Count == 0)
        {
            sb.AppendLine("STATUS: ALL CLEAR - No hierarchy issues found!");
        }
        else
        {
            sb.AppendLine("STATUS: ISSUES FOUND - Review and fix recommended");
        }

        return sb.ToString();
    }
}

/// <summary>
/// Report containing all verification results.
/// </summary>
public class HierarchyVerificationReport
{
    public DateTime GeneratedAt { get; set; }
    public List<CodeViolation> PrefixViolations { get; set; } = new();
    public List<CodeViolation> NullCodes { get; set; } = new();
    public List<CodeViolation> Orphans { get; set; } = new();
}

/// <summary>
/// Represents a single code violation.
/// </summary>
public class CodeViolation
{
    public string EntityType { get; set; } = string.Empty;
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string Issue { get; set; } = string.Empty;
    public string? ExpectedPrefix { get; set; }
    public string? ParentLocationCode { get; set; }
    public string? ParentBuildingCode { get; set; }
    public string? ParentFloorCode { get; set; }
    public string? ParentRoomCode { get; set; }
}
