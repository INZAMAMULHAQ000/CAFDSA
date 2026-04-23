using BlazorApp1.Data;
using BlazorApp1.Models;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Services;

public class PpmExportService
{
    private readonly IDbContextFactory<CafmDbContext> _dbFactory;
    private readonly PpmService _ppmService;

    public PpmExportService(IDbContextFactory<CafmDbContext> dbFactory, PpmService ppmService)
    {
        _dbFactory = dbFactory;
        _ppmService = ppmService;
    }

    /// <summary>
    /// Export a single asset's PPM schedules with all recurring dates (12-month cycle only)
    /// </summary>
    public async Task<byte[]> ExportAssetPpmScheduleAsync(int assetId, int yearsAhead = 1)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        
        var asset = await context.Assets
            .Include(a => a.Room)
                .ThenInclude(r => r!.Floor)
                    .ThenInclude(f => f!.Building)
                        .ThenInclude(b => b!.Location)
            .FirstOrDefaultAsync(a => a.Id == assetId);

        if (asset == null)
            throw new ArgumentException($"Asset with ID {assetId} not found");

        var plans = await context.PpmPlans
            .Where(p => p.AssetId == assetId && p.IsActive)
            .ToListAsync();

        // Sort in memory after fetching (EF Core can't translate GetFrequencyPriority to SQL)
        plans = plans.OrderByDescending(p => GetFrequencyPriority(p.FrequencyType)).ToList();

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("PPM Schedule");

        // Style the header
        worksheet.Range("A1:C1").Merge().Value = $"PPM Schedule - {asset.AssetName}";
        worksheet.Range("A1:C1").Style.Font.Bold = true;
        worksheet.Range("A1:C1").Style.Font.FontSize = 14;
        worksheet.Range("A1:C1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Range("A1:C1").Style.Fill.BackgroundColor = XLColor.FromHtml("#5B6AF0");
        worksheet.Range("A1:C1").Style.Font.FontColor = XLColor.White;

        worksheet.Cell("A2").Value = "Asset Code:";
        worksheet.Cell("B2").Value = asset.AssetCode;
        worksheet.Cell("A3").Value = "Location:";
        worksheet.Cell("B3").Value = asset.Room?.Floor?.Building?.Location?.Name ?? "N/A";
        worksheet.Cell("A4").Value = "Building:";
        worksheet.Cell("B4").Value = asset.Room?.Floor?.Building?.Name ?? "N/A";

        int currentRow = 6;

        if (plans.Count == 0)
        {
            worksheet.Cell(currentRow, 1).Value = "No active PPM plans found for this asset.";
            worksheet.Cell(currentRow, 1).Style.Font.Italic = true;
        }
        else
        {
            // Track reserved months to prevent overlap
            var reservedMonths = new HashSet<string>();
            
            foreach (var plan in plans)
            {
                currentRow = AddPlanSchedule(worksheet, plan, currentRow, reservedMonths);
                currentRow += 2; // Add spacing between frequencies
            }
        }

        // Auto-fit columns
        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    /// <summary>
    /// Export all assets' PPM schedules in bulk (12-month cycle only)
    /// </summary>
    public async Task<byte[]> ExportBulkPpmScheduleAsync(int yearsAhead = 1)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        
        var assetsWithPlans = await context.PpmPlans
            .Where(p => p.IsActive)
            .Select(p => p.AssetId)
            .Distinct()
            .ToListAsync();

        var assets = await context.Assets
            .Include(a => a.Room)
                .ThenInclude(r => r!.Floor)
                    .ThenInclude(f => f!.Building)
                        .ThenInclude(b => b!.Location)
            .Where(a => assetsWithPlans.Contains(a.Id))
            .OrderBy(a => a.AssetCode)
            .ToListAsync();

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("All PPM Schedules");

        // Create header
        int currentRow = 1;
        var headerCells = new[] { "Asset Code", "Asset Name", "Location", "Building", "Frequency", "Start Date" };
        
        // Calculate max occurrences needed (12 for monthly within 12 months)
        int maxOccurrences = 12;
        
        for (int i = 0; i < headerCells.Length; i++)
        {
            worksheet.Cell(currentRow, i + 1).Value = headerCells[i];
        }

        // Add date columns
        for (int i = 1; i <= maxOccurrences; i++)
        {
            worksheet.Cell(currentRow, headerCells.Length + i).Value = $"Date {i}";
        }

        // Style header row
        var headerRange = worksheet.Range(currentRow, 1, currentRow, headerCells.Length + maxOccurrences);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#5B6AF0");
        headerRange.Style.Font.FontColor = XLColor.White;
        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        currentRow++;

        foreach (var asset in assets)
        {
            var plans = await context.PpmPlans
                .Where(p => p.AssetId == asset.Id && p.IsActive)
                .ToListAsync();

            // Sort in memory after fetching (EF Core can't translate GetFrequencyPriority to SQL)
            plans = plans.OrderByDescending(p => GetFrequencyPriority(p.FrequencyType)).ToList();

            // Track reserved months for this asset to prevent overlap
            var reservedMonths = new HashSet<string>();

            foreach (var plan in plans)
            {
                worksheet.Cell(currentRow, 1).Value = asset.AssetCode;
                worksheet.Cell(currentRow, 2).Value = asset.AssetName;
                worksheet.Cell(currentRow, 3).Value = asset.Room?.Floor?.Building?.Location?.Name ?? "N/A";
                worksheet.Cell(currentRow, 4).Value = asset.Room?.Floor?.Building?.Name ?? "N/A";
                worksheet.Cell(currentRow, 5).Value = plan.FrequencyType;
                worksheet.Cell(currentRow, 6).Value = plan.StartDate.ToString("dd/MM/yyyy");

                // Generate all recurring dates within 12 months only, skipping reserved months
                var dates = GenerateRecurringDatesFor12Months(plan, reservedMonths);
                for (int i = 0; i < dates.Count; i++)
                {
                    worksheet.Cell(currentRow, headerCells.Length + i + 1).Value = dates[i].ToString("dd/MM/yyyy");
                }

                // Color code by frequency
                var rowRange = worksheet.Range(currentRow, 1, currentRow, headerCells.Length + maxOccurrences);
                rowRange.Style.Fill.BackgroundColor = GetFrequencyColor(plan.FrequencyType);

                currentRow++;
            }
        }

        // Auto-fit columns
        worksheet.Columns().AdjustToContents();

        // Add freeze panes
        worksheet.SheetView.FreezeRows(1);
        worksheet.SheetView.FreezeColumns(6);

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private int AddPlanSchedule(IXLWorksheet worksheet, PpmPlan plan, int startRow, HashSet<string> reservedMonths)
    {
        int currentRow = startRow;

        // Frequency header
        worksheet.Cell(currentRow, 1).Value = $"Frequency: {plan.FrequencyType}";
        worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
        worksheet.Cell(currentRow, 1).Style.Font.FontSize = 12;
        worksheet.Range(currentRow, 1, currentRow, 3).Merge();
        worksheet.Range(currentRow, 1, currentRow, 3).Style.Fill.BackgroundColor = GetFrequencyColor(plan.FrequencyType);
        currentRow++;

        // Plan details
        worksheet.Cell(currentRow, 1).Value = "Start Date:";
        worksheet.Cell(currentRow, 2).Value = plan.StartDate.ToString("dd/MM/yyyy");
        currentRow++;

        if (plan.LastRunDate.HasValue)
        {
            worksheet.Cell(currentRow, 1).Value = "Last Run:";
            worksheet.Cell(currentRow, 2).Value = plan.LastRunDate.Value.ToString("dd/MM/yyyy");
            currentRow++;
        }

        currentRow++; // Spacing

        // Schedule table header
        worksheet.Cell(currentRow, 1).Value = "Occurrence #";
        worksheet.Cell(currentRow, 2).Value = "Scheduled Date";
        worksheet.Cell(currentRow, 3).Value = "Day of Week";
        
        var scheduleHeaderRange = worksheet.Range(currentRow, 1, currentRow, 3);
        scheduleHeaderRange.Style.Font.Bold = true;
        scheduleHeaderRange.Style.Fill.BackgroundColor = XLColor.LightGray;
        scheduleHeaderRange.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
        currentRow++;

        // Generate all recurring dates within 12 months only, skipping reserved months
        var dates = GenerateRecurringDatesFor12Months(plan, reservedMonths);
        
        for (int i = 0; i < dates.Count; i++)
        {
            worksheet.Cell(currentRow, 1).Value = i + 1;
            worksheet.Cell(currentRow, 2).Value = dates[i].ToString("dd/MM/yyyy");
            worksheet.Cell(currentRow, 3).Value = dates[i].ToString("dddd");
            
            // Alternate row colors
            if (i % 2 == 0)
            {
                worksheet.Range(currentRow, 1, currentRow, 3).Style.Fill.BackgroundColor = XLColor.FromHtml("#F8F9FA");
            }
            
            currentRow++;
        }

        return currentRow;
    }

    private List<DateTime> GenerateRecurringDatesFor12Months(PpmPlan plan, HashSet<string> reservedMonths)
    {
        var dates = new List<DateTime>();
        var startDate = plan.StartDate;
        var endDate = startDate.AddMonths(12); // Strict 12-month window
        var currentDate = startDate;

        // Calculate max occurrences based on frequency
        int maxOccurrences = plan.FrequencyType switch
        {
            "1M" => 12,   // Monthly: 12 times in a year
            "3M" => 4,    // Quarterly: 4 times in a year
            "6M" => 2,    // Semi-annual: 2 times in a year
            "12M" => 1,   // Annual: 1 time in a year
            _ => 12
        };

        int count = 0;
        while (currentDate < endDate && count < maxOccurrences)
        {
            // ── FREQUENCY HIERARCHY: Skip if month already reserved by higher priority frequency ──
            string monthKey = $"{currentDate.Year}-{currentDate.Month:00}";
            if (!reservedMonths.Contains(monthKey))
            {
                dates.Add(currentDate);
                reservedMonths.Add(monthKey); // Reserve this month
                count++;
            }
            
            currentDate = _ppmService.AdvanceDate(currentDate, plan);
        }

        return dates;
    }

    private List<DateTime> GenerateRecurringDates(PpmPlan plan, int yearsAhead)
    {
        var dates = new List<DateTime>();
        var endDate = plan.EndDate ?? DateTime.Today.AddYears(yearsAhead);
        var currentDate = plan.StartDate;

        // Limit to reasonable number of occurrences
        int maxOccurrences = yearsAhead * 365; // Safety limit
        int count = 0;

        while (currentDate <= endDate && count < maxOccurrences)
        {
            dates.Add(currentDate);
            currentDate = _ppmService.AdvanceDate(currentDate, plan);
            count++;
        }

        return dates;
    }

    private int CalculateMaxOccurrences(int yearsAhead)
    {
        // For 1M frequency, max would be yearsAhead * 12
        // Add buffer for safety
        return yearsAhead * 12 + 12;
    }

    private XLColor GetFrequencyColor(string frequencyType)
    {
        return frequencyType switch
        {
            "1M" => XLColor.FromHtml("#E8EBFE"),   // Light blue
            "3M" => XLColor.FromHtml("#F3EAFF"),   // Light purple
            "6M" => XLColor.FromHtml("#E0F7F0"),   // Light green
            "12M" => XLColor.FromHtml("#FFF4E0"),  // Light orange
            _ => XLColor.White
        };
    }

    /// <summary>
    /// Get frequency priority for hierarchy processing
    /// Higher priority frequencies are processed first to reserve their months
    /// Priority: 12M (highest) > 6M > 3M > 1M (lowest)
    /// </summary>
    private int GetFrequencyPriority(string frequencyType)
    {
        return frequencyType switch
        {
            "12M" => 4,  // Highest priority - annual
            "6M" => 3,   // Semi-annual
            "3M" => 2,   // Quarterly
            "1M" => 1,   // Lowest priority - monthly
            _ => 0
        };
    }
}
