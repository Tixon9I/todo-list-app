namespace TodoListApp.WebApp.Models;

/// <summary>
/// View model representing an existing to-do list with its metadata from the WebApi.
/// </summary>
public class TodoListWebApiModel : TodoList
{
    /// <summary>
    /// Gets or sets the unique identifier of the to-do list.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the current user can edit this list.
    /// </summary>
    public bool CanEdit { get; set; }

    /// <summary>
    /// Gets or sets the user identifier of the list owner.
    /// </summary>
    public string OwnerId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the date and time when the to-do list was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
