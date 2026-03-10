using Microsoft.EntityFrameworkCore;
using TodoListApp.Todo.DataAccess.Data;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.Todo.DataAccess.Interfaces;

namespace TodoListApp.Todo.DataAccess.Repositories;

public class TodoTaskRepository : BaseRepository<TodoTaskEntity>, ITodoTaskRepository
{
    public TodoTaskRepository(TodoListDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<IEnumerable<TodoTaskEntity>> GetAllByTodoListIdAsync(int todoListId)
    {
        return await this._dbSet
            .Where(i => i.TodoListId == todoListId)
            .ToListAsync();
    }
}
