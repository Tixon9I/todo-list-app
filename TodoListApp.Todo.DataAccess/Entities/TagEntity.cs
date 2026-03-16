using System.ComponentModel.DataAnnotations;

namespace TodoListApp.Todo.DataAccess.Entities;

/// <summary>
/// Represents a tag entity that can be associated with multiple tasks.
/// </summary>
public class TagEntity : BaseEntity
{
    /// <summary>
    /// Gets or sets the name of the tag.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the identifier of the user who created this tag.
    /// </summary>
    [Required]
    public string CreatorId { get; set; } = string.Empty;

    /// <summary>
    /// Gets the collection of tasks associated with this tag.
    /// </summary>
    public ICollection<TodoTaskEntity> Tasks { get; private set; } = new List<TodoTaskEntity>();
}
