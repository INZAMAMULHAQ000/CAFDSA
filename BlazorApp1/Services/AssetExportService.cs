using Microsoft.EntityFrameworkCore;
using BlazorApp1.Data;
using BlazorApp1.Models;
using MiniExcelLibs;

namespace BlazorApp1.Services;

public class AssetExportService
{
    private readonly IDbContextFactory<CafmDbContext> _contextFactory;

    public AssetExportService(IDbContextFactory<CafmDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<AssetExportDto>> GetAllAssetsWithHierarchyAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var assets = await context.Assets
            .Include(a => a.Room)
                .ThenInclude(r => r!.Floor)
                    .ThenInclude(f => f!.Building)
                        .ThenInclude(b => b!.Location)
            .OrderBy(a => a.AssetCode)
            .ToListAsync();

        return assets.Select(a => new AssetExportDto
        {
            AssetName = a.AssetName,
            AssetCode = a.AssetCode,
            LocationCode = a.Room?.Floor?.Building?.Location?.LocationCode ?? string.Empty,
            BuildingCode = a.Room?.Floor?.Building?.BuildingCode ?? string.Empty,
            FloorCode = a.Room?.Floor?.FloorCode ?? string.Empty,
            RoomCode = a.Room?.RoomCode ?? string.Empty
        }).ToList();
    }

    public async Task<byte[]> ExportToExcelAsync(List<AssetExportDto> assets)
    {
        using var memoryStream = new MemoryStream();
        memoryStream.SaveAs(assets);
        return memoryStream.ToArray();
    }
}