using Microsoft.EntityFrameworkCore;
using TodoListApp.Todo.DataAccess.Data;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.Todo.DataAccess.Interfaces;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Todo.DataAccess.Repositories;

public class BaseRepository<TEntity> : IRepository<TEntity>
    where TEntity : BaseEntity
{
    public BaseRepository(TodoListDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        this.DbContext = dbContext;
        this.DbSet = dbContext.Set<TEntity>();
    }

    protected TodoListDbContext DbContext { get; }

    protected DbSet<TEntity> DbSet { get; }

    public virtual async Task<IEnumerable<TEntity>> GetAllAsync(PaginationParameters paginationParameters)
    {
        ArgumentNullException.ThrowIfNull(paginationParameters);

        return await this.DbSet
            .Skip((paginationParameters.PageNumber - 1) * paginationParameters.PageSize)
            .Take(paginationParameters.PageSize)
            .ToListAsync();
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
