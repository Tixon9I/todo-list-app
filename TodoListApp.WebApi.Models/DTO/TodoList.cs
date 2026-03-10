using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models.DTO;

public class TodoList
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "Title is required and cannot be empty.")]
    [MaxLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
    public string Title { get; set; } = string.Empty;

    [MaxLength(200, ErrorMessage = "Description cannot exceed 200 characters.")]
    public string? Description { get; set; }
}
