using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models.Validation;

/// <summary>
/// Validation attribute to assert that a date value is in the future.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public sealed class FutureDateAttribute : ValidationAttribute
{
    /// <summary>
    /// Validates whether the specified value is a future date.
    /// </summary>
    /// <param name="value">The value to validate.</param>
    /// <param name="validationContext">The context information about the validation operation.</param>
    /// <returns>A validation result.</returns>
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not DateTime date)
        {
            return ValidationResult.Success;
        }

        if (date < DateTime.Now)
        {
            return new ValidationResult(this.ErrorMessage ?? "The due date cannot be in the past.");
        }

        return ValidationResult.Success;
    }
}
