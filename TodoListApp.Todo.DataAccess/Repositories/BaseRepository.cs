using Microsoft.EntityFrameworkCore;
using TodoListApp.Todo.DataAccess.Data;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.Todo.DataAccess.Interfaces;

namespace TodoListApp.Todo.DataAccess.Repositories;

public class BaseRepository<TEntity> : IRepository<TEntity>
    where TEntity : BaseEntity
{
    protected readonly TodoListDbContext DbContext;
    protected readonly DbSet<TEntity> DbSet;

    protected BaseRepository(TodoListDbContext dbContext)
    {
        this.DbContext = dbContext;
        this.DbSet = dbContext.Set<TEntity>();
    }

    public async Task<IEnumerable<TEntity>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
    {
        return await this.DbSet
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<TEntity?> GetByIdAsync(int id) => await this.DbSet.FindAsync(id);

    public async Task AddAsync(TEntity entity) => await this.DbSet.AddAsync(entity);

    public void Delete(TEntity entity) => this.DbSet.Remove(entity);

    public async Task DeleteByIdAsync(int id)
    {
        var entity = await this.DbSet.FindAsync(id);
        if (entity != null)
        {
            this.DbSet.Remove(entity);
        }
    }

    public void Update(TEntity entity) => this.DbSet.Update(entity);

    public async Task SaveChangesAsync() => await this.DbContext.SaveChangesAsync();
}
