using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.Todo.DataAccess.Enums;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Todo.DataAccess.Interfaces;

public interface ITodoTaskRepository : IRepository<TodoTaskEntity>
{
    Task<IEnumerable<TodoTaskEntity>> GetAllByTodoListIdAsync(int todoListId, PaginationParameters paginationParameters);

    Task<IEnumerable<TodoTaskEntity>> GetAssignedTasksAsync(
        string userId,
        Enums.TaskStatus? statusFilter,
        TaskSortOption? sortBy,
        PaginationParameters paginationParameters);

    Task<IEnumerable<TodoTaskEntity>> SearchTasksAsync(
        string userId,
        TaskSearchParameters? parameters);
}
