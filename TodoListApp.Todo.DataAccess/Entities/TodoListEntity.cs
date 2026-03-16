using System.ComponentModel.DataAnnotations;

namespace TodoListApp.Todo.DataAccess.Entities;

/// <summary>
/// Represents a to-do list entity in the data store.
/// </summary>
public class TodoListEntity : BaseEntity
{
    /// <summary>
    /// Gets or sets the title of the to-do list.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the description of the to-do list.
    /// </summary>
    [MaxLength(200)]
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the creation date of the to-do list.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the user who owns this to-do list.
    /// </summary>
    [Required]
    public string OwnerId { get; set; } = string.Empty;

    /// <summary>
    /// Gets the collection of tasks in this to-do list.
    /// </summary>
    public ICollection<TodoTaskEntity> TodoTasks { get; private set; } = new List<TodoTaskEntity>();

    /// <summary>
    /// Gets the collection of collaborators with access to this to-do list.
    /// </summary>
    public ICollection<TodoListCollaboratorEntity> Collaborators { get; private set; } = new List<TodoListCollaboratorEntity>();
}
