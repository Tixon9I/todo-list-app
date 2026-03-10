using TodoListApp.Todo.DataAccess.Data;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.Todo.DataAccess.Interfaces;

namespace TodoListApp.Todo.DataAccess.Repositories;

public class TodoListRepository : BaseRepository<TodoListEntity>, ITodoListRepository
{
    public TodoListRepository(TodoListDbContext dbContext)
    : base(dbContext)
    {
    }
}
