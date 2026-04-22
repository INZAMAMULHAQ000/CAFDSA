using BlazorApp1.Models;
using BlazorApp1.Data;
using Microsoft.EntityFrameworkCore;
using MiniExcelLibs;
using System.Globalization;

namespace BlazorApp1.Services;

public class PpmBulkService
{
    private readonly IDbContextFactory<CafmDbContext> _dbContextFactory;

    private class HierarchyCache
    {
        public HashSet<string> LocationCodes { get; set; } = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, HashSet<string>> BuildingByLocation { get; set; } = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, HashSet<string>> FloorByBuilding { get; set; } = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, HashSet<string>> RoomByFloor { get; set; } = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, HashSet<string>> AssetByRoom { get; set; } = new(StringComparer.OrdinalIgnoreCase);
        // Changed: Track asset+frequency combinations instead of just asset IDs
        public HashSet<string> ExistingPpmAssetFrequencies { get; set; } = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, int> AssetCodeToId { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    }

    public PpmBulkService(IDbContextFactory<CafmDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<List<BulkPpmDto>> ParsePpmExcelAsync(Stream excelStream)
    {
        var results = new List<BulkPpmDto>();

        using var dbContext = _dbContextFactory.CreateDbContext();
        
        // Fetch full hierarchy for fast in-memory validation
        var locations = await dbContext.Locations
            .Include(l => l.Buildings)
                .ThenInclude(b => b.Floors)
                    .ThenInclude(f => f.Rooms)
                        .ThenInclude(r => r.Assets)
            .ToListAsync();

        var cache = new HierarchyCache();
        // Changed: Track asset+frequency combinations to allow multiple frequencies per asset
        var existingPpms = await dbContext.PpmPlans
            .Select(p => new { p.AssetId, p.FrequencyType })
            .ToListAsync();
        cache.ExistingPpmAssetFrequencies = existingPpms
            .Select(p => $"{p.AssetId}_{p.FrequencyType}")
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var l in locations)
        {
            if (string.IsNullOrEmpty(l.LocationCode)) continue;
            cache.LocationCodes.Add(l.LocationCode);
            
            var buildings = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var b in l.Buildings)
            {
                if (string.IsNullOrEmpty(b.BuildingCode)) continue;
                buildings.Add(b.BuildingCode);
                
                var floors = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var f in b.Floors)
                {
                    if (string.IsNullOrEmpty(f.FloorCode)) continue;
                    floors.Add(f.FloorCode);
                    
                    var rooms = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (var r in f.Rooms)
                    {
                        if (string.IsNullOrEmpty(r.RoomCode)) continue;
                        rooms.Add(r.RoomCode);
                        
                        var assets = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                        foreach (var a in r.Assets)
                        {
                            if (string.IsNullOrEmpty(a.AssetCode)) continue;
                            assets.Add(a.AssetCode);
                            cache.AssetCodeToId[a.AssetCode] = a.Id;
                        }
                        cache.AssetByRoom[r.RoomCode] = assets;
                    }
                    cache.RoomByFloor[f.FloorCode] = rooms;
                }
                cache.FloorByBuilding[b.BuildingCode] = floors;
            }
            cache.BuildingByLocation[l.LocationCode] = buildings;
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

            int rowNumber = 2;

            foreach (IDictionary<string, object> row in rows)
            {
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

                string? GetValue(params string[] keys) => GetRawValue(keys)?.ToString()?.Trim();

                DateTime? ParseDate(params string[] keys)
                {
                    var val = GetRawValue(keys);
                    if (val is DateTime dt) return dt;
                    if (val != null)
                    {
                        var str = val.ToString()?.Trim();
                        if (!string.IsNullOrEmpty(str))
                        {
                            // Try explicit formats first (dd-MM-yyyy covers the Excel format in use)
                            string[] formats = {
                                "dd-MM-yyyy", "d-M-yyyy", "dd/MM/yyyy", "d/M/yyyy",
                                "MM-dd-yyyy", "MM/dd/yyyy",
                                "yyyy-MM-dd", "yyyy/MM/dd"
                            };
                            if (DateTime.TryParseExact(str, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime exact))
                                return exact;
                            // Fallback: let the runtime try with invariant culture
                            if (DateTime.TryParse(str, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
                                return parsed;
                        }
                    }
                    return null;
                }

                var dto = new BulkPpmDto
                {
                    RowNumber = rowNumber,
                    AssetName = GetValue("AssetName", "Asset Name"),
                    AssetCode = GetValue("AssetCode", "Asset Code"),
                    AssetType = GetValue("AssetType", "Asset Type"),
                    AssetTag = GetValue("AssetTag", "Asset Tag"),
                    Frequency = GetValue("Frequency"),
                    StartDate = ParseDate("StartDate", "Start Date"),
                    LocationCode = GetValue("LocationCode", "Location Code", "Site Code"),
                    BuildingCode = GetValue("BuildingCode", "Building Code"),
                    FloorCode = GetValue("FloorCode", "Floor Code"),
                    RoomCode = GetValue("RoomCode", "Room Code"),
                    // Also capture names if present for UI
                    LocationName = GetValue("LocationName", "Location", "Site"),
                    BuildingName = GetValue("BuildingName", "Building"),
                    FloorName = GetValue("FloorName", "Floor"),
                    RoomName = GetValue("RoomName", "Room")
                };

                if (string.IsNullOrWhiteSpace(dto.AssetCode) && string.IsNullOrWhiteSpace(dto.AssetName))
                {
                    rowNumber++;
                    continue;
                }

                ValidateRow(dto, cache);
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

    private void ValidateRow(BulkPpmDto dto, HierarchyCache cache)
    {
        // 1. Mandatory Fields
        if (string.IsNullOrWhiteSpace(dto.Frequency)) dto.Errors.Add("Frequency is required");
        if (dto.StartDate == null) dto.Errors.Add("Start Date is required");

        // 2. Frequency Set
        if (!string.IsNullOrWhiteSpace(dto.Frequency))
        {
            var validFreqs = new HashSet<string> { "1M", "3M", "6M", "12M" };
            if (!validFreqs.Contains(dto.Frequency.ToUpper())) dto.Errors.Add($"Invalid Frequency: {dto.Frequency}");
        }

        // 3. Strict Hierarchy Matching (Phase 4 Logic)
        
        // A. Location
        if (string.IsNullOrWhiteSpace(dto.LocationCode))
        {
            dto.Errors.Add("Location Code is required");
        }
        else if (!cache.LocationCodes.Contains(dto.LocationCode))
        {
            dto.Errors.Add($"Location Code '{dto.LocationCode}' not found");
        }
        else
        {
            // B. Building (dependent on Location)
            if (string.IsNullOrWhiteSpace(dto.BuildingCode))
            {
                dto.Errors.Add("Building Code is required");
            }
            else if (!cache.BuildingByLocation.TryGetValue(dto.LocationCode, out var buildings) || !buildings.Contains(dto.BuildingCode))
            {
                dto.Errors.Add($"Building '{dto.BuildingCode}' does not exist in Location '{dto.LocationCode}'");
            }
            else
            {
                // C. Floor (dependent on Building)
                if (string.IsNullOrWhiteSpace(dto.FloorCode))
                {
                    dto.Errors.Add("Floor Code is required");
                }
                else if (!cache.FloorByBuilding.TryGetValue(dto.BuildingCode, out var floors) || !floors.Contains(dto.FloorCode))
                {
                    dto.Errors.Add($"Floor '{dto.FloorCode}' does not exist in Building '{dto.BuildingCode}'");
                }
                else
                {
                    // D. Room (dependent on Floor)
                    if (string.IsNullOrWhiteSpace(dto.RoomCode))
                    {
                        dto.Errors.Add("Room Code is required");
                    }
                    else if (!cache.RoomByFloor.TryGetValue(dto.FloorCode, out var rooms) || !rooms.Contains(dto.RoomCode))
                    {
                        dto.Errors.Add($"Room '{dto.RoomCode}' does not exist in Floor '{dto.FloorCode}'");
                    }
                    else
                    {
                        // E. Asset (dependent on Room)
                        if (string.IsNullOrWhiteSpace(dto.AssetCode))
                        {
                            dto.Errors.Add("Asset Code is required");
                        }
                        else if (!cache.AssetByRoom.TryGetValue(dto.RoomCode, out var assets) || !assets.Contains(dto.AssetCode))
                        {
                            dto.Errors.Add($"Asset '{dto.AssetCode}' does not exist in Room '{dto.RoomCode}'");
                        }
                        else
                        {
                            // Safety Check: Duplicate PPM detection for same asset+frequency
                            if (cache.AssetCodeToId.TryGetValue(dto.AssetCode, out int assetId))
                            {
                                string freqType = dto.Frequency?.ToUpper().Trim() ?? "1M";
                                string key = $"{assetId}_{freqType}";
                                if (cache.ExistingPpmAssetFrequencies.Contains(key))
                                {
                                    dto.Errors.Add($"Asset '{dto.AssetCode}' already has a PPM plan for frequency '{freqType}'");
                                }
                            }
                        }
                    }
                }
            }
        }

        dto.IsValid = dto.Errors.Count == 0;
    }

    public async Task<(int successCount, List<string> errors)> CommitBulkPpmAsync(List<BulkPpmDto> items)
    {
        var validItems = items.Where(i => i.IsValid).ToList();
        if (validItems.Count == 0) return (0, new List<string> { "No valid items to commit." });

        using var dbContext = _dbContextFactory.CreateDbContext();
        using var transaction = await dbContext.Database.BeginTransactionAsync();

        var errors = new List<string>();
        int successCount = 0;

        try
        {
            // Prepare lookups for final ID matching - Safe hierarchy resolution
            var locations = await dbContext.Locations.ToDictionaryAsync(l => l.LocationCode, l => l.Id, StringComparer.OrdinalIgnoreCase);
            var buildings = await dbContext.Buildings.ToDictionaryAsync(b => b.BuildingCode, b => b.Id, StringComparer.OrdinalIgnoreCase);
            var floors = await dbContext.Floors.ToDictionaryAsync(f => f.FloorCode, f => f.Id, StringComparer.OrdinalIgnoreCase);
            var rooms = await dbContext.Rooms.ToDictionaryAsync(r => r.RoomCode, r => r.Id, StringComparer.OrdinalIgnoreCase);
            var assets = await dbContext.Assets.ToDictionaryAsync(a => a.AssetCode, a => a.Id, StringComparer.OrdinalIgnoreCase);
            
            // Safety Check: Avoid creating duplicate PPMs for the same Asset+Frequency combination
            var existingPpms = await dbContext.PpmPlans
                .Select(p => new { p.AssetId, p.FrequencyType })
                .ToListAsync();
            var existingPpmAssetFrequencies = existingPpms
                .Select(p => $"{p.AssetId}_{p.FrequencyType}")
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var item in validItems)
            {
                try
                {
                    // Resolve Hierarchy IDs
                    if (string.IsNullOrEmpty(item.LocationCode) || !locations.TryGetValue(item.LocationCode, out int locId))
                    {
                        errors.Add($"Row {item.RowNumber}: Location Code '{item.LocationCode}' not found.");
                        continue;
                    }
                    if (string.IsNullOrEmpty(item.BuildingCode) || !buildings.TryGetValue(item.BuildingCode, out int bldId))
                    {
                        errors.Add($"Row {item.RowNumber}: Building Code '{item.BuildingCode}' not found.");
                        continue;
                    }
                    if (string.IsNullOrEmpty(item.FloorCode) || !floors.TryGetValue(item.FloorCode, out int floorId))
                    {
                        errors.Add($"Row {item.RowNumber}: Floor Code '{item.FloorCode}' not found.");
                        continue;
                    }
                    if (string.IsNullOrEmpty(item.RoomCode) || !rooms.TryGetValue(item.RoomCode, out int roomId))
                    {
                        errors.Add($"Row {item.RowNumber}: Room Code '{item.RoomCode}' not found.");
                        continue;
                    }
                    if (string.IsNullOrEmpty(item.AssetCode) || !assets.TryGetValue(item.AssetCode, out int assetId))
                    {
                        errors.Add($"Row {item.RowNumber}: Asset Code '{item.AssetCode}' not found.");
                        continue;
                    }

                    // Step 4: Frequency Parsing
                    // Preserve exact format: 1M, 3M, 6M, 12M
                    // 1M = Every 1 month from start date
                    // 3M = Every 3 months from start date
                    // 6M = Every 6 months from start date
                    // 12M = Every 12 months from start date
                    string freqType = item.Frequency?.ToUpper().Trim() ?? "1M";
                    int freqInterval = 1;
                    
                    // freqType already contains the normalized value
                    if (freqType == "3M") freqInterval = 3;
                    else if (freqType == "6M") freqInterval = 6;
                    else if (freqType == "12M") 
                    {
                        // Keep freqType as-is (1M, 3M, 6M, 12M)
                        freqInterval = 12;
                    }
                    else freqType = "1M"; // Default to 1M

                    // Step 5: Next Run Date Calculation
                    // NextRunDate starts from StartDate
                    DateTime startDate = item.StartDate ?? DateTime.Today;
                    DateTime nextRunDate = startDate;
                    
                    int freqMonths = freqInterval;
                    
                    // Maintain frequency interval logic
                    // Ensure NextRunDate is not in the past relative to Today 
                    // unless we want to allow backlog generation
                    while (nextRunDate < DateTime.Today)
                    {
                        nextRunDate = nextRunDate.AddMonths(freqMonths);
                    }

                    // Check for duplicate asset+frequency combination
                    string ppmKey = $"{assetId}_{freqType}";
                    if (existingPpmAssetFrequencies.Contains(ppmKey))
                    {
                        errors.Add($"Row {item.RowNumber}: Asset '{item.AssetCode}' already has a PPM plan for frequency '{freqType}'.");
                        continue;
                    }

                    var plan = new PpmPlan
                    {
                        Title = $"PPM - {item.AssetName ?? item.AssetCode}",
                        AssetId = assetId,
                        LocationId = locId,
                        BuildingId = bldId,
                        FloorId = floorId,
                        RoomId = roomId,
                        StartDate = startDate,
                        FrequencyType = freqType,
                        FrequencyInterval = freqInterval,
                        NextRunDate = nextRunDate,
                        LastRunDate = null,
                        Description = $"Automated Bulk Import - {DateTime.Now:yyyy-MM-dd}",
                        IsActive = true // Correct field name as per instructions? PpmPlan.cs doesn't have IsActive? Let's check.
                    };

                    dbContext.PpmPlans.Add(plan);
                    successCount++;
                    existingPpmAssetFrequencies.Add(ppmKey); // Avoid duplicates in same batch
                }
                catch (Exception ex)
                {
                    errors.Add($"Row {item.RowNumber}: Unexpected error - {ex.Message}");
                }
            }

            if (errors.Count == 0)
            {
                await dbContext.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            else
            {
                await transaction.RollbackAsync();
                return (0, errors);
            }
        }
        catch (Exception ex)
        {
            if (transaction != null) await transaction.RollbackAsync();
            return (0, new List<string> { $"Database commit failed: {ex.Message}" });
        }

        return (successCount, errors);
    }
}
