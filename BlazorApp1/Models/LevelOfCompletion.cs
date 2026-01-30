using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models;

public class LevelOfCompletion
{
    public int Id { get; set; }


    [Required]
    public string Code { get; set; } = "";


    [Required]
    public string Name { get; set; } = "";
}
