using TodoListApp.Todo.DataAccess.Entities;

namespace TodoListApp.Todo.DataAccess.Interfaces;

public interface ITodoTaskRepository : IRepository<TodoTaskEntity>
{
    Task<IEnumerable<TodoTaskEntity>> GetAllByTodoListIdAsync(int todoListId);
}
