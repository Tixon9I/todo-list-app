using Microsoft.EntityFrameworkCore;
using TodoListApp.Todo.DataAccess.Data;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.Todo.DataAccess.Interfaces;

namespace TodoListApp.Todo.DataAccess.Repositories;

public class BaseRepository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity
{
    protected readonly TodoListDbContext _dbContext;
    protected readonly DbSet<TEntity> _dbSet;

    public BaseRepository(TodoListDbContext dbContext)
    {
        this._dbContext = dbContext;
        this._dbSet = dbContext.Set<TEntity>();
    }


    public async Task<IEnumerable<TEntity>> GetAllAsync() => await this._dbSet.ToListAsync();

    public async Task<TEntity?> GetByIdAsync(int id) => await this._dbSet.FindAsync(id);

    public async Task AddAsync(TEntity entity) => await this._dbSet.AddAsync(entity);

    public void Delete(TEntity entity) => this._dbSet.Remove(entity);

    public async Task DeleteByIdAsync(int id)
    {
        var entity = await this._dbSet.FindAsync(id);
        if (entity != null)
        {
            this._dbSet.Remove(entity);
        }
    }

    public void Update(TEntity entity) => this._dbSet.Update(entity);

    public async Task SaveChangesAsync() => await this._dbContext.SaveChangesAsync();
}
