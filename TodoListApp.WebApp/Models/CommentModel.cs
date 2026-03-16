namespace TodoListApp.WebApp.Models;

/// <summary>
/// View model representing an existing comment with metadata.
/// </summary>
public class CommentModel : Comment
{
    /// <summary>
    /// Gets or sets the unique identifier of the comment.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the comment was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the task the comment belongs to.
    /// </summary>
    public int TodoTaskId { get; set; }

    /// <summary>
    /// Gets or sets the email address of the author.
    /// </summary>
    public string AuthorEmail { get; set; } = string.Empty;
}
