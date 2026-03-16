using System.ComponentModel.DataAnnotations;
using TodoListApp.WebApi.Models.Validation;

namespace TodoListApp.WebApi.Models.DTO;

/// <summary>
/// Data transfer object for creating or updating a to-do task.
/// </summary>
public class TodoTask
{
    /// <summary>
    /// Gets or sets the title of the task.
    /// </summary>
    [Required(AllowEmptyStrings = false, ErrorMessage = "Task title is required.")]
    [MaxLength(100,  ErrorMessage = "Task title cannot exceed 100 characters.")]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the description of the task.
    /// </summary>
    [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the optional due date for the task.
    /// </summary>
    [FutureDate(ErrorMessage = "No time travel allowed! Due date must be in the future")]
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// Gets or sets the user identifier of the assigned user.
    /// </summary>
    public string? AssignedToUserId { get; set; }
}
