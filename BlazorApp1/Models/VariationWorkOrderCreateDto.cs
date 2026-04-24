namespace BlazorApp1.Models;

public class VariationWorkOrderCreateDto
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
