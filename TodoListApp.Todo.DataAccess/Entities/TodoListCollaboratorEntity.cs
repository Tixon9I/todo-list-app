using System.ComponentModel.DataAnnotations;

namespace TodoListApp.Todo.DataAccess.Entities;

/// <summary>
/// Represents a collaborator entity linking a user to a to-do list with a specific role.
/// </summary>
public class TodoListCollaboratorEntity : BaseEntity
{
    /// <summary>
    /// Gets or sets the identifier of the parent to-do list.
    /// </summary>
    public int TodoListId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the collaborating user.
    /// </summary>
    [Required]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the role of the collaborator (e.g., Editor, Viewer).
    /// </summary>
    [Required]
    public string Role { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the parent to-do list navigation property.
    /// </summary>
    public TodoListEntity TodoList { get; set; } = null!;
}
