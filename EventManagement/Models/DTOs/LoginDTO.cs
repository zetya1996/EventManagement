using EventManagement.Validators;
using System.ComponentModel.DataAnnotations;

namespace EventManagement.Models.DTOs
{
    public class LoginDTO
    {
        [Required]
        [EmailAddress(ErrorMessage = "Invalid email")]
        public required string Email { get; set; }
        [Required]
        [PasswordValidator]
        public required string Password { get; set; }
    }
}
