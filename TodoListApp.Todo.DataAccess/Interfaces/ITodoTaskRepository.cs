using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.Todo.DataAccess.Enums;
using TodoListApp.Todo.DataAccess.Filters;

namespace TodoListApp.Todo.DataAccess.Interfaces;

/// <summary>
/// Repository interface for managing to-do task entities.
/// </summary>
public interface ITodoTaskRepository : IRepository<TodoTaskEntity>
{
    /// <summary>
    /// Gets all tasks belonging to a specific to-do list with pagination.
    /// </summary>
    /// <param name="todoListId">The to-do list identifier.</param>
    /// <param name="paginationParameters">The pagination parameters.</param>
    /// <returns>A collection of task entities.</returns>
    Task<IEnumerable<TodoTaskEntity>> GetAllByTodoListIdAsync(int todoListId, PaginationParameters paginationParameters);

    /// <summary>
    /// Gets tasks assigned to a specific user with optional filtering and sorting.
    /// </summary>
    /// <param name="userId">The user identifier.</param>
    /// <param name="statusFilter">Optional status filter.</param>
    /// <param name="sortBy">Optional sort option.</param>
    /// <param name="paginationParameters">The pagination parameters.</param>
    /// <returns>A collection of assigned task entities.</returns>
    Task<IEnumerable<TodoTaskEntity>> GetAssignedTasksAsync(
        string userId,
        Enums.TaskStatus? statusFilter,
        TaskSortOption? sortBy,
        PaginationParameters paginationParameters);

    /// <summary>
    /// Searches for tasks accessible to a user based on search criteria.
    /// </summary>
    /// <param name="userId">The user identifier.</param>
    /// <param name="parameters">The search parameters.</param>
    /// <returns>A collection of matching task entities.</returns>
    Task<IEnumerable<TodoTaskEntity>> SearchTasksAsync(
        string userId,
        TaskSearchParameters? parameters);
}
