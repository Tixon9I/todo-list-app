namespace TodoListApp.WebApp.Models;

/// <summary>
/// Specifies the sorting options for tasks.
/// </summary>
public enum TaskSortOption
{
    /// <summary>
    /// Default sorting option.
    /// </summary>
    Default = 0,

    /// <summary>
    /// Sort by task title.
    /// </summary>
    Title = 1,

    /// <summary>
    /// Sort by task due date.
    /// </summary>
    DueDate = 2,

    /// <summary>
    /// Sort by task creation date.
    /// </summary>
    CreatedDate = 3,
}
