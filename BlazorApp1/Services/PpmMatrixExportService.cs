using BlazorApp1.Models;
using ClosedXML.Excel;

namespace BlazorApp1.Services;

/// <summary>
/// Exports Yearly PPM Schedule Matrix to Excel with same structure as UI.
/// Uses ClosedXML for advanced formatting: merged cells, colors, freeze panes.
/// </summary>
public class PpmMatrixExportService
{
    private readonly PpmScheduleMatrixService _matrixService;

    public PpmMatrixExportService(PpmScheduleMatrixService matrixService)
    {
        _matrixService = matrixService;
    }

    /// <summary>
    /// Generate Excel workbook for the yearly PPM schedule matrix.
    /// Returns byte[] ready for file download.
    /// </summary>
    public async Task<byte[]> ExportYearMatrixToExcelAsync(int year)
    {
        // Get matrix data from existing service
        var rows = await _matrixService.GenerateYearMatrixAsync(year);

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("PPM Schedule");

        // Configure worksheet
        SetupWorksheetStructure(worksheet);

        // Create headers
        CreateHeaders(worksheet, rows);

        // Fill data rows
        FillDataRows(worksheet, rows);

        // Apply styling
        ApplyStyling(worksheet);

        // Freeze panes
        worksheet.SheetView.FreezeRows(3);
        worksheet.SheetView.FreezeColumns(3);

        // Return as byte array
        var stream = new MemoryStream();
        workbook.SaveAs(stream);
        var result = stream.ToArray();
        stream.Dispose();
        return result;
    }

    /// <summary>
    /// Setup basic worksheet structure and column widths.
    /// </summary>
    private void SetupWorksheetStructure(IXLWorksheet worksheet)
    {
        // Set column widths
        worksheet.Column(1).Width = 6;   // S.No
        worksheet.Column(2).Width = 25;  // Asset Name
        worksheet.Column(3).Width = 8;   // Frequency

        // Week columns (4-51) - fixed width
        for (int i = 4; i <= 51; i++)
        {
            worksheet.Column(i).Width = 4;
        }
    }

    /// <summary>
    /// Create the 3-level header structure: Quarters → Months → Weeks.
    /// </summary>
    private void CreateHeaders(IXLWorksheet worksheet, List<YearScheduleRowDto> rows)
    {
        // Row 1: Quarters - Merge first 3 columns vertically
        worksheet.Range(1, 1, 3, 1).Merge().Value = "S.No.";
        worksheet.Range(1, 2, 3, 2).Merge().Value = "Asset Name";
        worksheet.Range(1, 3, 3, 3).Merge().Value = "Frequency";

        // Merge quarter cells
        // Get fiscal year start to calculate quarters and months
        DateTime fiscalYearStart = rows.FirstOrDefault()?.FiscalYearStart ?? DateTime.Now;
        string[] months = { "Jan", "Feb", "Mar", "Apr", "May", "Jun",
                           "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };

        // Merge quarter cells based on fiscal year
        for (int q = 0; q < 4; q++)
        {
            int startCol = 4 + (q * 12);
            int endCol = startCol + 11;
            
            // Calculate month range for this quarter
            var startMonth = fiscalYearStart.AddMonths(q * 3).Month;
            var endMonth = fiscalYearStart.AddMonths(q * 3 + 2).Month;
            var monthRange = $"{months[startMonth - 1]}-{months[endMonth - 1]}";
            
            worksheet.Range(1, startCol, 1, endCol).Merge().Value = $"Q{q + 1} ({monthRange})";
        }

        // Row 2: Months - based on fiscal year
        for (int m = 0; m < 12; m++)
        {
            int startCol = 4 + (m * 4);
            var actualMonth = fiscalYearStart.AddMonths(m).Month;
            worksheet.Range(2, startCol, 2, startCol + 3).Merge().Value = months[actualMonth - 1];
        }

        // Row 3: Weeks
        for (int m = 0; m < 12; m++)
        {
            int startCol = 4 + (m * 4);
            for (int w = 1; w <= 4; w++)
            {
                worksheet.Cell(3, startCol + w - 1).Value = $"W{w}";
            }
        }
    }

    /// <summary>
    /// Fill data rows with asset information and week cells.
    /// </summary>
    private void FillDataRows(IXLWorksheet worksheet, List<YearScheduleRowDto> rows)
    {
        int row = 4; // Start after headers

        foreach (var dataRow in rows)
        {
            // Basic columns
            worksheet.Cell(row, 1).Value = row - 3; // S.No
            worksheet.Cell(row, 2).Value = $"{dataRow.AssetCode} - {dataRow.AssetName}";
            worksheet.Cell(row, 3).Value = dataRow.Frequency;

            // Week cells
            for (int i = 0; i < 48; i++)
            {
                var cell = worksheet.Cell(row, 4 + i);
                var weekCell = dataRow.Weeks[i];

                // Apply color based on status
                switch (weekCell.Status.ToLower())
                {
                    case "scheduled":
                        cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#27ae60");
                        break;
                    case "upcoming":
                        cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#f1c40f");
                        break;
                    case "missed":
                        cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#e74c3c");
                        break;
                    // Empty cells remain transparent
                }
            }

            row++;
        }
    }

    /// <summary>
    /// Apply final styling to the worksheet.
    /// </summary>
    private void ApplyStyling(IXLWorksheet worksheet)
    {
        // Center align all cells
        worksheet.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

        // Add borders to all used cells
        var range = worksheet.RangeUsed();
        range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        range.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

        // Bold headers
        worksheet.Range(1, 1, 3, 51).Style.Font.Bold = true;

        // Header background colors - first 3 columns
        worksheet.Range(1, 1, 3, 3).Style.Fill.BackgroundColor = XLColor.FromHtml("#c87f00");
        worksheet.Range(1, 1, 3, 3).Style.Font.FontColor = XLColor.White;

        // Header background colors - week columns
        worksheet.Range(1, 4, 1, 51).Style.Fill.BackgroundColor = XLColor.FromHtml("#f0a500");
        worksheet.Range(2, 4, 2, 51).Style.Fill.BackgroundColor = XLColor.FromHtml("#1a2a4a");
        worksheet.Range(3, 4, 3, 51).Style.Fill.BackgroundColor = XLColor.FromHtml("#243558");

        // Header text colors
        worksheet.Range(1, 4, 1, 51).Style.Font.FontColor = XLColor.FromHtml("#1a1a1a");
        worksheet.Range(2, 4, 2, 51).Style.Font.FontColor = XLColor.White;
        worksheet.Range(3, 4, 3, 51).Style.Font.FontColor = XLColor.FromHtml("#b3c7e0");
    }
}
