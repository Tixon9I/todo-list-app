using Microsoft.EntityFrameworkCore;
using TodoListApp.Todo.DataAccess.Data;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.Todo.DataAccess.Interfaces;

namespace TodoListApp.Todo.DataAccess.Repositories;

public class TagRepository : BaseRepository<TagEntity>, ITagRepository
{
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
            .Where(tag => tag.Tasks.Any(task => task.AssignedToUserId == userId))
            .ToListAsync();
    }
}
