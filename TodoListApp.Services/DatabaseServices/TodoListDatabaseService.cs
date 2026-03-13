using AutoMapper;
using TodoListApp.Services.Interfaces;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.Todo.DataAccess.Interfaces;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.DatabaseServices;

public class TodoListDatabaseService : ITodoListDatabaseService
{
    private readonly ITodoListRepository todoListRepository;
    private readonly IMapper mapper;

    public TodoListDatabaseService(ITodoListRepository todoListRepository,  IMapper mapper)
    {
        this.todoListRepository = todoListRepository;
        this.mapper = mapper;
    }

    public async Task<TodoListModel> GetTodoListByIdAsync(int id)
    {
        var entity = await this.todoListRepository.GetByIdAsync(id);

        if (entity == null)
        {
            throw new KeyNotFoundException($"TodoList with id {id} not found");
        }

        return this.mapper.Map<TodoListModel>(entity);
    }

    public async Task<IEnumerable<TodoListModel>> GetAllAsync(PaginationParameters parameters)
    {
        var todoLists = await this.todoListRepository.GetAllAsync(parameters);
        return this.mapper.Map<IEnumerable<TodoListModel>>(todoLists);
    }

    public async Task<TodoListModel> AddAsync(TodoList todoList)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        var entity = this.mapper.Map<TodoListEntity>(todoList);
        entity.CreatedAt = DateTime.UtcNow;

        await this.todoListRepository.AddAsync(entity);
        await this.todoListRepository.SaveChangesAsync();

        return this.mapper.Map<TodoListModel>(entity);
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await this.todoListRepository.GetByIdAsync(id);

        if (entity == null)
        {
            throw new KeyNotFoundException($"TodoList with id {id} not found");
        }

        this.todoListRepository.Delete(entity);
        await this.todoListRepository.SaveChangesAsync();
    }

    public async Task UpdateAsync(int id, TodoList todoList)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        var entity = await this.todoListRepository.GetByIdAsync(id);

        if (entity == null)
        {
            throw new KeyNotFoundException($"TodoList with id {id} not found");
        }

        this.mapper.Map(todoList, entity);

        this.todoListRepository.Update(entity);
        await this.todoListRepository.SaveChangesAsync();
    }
}
