using Microsoft.EntityFrameworkCore;
using TodoListApp.Todo.DataAccess.Data;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.Todo.DataAccess.Interfaces;

namespace TodoListApp.Todo.DataAccess.Repositories;

public class TodoListRepository : ITodoListRepository
{
    private readonly TodoListDbContext _dbContext;

    public TodoListRepository(TodoListDbContext dbContext)
    {
        this._dbContext = dbContext;
    }

    public async Task<IEnumerable<TodoListEntity>> GetAllAsync()
    {
        return await this._dbContext.TodoLists.ToListAsync();
    }

    public async Task<TodoListEntity?> GetByIdAsync(int id)
    {
        var todoList = await this._dbContext.TodoLists.FindAsync(id);
        return todoList;
    }

    public async Task AddAsync(TodoListEntity entity)
    {
        await this._dbContext.TodoLists.AddAsync(entity);
    }

    public void Delete(TodoListEntity entity)
    {
        this._dbContext.TodoLists.Remove(entity);
    }

    public async Task DeleteByIdAsync(int id)
    {
        var todoList =  await this._dbContext.TodoLists.FindAsync(id);

        if (todoList != null)
        {
            this._dbContext.TodoLists.Remove(todoList);
        }
    }

    public void Update(TodoListEntity entity)
    {
        this._dbContext.TodoLists.Update(entity);
    }

    public async Task SaveChangesAsync()
    {
        await this._dbContext.SaveChangesAsync();
    }
}
