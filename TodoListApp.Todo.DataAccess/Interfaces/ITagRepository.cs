using TodoListApp.Todo.DataAccess.Entities;

namespace TodoListApp.Todo.DataAccess.Interfaces;

public interface ITagRepository : IRepository<TagEntity>
{
    Task<TagEntity?> GetByNameAsync(string name);

    Task<IEnumerable<TagEntity>> GetAllTagsForUserAsync(string userId);
}
