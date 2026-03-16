using TodoListApp.Todo.DataAccess.Enums;
using TodoListApp.Todo.DataAccess.Filters;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.Interfaces;

/// <summary>
/// Service interface for to-do task database operations.
/// </summary>
public interface ITodoTaskDatabaseService
{
    /// <summary>
    /// Adds a new task to the specified to-do list.
    /// </summary>
    /// <param name="todoListId">The to-do list identifier.</param>
    /// <param name="taskDto">The task data.</param>
    /// <param name="currentUserId">The current user identifier.</param>
    /// <returns>The created task model.</returns>
    Task<TodoTaskModel> AddAsync(int todoListId, TodoTask taskDto, string currentUserId);

    /// <summary>
    /// Gets all tasks for a to-do list with pagination.
    /// </summary>
    /// <param name="todoListId">The to-do list identifier.</param>
    /// <param name="parameters">Pagination parameters.</param>
    /// <param name="currentUserId">The current user identifier.</param>
    /// <returns>A collection of task models.</returns>
    Task<IEnumerable<TodoTaskModel>> GetAllByListIdAsync(int todoListId, PaginationParameters parameters, string currentUserId);

    /// <summary>
    /// Gets a task by its identifier.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="currentUserId">The current user identifier.</param>
    /// <returns>The task model, or null if not found.</returns>
    Task<TodoTaskModel?> GetByIdAsync(int id, string currentUserId);

    /// <summary>
    /// Deletes a task by its identifier.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="currentUserId">The current user identifier.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task DeleteAsync(int id, string currentUserId);

    /// <summary>
    /// Updates a task with new data.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="taskDto">The updated task data.</param>
    /// <param name="currentUserId">The current user identifier.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpdateAsync(int id, TodoTask taskDto, string currentUserId);

    /// <summary>
    /// Changes the status of a task.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="newStatus">The new status.</param>
    /// <param name="currentUserId">The current user identifier.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task ChangeStatusAsync(int id, Todo.DataAccess.Enums.TaskStatus newStatus, string currentUserId);

    /// <summary>
    /// Gets tasks assigned to a user with optional filtering and sorting.
    /// </summary>
    /// <param name="userId">The user identifier.</param>
    /// <param name="parameters">Pagination parameters.</param>
    /// <param name="statusFilter">Optional status filter.</param>
    /// <param name="sortBy">Optional sort option.</param>
    /// <returns>A collection of task models.</returns>
    Task<IEnumerable<TodoTaskModel>> GetAssignedTasksAsync(
        string userId,
        PaginationParameters parameters,
        Todo.DataAccess.Enums.TaskStatus? statusFilter = null,
        TaskSortOption? sortBy = null);

    /// <summary>
    /// Searches tasks based on search criteria.
    /// </summary>
    /// <param name="userId">The user identifier.</param>
    /// <param name="parameters">The search parameters.</param>
    /// <returns>A collection of matching task models.</returns>
    Task<IEnumerable<TodoTaskModel>> SearchTasksAsync(
        string userId,
        TaskSearchParameters parameters);

    /// <summary>
    /// Adds a tag to a task.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="tagName">The tag name.</param>
    /// <param name="currentUserId">The current user identifier.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task AddTagToTaskAsync(int taskId, string tagName, string currentUserId);

    /// <summary>
    /// Removes a tag from a task.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="tagId">The tag identifier.</param>
    /// <param name="currentUserId">The current user identifier.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task RemoveTagFromTaskAsync(int taskId, int tagId, string currentUserId);

    /// <summary>
    /// Adds a comment to a task.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="commentDto">The comment data.</param>
    /// <param name="currentUserId">The current user identifier.</param>
    /// <returns>The created comment model.</returns>
    Task<CommentModel> AddCommentToTaskAsync(int taskId, Comment commentDto, string currentUserId);

    /// <summary>
    /// Updates an existing comment on a task.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="commentId">The comment identifier.</param>
    /// <param name="commentDto">The updated comment data.</param>
    /// <param name="currentUserId">The current user identifier.</param>
    /// <returns>The updated comment model.</returns>
    Task<CommentModel> UpdateCommentAsync(int taskId, int commentId, Comment commentDto, string currentUserId);

    /// <summary>
    /// Removes a comment from a task.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="commentId">The comment identifier.</param>
    /// <param name="currentUserId">The current user identifier.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task RemoveCommentFromTaskAsync(int taskId, int commentId, string currentUserId);
}
