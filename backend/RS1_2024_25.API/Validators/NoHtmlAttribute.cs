using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace RS1_2024_25.API.Validators;

/// <summary>
/// Rejects strings that contain HTML tags or script injection attempts.
/// Light-weight XSS guard for text input fields.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class NoHtmlAttribute : ValidationAttribute
{
    private static readonly Regex HtmlPattern = new(
        @"<\s*/?[a-zA-Z][^>]*>",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
            return ValidationResult.Success;

        var text = value.ToString();
        if (string.IsNullOrWhiteSpace(text))
            return ValidationResult.Success;

        if (HtmlPattern.IsMatch(text))
        {
            return new ValidationResult(
                $"The field '{validationContext.DisplayName}' must not contain HTML tags.");
        }

        return ValidationResult.Success;
    }
}