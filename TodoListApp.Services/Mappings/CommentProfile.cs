using AutoMapper;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.Mappings;

/// <summary>
/// AutoMapper profile for comment mappings.
/// </summary>
public class CommentProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CommentProfile"/> class.
    /// </summary>
    public CommentProfile()
    {
        this.CreateMap<Comment, CommentEntity>();
        this.CreateMap<CommentEntity, CommentModel>()
            .ForMember(dest => dest.TodoTaskId, opt
                => opt.MapFrom(src => src.TodoTaskEntityId));
    }
}
