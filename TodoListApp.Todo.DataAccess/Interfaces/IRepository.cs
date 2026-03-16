using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.Todo.DataAccess.Filters;

namespace TodoListApp.Todo.DataAccess.Interfaces;

/// <summary>
/// Generic repository interface providing standard CRUD operations for entities.
/// </summary>
/// <typeparam name="TEntity">The entity type that must inherit from <see cref="BaseEntity"/>.</typeparam>
public interface IRepository<TEntity>
    where TEntity : BaseEntity
{
    /// <summary>
    /// Gets all entities with pagination.
    /// </summary>
    /// <param name="paginationParameters">The pagination parameters.</param>
    /// <returns>A collection of entities.</returns>
    Task<IEnumerable<TEntity>> GetAllAsync(PaginationParameters paginationParameters);

    /// <summary>
    /// Gets an entity by its identifier.
    /// </summary>
    /// <param name="id">The entity identifier.</param>
    /// <returns>The entity, or null if not found.</returns>
    Task<TEntity?> GetByIdAsync(int id);

    /// <summary>
    /// Adds a new entity to the repository.
    /// </summary>
    /// <param name="entity">The entity to add.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task AddAsync(TEntity entity);

    /// <summary>
    /// Deletes an entity from the repository.
    /// </summary>
    /// <param name="entity">The entity to delete.</param>
    void Delete(TEntity entity);

    /// <summary>
    /// Deletes an entity by its identifier.
    /// </summary>
    /// <param name="id">The entity identifier.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task DeleteByIdAsync(int id);

    /// <summary>
    /// Updates an existing entity in the repository.
    /// </summary>
    /// <param name="entity">The entity to update.</param>
    void Update(TEntity entity);

    /// <summary>
    /// Saves all pending changes to the data store.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task SaveChangesAsync();
}
