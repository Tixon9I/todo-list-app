namespace TodoListApp.WebApp.Models;

/// <summary>
/// View model containing parameters for searching and filtering tasks.
/// </summary>
public class TaskSearchParameters : PaginationParameters
{
    /// <summary>
    /// Gets or sets the task title filter.
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Gets or sets the task creation date filter.
    /// </summary>
    public DateTime? CreationDate { get; set; }

    /// <summary>
    /// Gets or sets the task due date filter.
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// Gets or sets the assigned tag name filter.
    /// </summary>
    public string? TagName { get; set; }
}
