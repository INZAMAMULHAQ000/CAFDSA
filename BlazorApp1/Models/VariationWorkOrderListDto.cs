namespace BlazorApp1.Models;

public class VariationWorkOrderListDto
{
    public int Id { get; set; }
    public string TaskNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal? QuoteAmount { get; set; }
    public string? QuoteStatus { get; set; }
    public string? JobStatus { get; set; }
    public string? PaymentStatus { get; set; }
    public DateTime? CreatedDate { get; set; }
}

