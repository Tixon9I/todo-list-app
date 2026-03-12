using AutoMapper;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.Mappings;

public class TagProfile : Profile
{
    public TagProfile()
    {
        this.CreateMap<TagEntity, TagModel>().ReverseMap();
    }
}
