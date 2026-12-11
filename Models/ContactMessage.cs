using System.ComponentModel.DataAnnotations;

namespace RajuTrainingInstitute.Models;

public class ContactMessage
{
    public int Id { get; set; }
    [Required] public string Name { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Subject { get; set; } = "";
    [Required, StringLength(2000)] public string Message { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
