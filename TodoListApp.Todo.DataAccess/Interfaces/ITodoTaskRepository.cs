using TodoListApp.Todo.DataAccess.Entities;

namespace TodoListApp.Todo.DataAccess.Interfaces;

public interface ITodoTaskRepository : IRepository<TodoTaskEntity>
{
    Task<IEnumerable<TodoTaskEntity>> GetAllByTodoListIdAsync(int todoListId);
    Task<IEnumerable<TodoTaskEntity>> GetAssignedTasksAsync(
        string userId,
        TodoListApp.Todo.DataAccess.Enums.TaskStatus? statusFilter,
        string? sortBy);
}
