using TodoListApp.Todo.DataAccess.Entities;

namespace TodoListApp.Todo.DataAccess.Interfaces;

public interface ITodoTaskRepository : IRepository<TodoTaskEntity>
{
    Task<IEnumerable<TodoTaskEntity>> GetAllByTodoListIdAsync(int todoListId, int pageNumber = 1, int pageSize = 10);

    Task<IEnumerable<TodoTaskEntity>> GetAssignedTasksAsync(
        string userId,
        TodoListApp.Todo.DataAccess.Enums.TaskStatus? statusFilter,
        string? sortBy,
        int pageNumber = 1,
        int pageSize = 10);
}
