using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.Interfaces;

public interface ITodoTaskDatabaseService
{
    Task<TodoTaskModel> AddAsync(int todoListId, TodoTask taskDto, string currentUserId);

    Task<IEnumerable<TodoTaskModel>> GetAllByListIdAsync(int todoListId, int pageNumber = 1, int pageSize = 10);

    Task<TodoTaskModel?> GetByIdAsync(int id);

    Task DeleteAsync(int id);

    Task UpdateAsync(int id, TodoTask taskDto);

    Task ChangeStatusAsync(int id, TodoListApp.Todo.DataAccess.Enums.TaskStatus newStatus);

    Task<IEnumerable<TodoTaskModel>> GetAssignedTasksAsync(
        string userId,
        TodoListApp.Todo.DataAccess.Enums.TaskStatus? statusFilter = null,
        string? sortBy = null,
        int pageNumber = 1,
        int pageSize = 10);
}
