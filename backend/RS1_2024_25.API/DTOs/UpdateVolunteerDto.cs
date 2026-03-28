using System.ComponentModel.DataAnnotations;
using RS1_2024_25.API.Validators;

namespace RS1_2024_25.API.DTOs
{
    /// <summary>
    /// Partial update DTO for volunteer self-update. All fields are optional —
    /// only provided fields get updated. But when a value IS provided, it must be valid.
    /// </summary>
    public class UpdateVolunteerDto
    {
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [MaxLength(150, ErrorMessage = "Email must not exceed 150 characters.")]
        public string? Email { get; set; }

        [MinLength(2, ErrorMessage = "First name must be at least 2 characters.")]
        [MaxLength(50, ErrorMessage = "First name must not exceed 50 characters.")]
        [NoHtml]
        public string? FirstName { get; set; }

        [MinLength(2, ErrorMessage = "Last name must be at least 2 characters.")]
        [MaxLength(50, ErrorMessage = "Last name must not exceed 50 characters.")]
        [NoHtml]
        public string? LastName { get; set; }

        [PhoneNumber]
        public string? PhoneNumber { get; set; }

        [MinLength(2, ErrorMessage = "City must be at least 2 characters.")]
        [MaxLength(100, ErrorMessage = "City must not exceed 100 characters.")]
        [NoHtml]
        public string? City { get; set; }

        [MinLength(2, ErrorMessage = "Country must be at least 2 characters.")]
        [MaxLength(100, ErrorMessage = "Country must not exceed 100 characters.")]
        [NoHtml]
        public string? Country { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [AllowedStringValues("Muški", "Ženski")]
        public string? Gender { get; set; }

        public string? ProfilePicture { get; set; }
    }
}