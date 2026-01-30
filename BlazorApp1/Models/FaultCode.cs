using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models;

public class FaultCode
{
    public int Id { get; set; }

    [Required]
    public string Code { get; set; } = "";

    [Required]
    public string Description { get; set; } = "";
}
