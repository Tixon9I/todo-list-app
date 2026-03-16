using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models.DTO;

/// <summary>
/// Data transfer object for creating or updating a to-do list.
/// </summary>
public class TodoList
{
    /// <summary>
    /// Gets or sets the title of the to-do list.
    /// </summary>
    [Required(AllowEmptyStrings = false, ErrorMessage = "Title is required and cannot be empty.")]
    [MaxLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the description of the to-do list.
    /// </summary>
    [MaxLength(200, ErrorMessage = "Description cannot exceed 200 characters.")]
    public string? Description { get; set; }
}
