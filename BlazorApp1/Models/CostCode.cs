namespace BlazorApp1.Models;

public class CostCode
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Mandatory { get; set; } = "No";
    public string ShortDescription { get; set; } = string.Empty;
    public string GroupingCode { get; set; } = string.Empty;
}
