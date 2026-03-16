using AutoMapper;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.Mappings;

/// <summary>
/// AutoMapper profile for to-do task mappings.
/// </summary>
public class TodoTaskProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskProfile"/> class.
    /// </summary>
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
