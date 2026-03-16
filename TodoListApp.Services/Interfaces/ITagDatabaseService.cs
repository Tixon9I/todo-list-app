using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.Interfaces;

/// <summary>
/// Service interface for tag database operations.
/// </summary>
public interface ITagDatabaseService
{
    /// <summary>
    /// Gets all tags from tasks in to-do lists accessible to the specified user.
    /// </summary>
    /// <param name="userId">The user identifier.</param>
    /// <returns>A collection of tag models.</returns>
    Task<IEnumerable<TagModel>> GetAllTagsForUserAsync(string userId);
}
