namespace BlazorApp1.Models;

/// <summary>
/// DTO for updating an existing Variation Work Order (V7.md).
/// All fields are nullable — only provided fields are validated and applied.
/// </summary>
public class VariationWorkOrderUpdateDto
{
    // Quote Block
    public string? QuoteNo { get; set; }
    public DateTime? QuoteDate { get; set; }
    public string? QuoteDescription { get; set; }
    public decimal? QuoteAmount { get; set; }
    public string? QuoteStatus { get; set; }
    public DateTime? ApprovalDate { get; set; }

    // Job Block
    public string? ResourceType { get; set; }
    public string? JobStatus { get; set; }
    public DateTime? JobCompletionDate { get; set; }
    public string? JcrStatus { get; set; }

    // Billing Block
    public string? InvoiceNo { get; set; }
    public string? PaymentStatus { get; set; }

    // Final Status
    public string? Status { get; set; }
}
