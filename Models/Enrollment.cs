using System.ComponentModel.DataAnnotations;

namespace RajuTrainingInstitute.Models;

public class Enrollment
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string FullName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, Phone] public string Phone { get; set; } = "";
    [StringLength(100)] public string City { get; set; } = "";
    [Required] public string Qualification { get; set; } = "";
    [Required] public string CourseInterested { get; set; } = "";
    public string TrainingMode { get; set; } = "Online";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
