using AutoMapper;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.Mappings;

public class TodoTaskProfile : Profile
{
    public TodoTaskProfile()
    {
        this.CreateMap<TodoTask, TodoTaskEntity>();
        this.CreateMap<TodoTaskEntity, TodoTaskModel>();
    }
}
