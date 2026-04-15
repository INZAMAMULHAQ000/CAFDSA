using BlazorApp1.Models;
using BlazorApp1.Data;
using Microsoft.EntityFrameworkCore;
using MiniExcelLibs;

namespace BlazorApp1.Services;

public class PpmBulkService
{
    private readonly IDbContextFactory<CafmDbContext> _dbContextFactory;

    private class HierarchyCache
    {
        public HashSet<string> LocationNames { get; set; } = new(StringComparer.OrdinalIgnoreCase);
        public HashSet<string> BuildingLinks { get; set; } = new(StringComparer.OrdinalIgnoreCase); // "LocName|BldName"
        public HashSet<string> FloorLinks { get; set; } = new(StringComparer.OrdinalIgnoreCase);    // "LocName|BldName|FloorName"
        public HashSet<string> RoomLinks { get; set; } = new(StringComparer.OrdinalIgnoreCase);     // "LocName|BldName|FloorName|RoomName"
    }

    public PpmBulkService(IDbContextFactory<CafmDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<List<BulkPpmDto>> ParsePpmExcelAsync(Stream excelStream)
    {
        var results = new List<BulkPpmDto>();

        // Get all valid asset codes from database
        using var dbContext = _dbContextFactory.CreateDbContext();
        var validAssetCodes = await dbContext.Assets
            .Select(a => a.AssetCode)
            .ToHashSetAsync();

        // Get hierarchy data for efficient validation
        var locationList = await dbContext.Locations
            .Include(l => l.Buildings)
                .ThenInclude(b => b.Floors)
                    .ThenInclude(f => f.Rooms)
            .ToListAsync();

        var hierarchy = new HierarchyCache();
        foreach (var l in locationList)
        {
            if (string.IsNullOrEmpty(l.Name)) continue;
            hierarchy.LocationNames.Add(l.Name);
            foreach (var b in l.Buildings)
            {
                if (string.IsNullOrEmpty(b.Name)) continue;
                hierarchy.BuildingLinks.Add($"{l.Name}|{b.Name}");
                foreach (var f in b.Floors)
                {
                    if (string.IsNullOrEmpty(f.Name)) continue;
                    hierarchy.FloorLinks.Add($"{l.Name}|{b.Name}|{f.Name}");
                    foreach (var r in f.Rooms)
                    {
                        if (string.IsNullOrEmpty(r.Name)) continue;
                        hierarchy.RoomLinks.Add($"{l.Name}|{b.Name}|{f.Name}|{r.Name}");
                    }
                }
            }
        }

        try
        {
            var rows = excelStream.Query(useHeaderRow: true).ToList();
            if (rows.Count == 0 || !(rows[0] is IDictionary<string, object> firstRow))
            {
                var errorDto = new BulkPpmDto { RowNumber = 0, IsValid = false };
                errorDto.Errors.Add("The Excel file seems to be empty or missing headers.");
                results.Add(errorDto);
                return results;
            }

            int rowNumber = 2; // Starting from 2 because Header is 1

            foreach (IDictionary<string, object> row in rows)
            {
                // Helper to get value with casing/space flexibility
                object? GetRawValue(params string[] keys)
                {
                    foreach (var key in keys)
                    {
                        if (row.ContainsKey(key)) return row[key];

                        var normalizedKey = key.Replace(" ", "").ToLower();
                        foreach (var existingKey in row.Keys)
                        {
                            if (existingKey.Replace(" ", "").ToLower() == normalizedKey)
                                return row[existingKey];
                        }
                    }
                    return null;
                }

                string? GetValue(params string[] keys) => GetRawValue(keys)?.ToString();

                DateTime? ParseDate(params string[] keys)
                {
                    var val = GetRawValue(keys);
                    if (val is DateTime dt) return dt;
                    if (val != null && DateTime.TryParse(val.ToString(), out DateTime parsed)) return parsed;
                    return null;
                }

                var dto = new BulkPpmDto
                {
                    RowNumber = rowNumber,
                    AssetName = GetValue("AssetName", "Title", "Asset Name"),
                    AssetCode = GetValue("AssetCode", "Asset Code"),
                    AssetType = GetValue("AssetType", "Asset Type"),
                    AssetTag = GetValue("AssetTag", "Asset Tag"),
                    Frequency = GetValue("Frequency"),
                    StartDate = ParseDate("StartDate", "Start Date"),
                    LocationName = GetValue("Location", "Site", "Location Name"),
                    BuildingName = GetValue("Building", "Building Name"),
                    FloorName = GetValue("Floor", "Floor Name"),
                    RoomName = GetValue("Room", "Room Name")
                };

                // Skip completely empty rows
                if (string.IsNullOrWhiteSpace(dto.AssetName) &&
                    string.IsNullOrWhiteSpace(dto.AssetCode) &&
                    string.IsNullOrWhiteSpace(dto.Frequency) &&
                    dto.StartDate == null)
                {
                    rowNumber++;
                    continue;
                }

                // Perform validation
                ValidateRow(dto, validAssetCodes, hierarchy);

                results.Add(dto);
                rowNumber++;
            }
        }
        catch (Exception ex)
        {
            var errorDto = new BulkPpmDto { RowNumber = 0, IsValid = false };
            errorDto.Errors.Add(ex.Message);
            results.Clear();
            results.Add(errorDto);
        }

        return results;
    }

    private void ValidateRow(BulkPpmDto dto, HashSet<string> validAssetCodes, HierarchyCache hierarchy)
    {
        // 1. AssetCode Validation - Must NOT be empty and Must EXIST in Assets table
        if (string.IsNullOrWhiteSpace(dto.AssetCode))
        {
            dto.Errors.Add("Asset Code is required");
        }
        else if (!validAssetCodes.Contains(dto.AssetCode))
        {
            dto.Errors.Add("Invalid Asset Code");
        }

        // 2. Frequency Validation - Allowed values ONLY: 1M, 3M, 6M, 12M
        if (string.IsNullOrWhiteSpace(dto.Frequency))
        {
            dto.Errors.Add("Frequency is required");
        }
        else
        {
            var normalizedFreq = dto.Frequency.Trim().ToUpper();
            var validFrequencies = new HashSet<string> { "1M", "3M", "6M", "12M" };

            if (!validFrequencies.Contains(normalizedFreq))
            {
                dto.Errors.Add("Invalid Frequency");
            }
        }

        // 3. Start Date Validation - Must be valid date, Must NOT be default/null
        if (dto.StartDate == null || dto.StartDate == default)
        {
            dto.Errors.Add("Invalid Start Date");
        }

        // Hierarchy validation (Phase 2.5)
        if (!string.IsNullOrWhiteSpace(dto.LocationName))
        {
            if (!hierarchy.LocationNames.Contains(dto.LocationName))
            {
                dto.WillCreateLocation = true;
            }

            if (!string.IsNullOrWhiteSpace(dto.BuildingName))
            {
                if (dto.WillCreateLocation || !hierarchy.BuildingLinks.Contains($"{dto.LocationName}|{dto.BuildingName}"))
                {
                    dto.WillCreateBuilding = true;
                }

                if (!string.IsNullOrWhiteSpace(dto.FloorName))
                {
                    if (dto.WillCreateBuilding || !hierarchy.FloorLinks.Contains($"{dto.LocationName}|{dto.BuildingName}|{dto.FloorName}"))
                    {
                        dto.WillCreateFloor = true;
                    }

                    if (!string.IsNullOrWhiteSpace(dto.RoomName))
                    {
                        if (dto.WillCreateFloor || !hierarchy.RoomLinks.Contains($"{dto.LocationName}|{dto.BuildingName}|{dto.FloorName}|{dto.RoomName}"))
                        {
                            dto.WillCreateRoom = true;
                        }
                    }
                }
            }
        }

        // Optional fields - AssetName, AssetType, AssetTag are optional (do not fail)

        // PHASE 3 - Set IsValid flag based on errors
        dto.IsValid = dto.Errors.Count == 0;
    }
}
