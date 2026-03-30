using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace RS1_2024_25.API.Validators;

/// <summary>
/// Validates phone number format: optional +, then digits and spaces, 9-16 characters total.
/// Matches the existing regex from RegisterOrganizer but as a reusable attribute.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class PhoneNumberAttribute : ValidationAttribute
{
    private static readonly Regex PhoneRegex = new(
        @"^\+?\d[\d\s]{7,14}\d$",
        RegexOptions.Compiled);

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
            return ValidationResult.Success; // Null handled by [Required]

        var phone = value.ToString()?.Trim();

        if (string.IsNullOrWhiteSpace(phone))
            return ValidationResult.Success;

        if (!PhoneRegex.IsMatch(phone))
        {
            return new ValidationResult(
                $"The field '{validationContext.DisplayName}' has an invalid phone number format. " +
                "Expected: optional +, followed by digits and spaces, 9-16 characters total (e.g. '+38761234567').");
        }

        return ValidationResult.Success;
    }
}