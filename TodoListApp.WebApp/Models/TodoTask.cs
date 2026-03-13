using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.Models;

public class TodoTask : IValidatableObject
{
    [Required(ErrorMessage = "Task title is required.")]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required]
    public DateTime DueDate { get; set; }

    public TodoTaskStatus Status { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (this.DueDate.Date <= DateTime.Today)
        {
            yield return new ValidationResult(
                "The due date cannot be in the past.",
                new[] { nameof(this.DueDate) });
        }
    }
}
