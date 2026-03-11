using System.ComponentModel.DataAnnotations;
using TodoListApp.WebApi.Models.Enums;
using TodoListApp.WebApi.Models.Validation;

namespace TodoListApp.WebApi.Models.DTO;

public class TodoTask
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "Task title is required.")]
    [MaxLength(100,  ErrorMessage = "Task title cannot exceed 100 characters.")]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string? Description { get; set; }

    [FutureDate(ErrorMessage = "No time travel allowed! Due date must be in the future")]
    public DateTime? DueDate { get; set; }

    public TodoTaskStatus Status { get; set; } = TodoTaskStatus.Active;

    public string? AssignedToUserId { get; set; }
}
