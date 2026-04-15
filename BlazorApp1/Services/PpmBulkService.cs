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
            if (rows.Count == 0 || !(rows[0] is IDictionary<string, object> firstRow))
            {
                var errorDto = new BulkPpmDto { RowNumber = 0 };
                errorDto.Errors.Add("The Excel file seems to be empty or missing headers.");
                results.Add(errorDto);
                return results;
            }

            // Validate mandatory headers
            var headers = ((IDictionary<string, object>)rows[0]).Keys.Select(k => k.Replace(" ", "").ToLower()).ToList();
            
            // Minimal check: we need at least Asset Code and Frequency to identify what we are importing
            if (!headers.Contains("assetcode") && !headers.Contains("asset code"))
                throw new Exception("Missing mandatory column: 'Asset Code'");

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
                    StartDate = ParseDate("StartDate", "Start Date")
                };

                // Basic validation as per Phase-1
                if (string.IsNullOrWhiteSpace(dto.AssetName) && 
                    string.IsNullOrWhiteSpace(dto.AssetCode) && 
                    string.IsNullOrWhiteSpace(dto.Frequency))
                {
                    rowNumber++;
                    continue;
                }

                if (string.IsNullOrWhiteSpace(dto.AssetName)) dto.Errors.Add("Asset Name is required.");
                if (string.IsNullOrWhiteSpace(dto.AssetCode)) dto.Errors.Add("Asset Code is required.");
                if (string.IsNullOrWhiteSpace(dto.Frequency)) dto.Errors.Add("Frequency is required.");
                if (dto.StartDate == null) dto.Errors.Add("Start Date is missing or invalid.");

                results.Add(dto);
                rowNumber++;
            }
        }
        catch (Exception ex)
        {
            var errorDto = new BulkPpmDto { RowNumber = 0 };
            errorDto.Errors.Add(ex.Message);
            results.Clear(); // Only return the error if it's a structural issue
            results.Add(errorDto);
        }

        return results;
    }
}
