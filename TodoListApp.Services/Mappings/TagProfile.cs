using AutoMapper;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.Mappings;

/// <summary>
/// AutoMapper profile for tag mappings.
/// </summary>
public class TagProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TagProfile"/> class.
    /// </summary>
    public TagProfile()
    {
        this.CreateMap<TagEntity, TagModel>().ReverseMap();
    }
}
