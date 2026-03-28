using System.ComponentModel.DataAnnotations;
using RS1_2024_25.API.Validators;

namespace RS1_2024_25.API.DTOs
{
    public class OrganizerProfileUpdateDto
    {
        [Required(ErrorMessage = "Organizer name is required.")]
        [MinLength(2, ErrorMessage = "Organizer name must be at least 2 characters.")]
        [MaxLength(100, ErrorMessage = "Organizer name must not exceed 100 characters.")]
        [NoHtml]
        public string OrganizerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [PhoneNumber]
        public string PhoneNumber { get; set; } = string.Empty;

        [MaxLength(200, ErrorMessage = "Address must not exceed 200 characters.")]
        [MinLength(2, ErrorMessage = "Address must be at least 2 characters if provided.")]
        [NoHtml]
        public string? Address { get; set; }

        [Required(ErrorMessage = "City is required.")]
        [MinLength(2, ErrorMessage = "City must be at least 2 characters.")]
        [MaxLength(100, ErrorMessage = "City must not exceed 100 characters.")]
        [NoHtml]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Country is required.")]
        [MinLength(2, ErrorMessage = "Country must be at least 2 characters.")]
        [MaxLength(100, ErrorMessage = "Country must not exceed 100 characters.")]
        [NoHtml]
        public string Country { get; set; } = string.Empty;

        public string? ProfilePicture { get; set; } // base64 string, null = don't change
    }
}