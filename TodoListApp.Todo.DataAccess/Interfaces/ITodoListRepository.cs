using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.Todo.DataAccess.Filters;

namespace TodoListApp.Todo.DataAccess.Interfaces;

/// <summary>
/// Repository interface for managing to-do list entities.
/// </summary>
public interface ITodoListRepository : IRepository<TodoListEntity>
{
    /// <summary>
    /// Gets all to-do lists accessible to a specific user with pagination.
    /// </summary>
    /// <param name="userId">The user identifier.</param>
    /// <param name="paginationParameters">The pagination parameters.</param>
    /// <returns>A collection of to-do list entities.</returns>
    Task<IEnumerable<TodoListEntity>> GetAllByUserIdAsync(string userId, PaginationParameters paginationParameters);
}
