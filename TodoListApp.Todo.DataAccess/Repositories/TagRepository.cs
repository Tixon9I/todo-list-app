using Microsoft.EntityFrameworkCore;
using TodoListApp.Todo.DataAccess.Data;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.Todo.DataAccess.Interfaces;

namespace TodoListApp.Todo.DataAccess.Repositories;

/// <summary>
/// Repository implementation for managing tag entities.
/// </summary>
public class TagRepository : BaseRepository<TagEntity>, ITagRepository
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TagRepository"/> class.
    /// </summary>
    /// <param name="dbContext">The database context.</param>
    public TagRepository(TodoListDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<TagEntity?> GetByNameAsync(string name)
    {
        var tag = await this.DbSet.FirstOrDefaultAsync(e => e.Name == name);
        return tag;
    }

    public async Task<IEnumerable<TagEntity>> GetAllTagsForUserAsync(string userId)
    {
        return await this.DbSet
            .Where(tag => tag.CreatorId == userId || tag.Tasks.Any(task => task.AssignedToUserId == userId))
            .ToListAsync();
    }
}
