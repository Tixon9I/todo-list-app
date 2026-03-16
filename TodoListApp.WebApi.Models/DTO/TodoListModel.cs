namespace TodoListApp.WebApi.Models.DTO;

/// <summary>
/// Data transfer object for an existing to-do list, including its metadata.
/// </summary>
public class TodoListModel : TodoList
{
    /// <summary>
    /// Gets or sets the unique identifier of the to-do list.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the current user can edit the list.
    /// </summary>
    public bool CanEdit { get; set; }

    /// <summary>
    /// Gets or sets the user identifier of the list owner.
    /// </summary>
    public string OwnerId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the date and time when the list was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
