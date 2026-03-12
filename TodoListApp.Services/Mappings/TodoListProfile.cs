using AutoMapper;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.Mappings;

public class TodoListProfile : Profile
{
    public TodoListProfile()
    {
        this.CreateMap<TodoList, TodoListEntity>()
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());
        this.CreateMap<TodoListEntity, TodoListModel>();
    }
}
