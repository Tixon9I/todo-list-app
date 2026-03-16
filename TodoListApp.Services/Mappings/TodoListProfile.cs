using AutoMapper;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.Mappings;

/// <summary>
/// AutoMapper profile for to-do list mappings.
/// </summary>
public class TodoListProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListProfile"/> class.
    /// </summary>
    public TodoListProfile()
    {
        this.CreateMap<TodoList, TodoListEntity>()
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());
        this.CreateMap<TodoListEntity, TodoListModel>();
    }
}
