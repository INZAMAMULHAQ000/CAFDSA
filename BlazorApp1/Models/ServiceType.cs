namespace BlazorApp1.Models;

public class ServiceType
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty; // e.g. RM
    public string Description { get; set; } = string.Empty; // e.g. Reactive maintenance
}
