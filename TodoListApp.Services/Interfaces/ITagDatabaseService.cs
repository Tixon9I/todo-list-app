using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.Interfaces;

public interface ITagDatabaseService
{
    Task<IEnumerable<TagModel>> GetAllTagsForUserAsync(string userId);
}
