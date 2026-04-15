using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models;

public class BulkPpmDto
{
    // Data fields
    public string? AssetName { get; set; }
    public string? AssetCode { get; set; }
    public string? AssetType { get; set; }
    public string? AssetTag { get; set; }
    public string? Frequency { get; set; }
    public DateTime? StartDate { get; set; }
    public int RowNumber { get; set; }

    // Validation fields
    public List<string> Errors { get; set; } = new();
    public bool IsValid { get; set; } = true;

    // Computed properties
    public bool HasErrors => !IsValid;
    public string ValidationStatus => IsValid ? "Ready to Import" : "Error";
}
