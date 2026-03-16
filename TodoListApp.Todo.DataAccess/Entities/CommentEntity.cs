using System.ComponentModel.DataAnnotations;

namespace TodoListApp.Todo.DataAccess.Entities;

/// <summary>
/// Represents a comment entity associated with a to-do task.
/// </summary>
public class CommentEntity : BaseEntity
{
    /// <summary>
    /// Gets or sets the text content of the comment.
    /// </summary>
    [Required]
    [MaxLength(500)]
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the creation date of the comment.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the parent task.
    /// </summary>
    public int TodoTaskEntityId { get; set; }

    /// <summary>
    /// Gets or sets the parent task navigation property.
    /// </summary>
    public TodoTaskEntity? TodoTask { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the user who created this comment.
    /// </summary>
    [Required]
    public string UserId { get; set; } = string.Empty;
}
