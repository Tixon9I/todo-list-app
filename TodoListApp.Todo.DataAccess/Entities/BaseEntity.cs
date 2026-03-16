namespace TodoListApp.Todo.DataAccess.Entities;

/// <summary>
/// Base entity class with a common identifier property.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Gets or sets the unique identifier.
    /// </summary>
    public int Id { get; set; }
}
