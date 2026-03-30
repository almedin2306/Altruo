using System.ComponentModel.DataAnnotations;
using RS1_2024_25.API.Validators;

namespace RS1_2024_25.API.DTOs.Events;

public class UpdateEventDto : IValidatableObject
{
    [Required(ErrorMessage = "Event name is required.")]
    [MinLength(2, ErrorMessage = "Event name must be at least 2 characters.")]
    [MaxLength(100, ErrorMessage = "Event name must not exceed 100 characters.")]
    [NoHtml]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Description must not exceed 500 characters.")]
    [NoHtml]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Location is required.")]
    [MinLength(2, ErrorMessage = "Location must be at least 2 characters.")]
    [MaxLength(100, ErrorMessage = "Location must not exceed 100 characters.")]
    [NoHtml]
    public string Location { get; set; } = string.Empty;

    [Range(-90, 90, ErrorMessage = "Latitude must be between -90 and 90.")]
    public double? Latitude { get; set; }

    [Range(-180, 180, ErrorMessage = "Longitude must be between -180 and 180.")]
    public double? Longitude { get; set; }

    [Required(ErrorMessage = "Start date is required.")]
    public DateTime StartDate { get; set; }

    [Required(ErrorMessage = "End date is required.")]
    public DateTime EndDate { get; set; }

    [Required(ErrorMessage = "Category is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "CategoryId must be a positive number.")]
    public int CategoryId { get; set; }

    [AllowedStringValues(DomainConstants.EventStatus.Active, DomainConstants.EventStatus.Completed, DomainConstants.EventStatus.Cancelled)]
    [MaxLength(20)]
    public string? Status { get; set; }

    public string? Image { get; set; }

    /// <summary>
    /// Cross-property validation: EndDate must be after StartDate,
    /// and coordinates must come in pairs.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndDate <= StartDate)
        {
            yield return new ValidationResult(
                "End date must be after start date.",
                new[] { nameof(EndDate) });
        }

        // Both or neither coordinate
        if (Latitude.HasValue != Longitude.HasValue)
        {
            yield return new ValidationResult(
                "Both latitude and longitude must be provided together, or neither.",
                new[] { nameof(Latitude), nameof(Longitude) });
        }
    }
}