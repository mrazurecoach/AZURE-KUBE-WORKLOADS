using System.ComponentModel.DataAnnotations;

namespace RajuTrainingInstitute.Models;

public class Course
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Title { get; set; } = "";
    [Required, StringLength(60)] public string Category { get; set; } = "";
    [Required] public string Duration { get; set; } = "";
    [Range(0, 1000000)] public decimal Fee { get; set; }
    [Required] public string Mode { get; set; } = "";
    [StringLength(1000)] public string Description { get; set; } = "";
}
