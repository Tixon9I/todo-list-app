namespace TodoListApp.WebApp.Models;

/// <summary>
/// View model representing an existing task with its metadata from the WebApi.
/// </summary>
public class TodoTaskWebApiModel : TodoTask
{
    /// <summary>
    /// Gets or sets the unique identifier of the task.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the title of the parent to-do list.
    /// </summary>
    public string TodoListTitle { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the identifier of the parent to-do list.
    /// </summary>
    public int TodoListId { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the task was created.
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the current user can edit this task.
    /// </summary>
    public bool CanEdit { get; set; }

    /// <summary>
    /// Gets the collection of comments on this task.
    /// </summary>
    public ICollection<CommentModel> Comments { get; set; } = new List<CommentModel>();

    /// <summary>
    /// Gets the collection of tags associated with this task.
    /// </summary>
    public ICollection<TagModel> Tags { get; set; } = new List<TagModel>();
}
