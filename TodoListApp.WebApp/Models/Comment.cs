using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApp.Models;

/// <summary>
/// View model for a comment on a task.
/// </summary>
public class Comment
{
    /// <summary>
    /// Gets or sets the text content of the comment.
    /// </summary>
    [Required(AllowEmptyStrings = false, ErrorMessage = "Comment text is required.")]
    [MaxLength(500, ErrorMessage = "Comment cannot exceed 500 characters.")]
    public string Text { get; set; } = string.Empty;
}
