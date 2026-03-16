using TodoListApp.WebApp.Models;
using Comment = TodoListApp.WebApp.Models.Comment;
using PaginationParameters = TodoListApp.WebApp.Models.PaginationParameters;
using TagModel = TodoListApp.WebApp.Models.TagModel;
using TaskSearchParameters = TodoListApp.WebApp.Models.TaskSearchParameters;
using TodoTask = TodoListApp.WebApp.Models.TodoTask;

namespace TodoListApp.WebApp.Services;

/// <summary>
/// Interface for WebApp to-do task service that communicates with the WebApi.
/// </summary>
public interface ITodoTaskWebApiService
{
    /// <summary>
    /// Gets paginated tasks for a specific to-do list from the WebApi.
    /// </summary>
    /// <param name="todoListId">The to-do list identifier.</param>
    /// <param name="parameters">Pagination parameters.</param>
    /// <returns>A collection of task view models.</returns>
    Task<IEnumerable<TodoTaskWebApiModel>> GetTasksByTodoListIdAsync(int todoListId, PaginationParameters parameters);

    /// <summary>
    /// Gets a task by its identifier from the WebApi.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <returns>The task view model, or null if not found.</returns>
    Task<TodoTaskWebApiModel?> GetTaskByIdAsync(int id);

    /// <summary>
    /// Creates a new task in an existing to-do list via the WebApi.
    /// </summary>
    /// <param name="todoListId">The to-do list identifier.</param>
    /// <param name="task">The task data.</param>
    /// <returns>The created task view model.</returns>
    Task<TodoTaskWebApiModel> CreateTaskAsync(int todoListId, TodoTask task);

    /// <summary>
    /// Updates an existing task via the WebApi.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="task">The updated task data.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpdateTaskAsync(int id, TodoTask task);

    /// <summary>
    /// Deletes a task via the WebApi.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task DeleteTaskAsync(int id);

    /// <summary>
    /// Gets paginated tasks assigned to the current user with optional filtering/sorting.
    /// </summary>
    /// <param name="parameters">Pagination parameters.</param>
    /// <param name="statusFilter">Optional status filter.</param>
    /// <param name="sortBy">Optional sort option.</param>
    /// <returns>A collection of assigned task view models.</returns>
    Task<IEnumerable<TodoTaskWebApiModel>> GetAssignedTasksAsync(PaginationParameters parameters, TodoTaskStatus? statusFilter = null, TaskSortOption? sortBy = null);

    /// <summary>
    /// Changes the status of a task via the WebApi.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="newStatus">The new status.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task ChangeTaskStatusAsync(int id, TodoTaskStatus newStatus);

    /// <summary>
    /// Adds a tag to a task via the WebApi.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="tagName">The tag name.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task AddTagToTaskAsync(int taskId, string tagName);

    /// <summary>
    /// Removes a tag from a task via the WebApi.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="tagId">The tag identifier.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task RemoveTagFromTaskAsync(int taskId, int tagId);

    /// <summary>
    /// Adds a comment to a task via the WebApi.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="commentDto">The comment data.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task AddCommentToTaskAsync(int taskId, Comment commentDto);

    /// <summary>
    /// Updates an existing comment on a task via the WebApi.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="commentId">The comment identifier.</param>
    /// <param name="commentDto">The updated comment data.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpdateCommentAsync(int taskId, int commentId, Comment commentDto);

    /// <summary>
    /// Deletes a comment from a task via the WebApi.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="commentId">The comment identifier.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task DeleteCommentAsync(int taskId, int commentId);

    /// <summary>
    /// Searches for tasks matching specified criteria via the WebApi.
    /// </summary>
    /// <param name="parameters">The search criteria.</param>
    /// <returns>A collection of matching task view models.</returns>
    Task<IEnumerable<TodoTaskWebApiModel>> SearchTasksAsync(TaskSearchParameters parameters);

    /// <summary>
    /// Gets all tags for the current user from the WebApi.
    /// </summary>
    /// <returns>A collection of tag view models.</returns>
    Task<IEnumerable<TagModel>> GetAllTagsAsync();
}
