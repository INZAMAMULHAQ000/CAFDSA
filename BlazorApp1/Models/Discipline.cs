using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models;

public class Discipline
{
    public int Id { get; set; }


    [Required]
    public string Code { get; set; } = "";


    [Required]
    public string Name { get; set; } = ""; // This corresponds to Resource Discipline
}
