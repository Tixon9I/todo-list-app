using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models.DTO;

/// <summary>
/// Data transfer object for creating or updating a comment.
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
