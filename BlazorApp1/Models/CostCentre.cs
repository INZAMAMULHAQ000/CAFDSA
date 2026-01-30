namespace BlazorApp1.Models;

public class CostCentre
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
}
