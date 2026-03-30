using System.ComponentModel.DataAnnotations;
using RS1_2024_25.API.Validators;

namespace RS1_2024_25.API.DTOs
{
    public class OrganizerUpdateDto
    {
        [Required(ErrorMessage = "Organizer name is required.")]
        [MinLength(2, ErrorMessage = "Organizer name must be at least 2 characters.")]
        [MaxLength(100, ErrorMessage = "Organizer name must not exceed 100 characters.")]
        [NoHtml]
        public string OrganizerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required.")]
        [MinLength(2, ErrorMessage = "City must be at least 2 characters.")]
        [MaxLength(100, ErrorMessage = "City must not exceed 100 characters.")]
        [NoHtml]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [PhoneNumber]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Status is required.")]
        [AllowedStringValues(DomainConstants.OrganizerStatus.Pending, DomainConstants.OrganizerStatus.Approved, DomainConstants.OrganizerStatus.Rejected)]
        public string Status { get; set; } = string.Empty;
    }
}