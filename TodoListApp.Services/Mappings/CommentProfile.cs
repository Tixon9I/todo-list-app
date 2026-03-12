using AutoMapper;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.Mappings;

public class CommentProfile : Profile
{
    public CommentProfile()
    {
        this.CreateMap<Comment, CommentEntity>();
        this.CreateMap<CommentEntity, CommentModel>()
            .ForMember(dest => dest.TodoTaskId, opt
                => opt.MapFrom(src => src.TodoTaskEntityId));
    }
}
