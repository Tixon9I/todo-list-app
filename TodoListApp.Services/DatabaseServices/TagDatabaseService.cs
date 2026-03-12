using AutoMapper;
using TodoListApp.Services.Interfaces;
using TodoListApp.Todo.DataAccess.Interfaces;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.DatabaseServices;

public class TagDatabaseService : ITagDatabaseService
{
    private readonly ITagRepository tagRepository;
    private readonly IMapper mapper;

    public TagDatabaseService(ITagRepository tagRepository, IMapper mapper)
    {
        this.tagRepository = tagRepository;
        this.mapper = mapper;
    }

    public async Task<IEnumerable<TagModel>> GetAllTagsForUserAsync(string userId)
    {
        var tags = await this.tagRepository.GetAllTagsForUserAsync(userId);
        return this.mapper.Map<IEnumerable<TagModel>>(tags);
    }
}
