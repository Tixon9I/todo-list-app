using Microsoft.EntityFrameworkCore;
using TodoListApp.Todo.DataAccess.Data;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.Todo.DataAccess.Filters;
using TodoListApp.Todo.DataAccess.Interfaces;

namespace TodoListApp.Todo.DataAccess.Repositories;

/// <summary>
/// Repository implementation for managing to-do list entities.
/// </summary>
public class TodoListRepository : BaseRepository<TodoListEntity>, ITodoListRepository
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListRepository"/> class.
    /// </summary>
    /// <param name="dbContext">The database context.</param>
    public TodoListRepository(TodoListDbContext dbContext)
        : base(dbContext)
    {
    }

    public override async Task<TodoListEntity?> GetByIdAsync(int id)
    {
        return await this.DbSet
            .Include(l => l.Collaborators)
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public Task<IEnumerable<TodoListEntity>> GetAllByUserIdAsync(string userId, PaginationParameters paginationParameters)
    {
        ArgumentNullException.ThrowIfNull(paginationParameters);

        return GetAllByUserIdInternalAsync();

        async Task<IEnumerable<TodoListEntity>> GetAllByUserIdInternalAsync()
        {
            return await this.DbSet
                .Where(list => list.OwnerId == userId || list.Collaborators.Any(c => c.UserId == userId))
                .Skip((paginationParameters.PageNumber - 1) * paginationParameters.PageSize)
                .Take(paginationParameters.PageSize)
                .ToListAsync();
        }
    }
}
