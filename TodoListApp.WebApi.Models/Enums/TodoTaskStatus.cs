namespace TodoListApp.WebApi.Models.Enums;

/// <summary>
/// Status of a to-do task.
/// </summary>
public enum TodoTaskStatus
{
    /// <summary>
    /// Task is currently active and pending completion.
    /// </summary>
    Active = 0,

    /// <summary>
    /// Task has been completed.
    /// </summary>
    Completed = 1,

    /// <summary>
    /// Task has been cancelled.
    /// </summary>
    Cancelled = 2,
}
