namespace TodoListApp.WebApi.Models.DTO;

/// <summary>
/// Data transfer object for an existing comment, including its metadata.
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
    /// Gets or sets the user identifier of the author.
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the email address of the author.
    /// </summary>
    public string AuthorEmail { get; set; } = string.Empty;
}
