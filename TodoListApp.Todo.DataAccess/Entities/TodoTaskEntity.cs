using System.ComponentModel.DataAnnotations;
using TaskStatus = TodoListApp.Todo.DataAccess.Enums.TaskStatus;

namespace TodoListApp.Todo.DataAccess.Entities;

/// <summary>
/// Represents a to-do task entity in the data store.
/// </summary>
public class TodoTaskEntity : BaseEntity
{
    /// <summary>
    /// Gets or sets the title of the task.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the description of the task.
    /// </summary>
    [MaxLength(500)]
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the due date of the task.
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// Gets or sets the creation date of the task.
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// Gets or sets the current status of the task.
    /// </summary>
    public TaskStatus Status { get; set; } = TaskStatus.Active;

    /// <summary>
    /// Gets or sets the identifier of the user assigned to this task.
    /// </summary>
    public string? AssignedToUserId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the parent to-do list.
    /// </summary>
    public int TodoListId { get; set; }

    /// <summary>
    /// Gets or sets the parent to-do list navigation property.
    /// </summary>
    public TodoListEntity TodoList { get; set; } = null!;

    /// <summary>
    /// Gets the collection of tags associated with this task.
    /// </summary>
    public ICollection<TagEntity> Tags { get; private set; } = new List<TagEntity>();

    /// <summary>
    /// Gets the collection of comments on this task.
    /// </summary>
    public ICollection<CommentEntity> Comments { get; private set; } = new List<CommentEntity>();
}
