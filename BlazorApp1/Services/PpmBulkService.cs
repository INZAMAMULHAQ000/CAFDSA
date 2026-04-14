using BlazorApp1.Models;
using MiniExcelLibs;

namespace BlazorApp1.Services;

public class PpmBulkService
{
    public List<BulkPpmDto> ParsePpmExcel(Stream excelStream)
    {
        var results = new List<BulkPpmDto>();
        try
        {
            var rows = excelStream.Query(useHeaderRow: true).ToList();
            int rowNumber = 2; // Starting from 2 because Header is 1

            foreach (IDictionary<string, object> row in rows)
            {
                // Helper to get value with casing/space flexibility
                string? GetValue(params string[] keys)
                {
                    foreach (var key in keys)
                    {
                        if (row.ContainsKey(key)) return row[key]?.ToString();
                        
                        // Try with spaces removed/added
                        var normalizedKey = key.Replace(" ", "").ToLower();
                        foreach (var existingKey in row.Keys)
                        {
                            if (existingKey.Replace(" ", "").ToLower() == normalizedKey)
                                return row[existingKey]?.ToString();
                        }
                    }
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
                    StartDate = GetValue("StartDate", "Start Date")
                };

                // Basic validation as per Phase-1
                if (string.IsNullOrWhiteSpace(dto.AssetName) && 
                    string.IsNullOrWhiteSpace(dto.AssetCode) && 
                    string.IsNullOrWhiteSpace(dto.Frequency))
                {
                    // Skip empty rows
                    rowNumber++;
                    continue;
                }

                if (string.IsNullOrWhiteSpace(dto.AssetName)) dto.Errors.Add("Asset Name is required.");
                if (string.IsNullOrWhiteSpace(dto.AssetCode)) dto.Errors.Add("Asset Code is required.");
                if (string.IsNullOrWhiteSpace(dto.Frequency)) dto.Errors.Add("Frequency is required.");
                if (string.IsNullOrWhiteSpace(dto.StartDate)) dto.Errors.Add("Start Date is required.");

                results.Add(dto);
                rowNumber++;
            }
        }
        catch (Exception ex)
        {
            // If column missing or other breaking errors
            var errorDto = new BulkPpmDto { RowNumber = 0 };
            errorDto.Errors.Add($"Critical error: {ex.Message}");
            results.Add(errorDto);
        }

        return results;
    }
}
