using Microsoft.EntityFrameworkCore;
using TodoListApp.Todo.DataAccess.Data;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.Todo.DataAccess.Filters;
using TodoListApp.Todo.DataAccess.Interfaces;

namespace TodoListApp.Todo.DataAccess.Repositories;

/// <summary>
/// Base repository implementation providing standard CRUD operations for entities.
/// </summary>
/// <typeparam name="TEntity">The entity type that must inherit from <see cref="BaseEntity"/>.</typeparam>
public class BaseRepository<TEntity> : IRepository<TEntity>
    where TEntity : BaseEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BaseRepository{TEntity}"/> class.
    /// </summary>
    /// <param name="dbContext">The database context.</param>
    public BaseRepository(TodoListDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        this.DbContext = dbContext;
        this.DbSet = dbContext.Set<TEntity>();
    }

    /// <summary>
    /// Gets the database context.
    /// </summary>
    protected TodoListDbContext DbContext { get; }

    /// <summary>
    /// Gets the database set for the entity type.
    /// </summary>
    protected DbSet<TEntity> DbSet { get; }

    public virtual Task<IEnumerable<TEntity>> GetAllAsync(PaginationParameters paginationParameters)
    {
        ArgumentNullException.ThrowIfNull(paginationParameters);

        return GetAllInternalAsync();

        async Task<IEnumerable<TEntity>> GetAllInternalAsync()
        {
            return await this.DbSet
                .Skip((paginationParameters.PageNumber - 1) * paginationParameters.PageSize)
                .Take(paginationParameters.PageSize)
                .ToListAsync();
        }
    }

    public virtual async Task<TEntity?> GetByIdAsync(int id) => await this.DbSet.FirstOrDefaultAsync(i => i.Id == id);

    public virtual async Task AddAsync(TEntity entity) => await this.DbSet.AddAsync(entity);

    public virtual void Delete(TEntity entity) => this.DbSet.Remove(entity);

    public virtual async Task DeleteByIdAsync(int id)
    {
        var entity = await this.DbSet.FindAsync(id);
        if (entity != null)
        {
            this.DbSet.Remove(entity);
        }
    }

    public virtual void Update(TEntity entity) => this.DbSet.Update(entity);

    public async Task SaveChangesAsync() => await this.DbContext.SaveChangesAsync();
}
