using System.ComponentModel.DataAnnotations;
using RS1_2024_25.API.Validators;

namespace RS1_2024_25.API.DTOs
{
    public class RegisterOrganizerDto : IValidatableObject
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [MaxLength(150, ErrorMessage = "Email must not exceed 150 characters.")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters.")]
        [MaxLength(100, ErrorMessage = "Password must not exceed 100 characters.")]
        public required string Password { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [PhoneNumber]
        public required string PhoneNumber { get; set; }

        public string? ProfilePicture { get; set; }

        [Required(ErrorMessage = "Organizer name is required.")]
        [MinLength(2, ErrorMessage = "Organizer name must be at least 2 characters.")]
        [MaxLength(100, ErrorMessage = "Organizer name must not exceed 100 characters.")]
        [NoHtml]
        public required string OrganizerName { get; set; }

        [MaxLength(200, ErrorMessage = "Address must not exceed 200 characters.")]
        [MinLength(2, ErrorMessage = "Address must be at least 2 characters if provided.")]
        [NoHtml]
        public string? Address { get; set; }

        [Required(ErrorMessage = "City is required.")]
        [MinLength(2, ErrorMessage = "City must be at least 2 characters.")]
        [MaxLength(100, ErrorMessage = "City must not exceed 100 characters.")]
        [NoHtml]
        public required string City { get; set; }

        [Required(ErrorMessage = "Country is required.")]
        [MinLength(2, ErrorMessage = "Country must be at least 2 characters.")]
        [MaxLength(100, ErrorMessage = "Country must not exceed 100 characters.")]
        [NoHtml]
        public required string Country { get; set; }

        /// <summary>
        /// Cross-property validation: password strength rules.
        /// </summary>
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!string.IsNullOrEmpty(Password))
            {
                if (!System.Text.RegularExpressions.Regex.IsMatch(Password, @"[A-Z]"))
                    yield return new ValidationResult(
                        "Password must contain at least one uppercase letter.", new[] { nameof(Password) });

                if (!System.Text.RegularExpressions.Regex.IsMatch(Password, @"[a-z]"))
                    yield return new ValidationResult(
                        "Password must contain at least one lowercase letter.", new[] { nameof(Password) });

                if (!System.Text.RegularExpressions.Regex.IsMatch(Password, @"\d"))
                    yield return new ValidationResult(
                        "Password must contain at least one digit.", new[] { nameof(Password) });

                if (!System.Text.RegularExpressions.Regex.IsMatch(Password, @"[!@#$%^&*(),.?""':{}|<>]"))
                    yield return new ValidationResult(
                        "Password must contain at least one special character.", new[] { nameof(Password) });
            }
        }
    }
}