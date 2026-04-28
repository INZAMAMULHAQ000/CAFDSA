namespace BlazorApp1.Models.DTOs;

/// <summary>
/// Response DTO after creating a Person.
/// </summary>
public class PersonResponseDto
{
    public int PersonId { get; set; }
    
    public string PersonCode { get; set; } = string.Empty;
    
    public string Name { get; set; } = string.Empty;
    
    public List<string> Roles { get; set; } = new List<string>();
    
    public bool HasLogin { get; set; }
}
