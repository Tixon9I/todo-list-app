using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public sealed class FutureDateAttribute : ValidationAttribute
{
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
