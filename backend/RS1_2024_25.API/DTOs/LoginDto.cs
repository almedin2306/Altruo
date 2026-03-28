using System.ComponentModel.DataAnnotations;

namespace RS1_2024_25.API.DTOs
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [MaxLength(150, ErrorMessage = "Email must not exceed 150 characters.")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [MaxLength(100, ErrorMessage = "Password must not exceed 100 characters.")]
        public required string Password { get; set; }
    }
}