using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services;

public interface ITodoTaskWebApiService
{
    Task<IEnumerable<TodoTaskWebApiModel>> GetTasksByTodoListIdAsync(int todoListId, PaginationParameters parameters);

    Task<TodoTaskWebApiModel?> GetTaskByIdAsync(int id);

    Task<TodoTaskWebApiModel> CreateTaskAsync(int todoListId, TodoTask task);

    Task UpdateTaskAsync(int id, TodoTask task);

    Task DeleteTaskAsync(int id);

    Task<IEnumerable<TodoTaskWebApiModel>> GetAssignedTasksAsync(string userId, PaginationParameters parameters, TodoTaskStatus? statusFilter = null, TaskSortOption? sortBy = null);

    Task ChangeTaskStatusAsync(int id, TodoTaskStatus newStatus);
}
