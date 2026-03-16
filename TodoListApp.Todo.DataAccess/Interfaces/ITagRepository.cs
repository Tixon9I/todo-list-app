using TodoListApp.Todo.DataAccess.Entities;

namespace TodoListApp.Todo.DataAccess.Interfaces;

/// <summary>
/// Repository interface for managing tag entities.
/// </summary>
public interface ITagRepository : IRepository<TagEntity>
{
    /// <summary>
    /// Gets a tag by its name.
    /// </summary>
    /// <param name="name">The tag name.</param>
    /// <returns>The tag entity, or null if not found.</returns>
    Task<TagEntity?> GetByNameAsync(string name);

    /// <summary>
    /// Gets all tags from tasks in to-do lists accessible to the specified user.
    /// </summary>
    /// <param name="userId">The user identifier.</param>
    /// <returns>A collection of tag entities.</returns>
    Task<IEnumerable<TagEntity>> GetAllTagsForUserAsync(string userId);
}
