using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
 public class RegistrationModel
 {
 [Required(ErrorMessage = "Name is required")]
 public string? Name { get; set; }

 [Required(ErrorMessage = "Email is required")]
 [EmailAddress(ErrorMessage = "Enter a valid email address")]
 public string? Email { get; set; }

 public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
 }
}
