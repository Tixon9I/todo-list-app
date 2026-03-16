using AutoMapper;
using TodoListApp.Services.Interfaces;
using TodoListApp.Todo.DataAccess.Interfaces;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.DatabaseServices;

/// <summary>
/// Service for database operations related to tags.
/// </summary>
public class TagDatabaseService : ITagDatabaseService
{
    private readonly ITagRepository tagRepository;
    private readonly IMapper mapper;

    /// <summary>
    /// Initializes a new instance of the <see cref="TagDatabaseService"/> class.
    /// </summary>
    /// <param name="tagRepository">The tag repository.</param>
    /// <param name="mapper">The AutoMapper instance.</param>
    public TagDatabaseService(ITagRepository tagRepository, IMapper mapper)
    {
        this.tagRepository = tagRepository;
        this.mapper = mapper;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<TagModel>> GetAllTagsForUserAsync(string userId)
    {
        var tags = await this.tagRepository.GetAllTagsForUserAsync(userId);
        return this.mapper.Map<IEnumerable<TagModel>>(tags);
    }
}
