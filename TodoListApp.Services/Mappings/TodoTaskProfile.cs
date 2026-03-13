using AutoMapper;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.Mappings;

public class TodoTaskProfile : Profile
{
    public TodoTaskProfile()
    {
        this.CreateMap<TodoTask, TodoTaskEntity>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.Status, opt => opt.Ignore())
            .ForMember(dest => dest.TodoListId, opt => opt.Ignore())
            .ForMember(dest => dest.AssignedToUserId, opt => opt.Ignore());

        this.CreateMap<TodoTaskEntity, TodoTaskModel>()
            .ForMember(dest => dest.TodoListTitle, opt => opt.MapFrom(src => src.TodoList.Title));
    }
}
