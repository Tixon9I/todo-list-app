using Microsoft.EntityFrameworkCore;
using TodoListApp.Todo.DataAccess.Data;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.Todo.DataAccess.Interfaces;
using TaskStatus = TodoListApp.Todo.DataAccess.Enums.TaskStatus;

namespace TodoListApp.Todo.DataAccess.Repositories;

public class TodoTaskRepository : BaseRepository<TodoTaskEntity>, ITodoTaskRepository
{
    public TodoTaskRepository(TodoListDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<IEnumerable<TodoTaskEntity>> GetAllByTodoListIdAsync(int todoListId, int pageNumber = 1, int pageSize = 10)
    {
        return await this.DbSet
            .Where(i => i.TodoListId == todoListId)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<IEnumerable<TodoTaskEntity>> GetAssignedTasksAsync(
        string userId,
        TaskStatus? statusFilter,
        string? sortBy,
        int pageNumber = 1,
        int pageSize = 10)
    {
        var query = this.DbSet.Where(t => t.AssignedToUserId == userId).AsQueryable();

        if (statusFilter.HasValue)
        {
            query = query.Where(t => t.Status == statusFilter.Value);
        }

        if (!string.IsNullOrWhiteSpace(sortBy))
        {
            query = sortBy.ToLower(System.Globalization.CultureInfo.CurrentCulture) switch
            {
                "title" => query.OrderBy(t => t.Title),
                "duedate" => query.OrderBy(t => t.DueDate),
                _ => query.OrderByDescending(t => t.Id)
            };
        }
        else
        {
            query = query.OrderByDescending(t => t.Id);
        }

        query = query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize);

        return await query.ToListAsync();
    }
}
