using AutoMapper;
using TodoListApp.Services.Interfaces;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.Todo.DataAccess.Interfaces;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.DatabaseServices;

public class TodoListDatabaseService : ITodoListDatabaseService
{
    private readonly ITodoListRepository _todoListRepository;
    private readonly IMapper _mapper;

    public TodoListDatabaseService(ITodoListRepository todoListRepository,  IMapper mapper)
    {
        this._todoListRepository = todoListRepository;
        this._mapper = mapper;
    }

    public async Task<IEnumerable<TodoListModel>> GetAllAsync()
    {
        var todoLists =  await this._todoListRepository.GetAllAsync();
        return this._mapper.Map<IEnumerable<TodoListModel>>(todoLists);
    }

    public async Task<TodoListModel> AddAsync(TodoList todoList)
    {
        if (todoList == null)
        {
            throw new ArgumentNullException(nameof(todoList));
        }

        var entity = this._mapper.Map<TodoListEntity>(todoList);

        await this._todoListRepository.AddAsync(entity);
        await this._todoListRepository.SaveChangesAsync();

        return this._mapper.Map<TodoListModel>(entity);
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await this._todoListRepository.GetByIdAsync(id);

        if (entity == null)
        {
            throw new KeyNotFoundException($"TodoList with id {id} not found");
        }

        this._todoListRepository.Delete(entity);
        await this._todoListRepository.SaveChangesAsync();
    }

    public async Task UpdateAsync(int id, TodoList todoList)
    {
        if (todoList == null)
        {
            throw new ArgumentNullException(nameof(todoList));
        }

        var entity = await this._todoListRepository.GetByIdAsync(id);

        if (entity == null)
        {
            throw new KeyNotFoundException($"TodoList with id {id} not found");
        }

        this._mapper.Map(todoList, entity);

        this._todoListRepository.Update(entity);
        await this._todoListRepository.SaveChangesAsync();
    }
}
