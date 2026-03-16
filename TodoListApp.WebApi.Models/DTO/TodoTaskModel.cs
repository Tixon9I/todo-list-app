using TodoListApp.WebApi.Models.Enums;

namespace TodoListApp.WebApi.Models.DTO;

/// <summary>
/// Data transfer object representing an existing to-do task with its metadata.
/// </summary>
public class TodoTaskModel : TodoTask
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
    /// Gets or sets the date and time when the task was created.
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// Gets or sets the current status of the task.
    /// </summary>
    public TodoTaskStatus Status { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the current user can edit this task.
    /// </summary>
    public bool CanEdit { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the parent to-do list.
    /// </summary>
    public int TodoListId { get; set; }

    /// <summary>
    /// Gets or sets the collection of tags associated with this task.
    /// </summary>
    public IEnumerable<TagModel> Tags { get; set; } = null!;

    /// <summary>
    /// Gets or sets the collection of comments on this task.
    /// </summary>
    public IEnumerable<CommentModel> Comments { get; set; } = null!;
}
