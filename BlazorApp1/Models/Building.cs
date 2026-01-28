namespace BlazorApp1.Models;

public class Building
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Address { get; set; }
    public string? Country { get; set; }
    public string? PostCode { get; set; }
}
