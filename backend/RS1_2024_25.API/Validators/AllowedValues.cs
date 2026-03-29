using System.ComponentModel.DataAnnotations;

namespace RS1_2024_25.API.Validators;

/// <summary>
/// Validates that a string property contains only one of the explicitly allowed values.
/// Used for domain fields like Status, Gender, etc. where only specific strings are valid.
/// Case-insensitive comparison by default.
/// 
/// Named "AllowedStringValues" to avoid conflict with the built-in
/// System.ComponentModel.DataAnnotations.AllowedValuesAttribute in .NET 8+.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class AllowedStringValuesAttribute : ValidationAttribute
{
    private readonly string[] _allowedValues;
    private readonly bool _ignoreCase;

    public AllowedStringValuesAttribute(params string[] allowedValues)
    {
        _allowedValues = allowedValues;
        _ignoreCase = true;
    }

    public AllowedStringValuesAttribute(bool ignoreCase, params string[] allowedValues)
    {
        _allowedValues = allowedValues;
        _ignoreCase = ignoreCase;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        // Null values are handled by [Required] — if the field is optional, null is OK here
        if (value is null)
            return ValidationResult.Success;

        var stringValue = value.ToString();

        if (string.IsNullOrWhiteSpace(stringValue))
            return ValidationResult.Success;

        var comparison = _ignoreCase
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;

        foreach (var allowed in _allowedValues)
        {
            if (string.Equals(stringValue, allowed, comparison))
                return ValidationResult.Success;
        }

        var fieldName = validationContext.DisplayName;
        var allowedList = string.Join(", ", _allowedValues.Select(v => $"'{v}'"));
        return new ValidationResult(
            $"The field '{fieldName}' has an invalid value '{stringValue}'. Allowed values are: {allowedList}.");
    }
}