using Microsoft.EntityFrameworkCore;
using TodoListApp.Todo.DataAccess.Data;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.Todo.DataAccess.Enums;
using TodoListApp.Todo.DataAccess.Filters;
using TodoListApp.Todo.DataAccess.Interfaces;
using TaskStatus = TodoListApp.Todo.DataAccess.Enums.TaskStatus;

namespace TodoListApp.Todo.DataAccess.Repositories;

/// <summary>
/// Repository implementation for managing to-do task entities.
/// </summary>
public class TodoTaskRepository : BaseRepository<TodoTaskEntity>, ITodoTaskRepository
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskRepository"/> class.
    /// </summary>
    /// <param name="dbContext">The database context.</param>
    public TodoTaskRepository(TodoListDbContext dbContext)
        : base(dbContext)
    {
    }

    public override async Task<TodoTaskEntity?> GetByIdAsync(int id)
    {
        return await this.DbSet
            .Include(t => t.Tags)
            .Include(t => t.Comments)
            .Include(t => t.TodoList)
            .ThenInclude(l => l.Collaborators)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public Task<IEnumerable<TodoTaskEntity>> GetAllByTodoListIdAsync(int todoListId, PaginationParameters paginationParameters)
    {
        ArgumentNullException.ThrowIfNull(paginationParameters);

        return GetAllByTodoListIdInternalAsync();

        async Task<IEnumerable<TodoTaskEntity>> GetAllByTodoListIdInternalAsync()
        {
            return await this.DbSet
                .Include(t => t.Tags)
                .Where(i => i.TodoListId == todoListId)
                .Skip((paginationParameters.PageNumber - 1) * paginationParameters.PageSize)
                .Take(paginationParameters.PageSize)
                .ToListAsync();
        }
    }

    public Task<IEnumerable<TodoTaskEntity>> GetAssignedTasksAsync(
        string userId,
        TaskStatus? statusFilter,
        TaskSortOption? sortBy,
        PaginationParameters paginationParameters)
    {
        ArgumentNullException.ThrowIfNull(paginationParameters);

        return GetAssignedTasksInternalAsync();

        async Task<IEnumerable<TodoTaskEntity>> GetAssignedTasksInternalAsync()
        {
            var query = this.DbSet
                .Include(t => t.TodoList)
                .Where(t => t.AssignedToUserId == userId).AsQueryable();

            if (statusFilter.HasValue)
            {
                query = query.Where(t => t.Status == statusFilter.Value);
            }

            if (sortBy.HasValue)
            {
                query = sortBy.Value switch
                {
                    TaskSortOption.Title => query.OrderBy(t => t.Title),
                    TaskSortOption.DueDate => query.OrderBy(t => t.DueDate),
                    TaskSortOption.CreatedDate => query.OrderBy(t => t.CreatedDate),
                    TaskSortOption.Default => query.OrderByDescending(t => t.Id),
                    _ => query.OrderByDescending(t => t.Id)
                };
            }
            else
            {
                query = query.OrderByDescending(t => t.Id);
            }

            query = query
                .Skip((paginationParameters.PageNumber - 1) * paginationParameters.PageSize)
                .Take(paginationParameters.PageSize);

            return await query.ToListAsync();
        }
    }

    public Task<IEnumerable<TodoTaskEntity>> SearchTasksAsync(string userId, TaskSearchParameters? parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);

        return SearchTasksInternalAsync();

        async Task<IEnumerable<TodoTaskEntity>> SearchTasksInternalAsync()
        {
            var query = this.DbSet
                .Include(t => t.Tags)
                .Include(t => t.TodoList)
                .Where(t => t.TodoList.OwnerId == userId || t.TodoList.Collaborators.Any(c => c.UserId == userId))
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(parameters.Title))
            {
                query = query.Where(t => t.Title.Contains(parameters.Title));
            }

            if (parameters.CreationDate.HasValue)
            {
                query = query.Where(t => t.CreatedDate.Date == parameters.CreationDate.Value.Date);
            }

            if (parameters.DueDate.HasValue)
            {
                query = query.Where(t => t.DueDate.HasValue && t.DueDate.Value.Date == parameters.DueDate.Value.Date);
            }

            if (!string.IsNullOrWhiteSpace(parameters.TagName))
            {
                query = query.Where(t => t.Tags.Any(tag => tag.Name == parameters.TagName));
            }

            query = query.OrderByDescending(t => t.Id);

            query = query
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize);

            return await query.ToListAsync();
        }
    }
}
