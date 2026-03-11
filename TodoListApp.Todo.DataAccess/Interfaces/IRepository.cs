using TodoListApp.Todo.DataAccess.Entities;

namespace TodoListApp.Todo.DataAccess.Interfaces;

public interface IRepository<TEntity>
    where TEntity : BaseEntity
{
    Task<IEnumerable<TEntity>> GetAllAsync(int pageNumber = 1, int pageSize = 10);

    Task<TEntity?> GetByIdAsync(int id);

    Task AddAsync(TEntity entity);

    void Delete(TEntity entity);

    Task DeleteByIdAsync(int id);

    void Update(TEntity entity);

    Task SaveChangesAsync();
}
