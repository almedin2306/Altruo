using System.ComponentModel.DataAnnotations;
using RS1_2024_25.API.Validators;

namespace RS1_2024_25.API.DTOs
{
    public class RegisterVolunteerDto : IValidatableObject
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

        [Required(ErrorMessage = "First name is required.")]
        [MinLength(2, ErrorMessage = "First name must be at least 2 characters.")]
        [MaxLength(50, ErrorMessage = "First name must not exceed 50 characters.")]
        [NoHtml]
        public required string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required.")]
        [MinLength(2, ErrorMessage = "Last name must be at least 2 characters.")]
        [MaxLength(50, ErrorMessage = "Last name must not exceed 50 characters.")]
        [NoHtml]
        public required string LastName { get; set; }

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

        [Required(ErrorMessage = "Date of birth is required.")]
        public required DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        [AllowedStringValues("Muški", "Ženski")]
        public required string Gender { get; set; }

        /// <summary>
        /// Cross-property validation: password strength, date of birth sanity.
        /// </summary>
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // Password strength: at least one uppercase, lowercase, digit, special char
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

            // Date of birth: must be in the past, volunteer must be at least 13 years old
            if (DateOfBirth != default)
            {
                if (DateOfBirth > DateTime.UtcNow)
                    yield return new ValidationResult(
                        "Date of birth cannot be in the future.", new[] { nameof(DateOfBirth) });

                var age = DateTime.UtcNow.Year - DateOfBirth.Year;
                if (DateOfBirth > DateTime.UtcNow.AddYears(-age)) age--;

                if (age < 13)
                    yield return new ValidationResult(
                        "Volunteer must be at least 13 years old.", new[] { nameof(DateOfBirth) });

                if (age > 120)
                    yield return new ValidationResult(
                        "Date of birth is not realistic.", new[] { nameof(DateOfBirth) });
            }
        }
    }
}