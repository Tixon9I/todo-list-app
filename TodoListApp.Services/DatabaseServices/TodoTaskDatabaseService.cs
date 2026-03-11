using AutoMapper;
using TodoListApp.Services.Interfaces;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.Todo.DataAccess.Interfaces;
using TodoListApp.WebApi.Models.DTO;
using TaskStatus = TodoListApp.Todo.DataAccess.Enums.TaskStatus;

namespace TodoListApp.Services.DatabaseServices;

public class TodoTaskDatabaseService : ITodoTaskDatabaseService
{
    private readonly ITodoTaskRepository _taskRepository;
    private readonly ITodoListRepository _listRepository;
    private readonly IMapper _mapper;

    public TodoTaskDatabaseService(ITodoTaskRepository taskRepository, ITodoListRepository todoListRepository, IMapper mapper)
    {
        this._taskRepository = taskRepository;
        this._listRepository = todoListRepository;
        this._mapper = mapper;
    }

    public async Task<TodoTaskModel> AddAsync(int todoListId, TodoTask taskDto, string currentUserId)
    {
        var todoList = await this._listRepository.GetByIdAsync(todoListId);

        if (todoList == null)
        {
            throw new KeyNotFoundException($"TodoList with id {todoListId} not found");
        }

        var entity = this._mapper.Map<TodoTaskEntity>(taskDto);
        entity.TodoListId = todoListId;
        entity.Status = TaskStatus.Active;
        entity.AssignedToUserId = currentUserId;

        await this._taskRepository.AddAsync(entity);
        await this._taskRepository.SaveChangesAsync();

        return this._mapper.Map<TodoTaskModel>(entity);
    }

    public async Task<IEnumerable<TodoTaskModel>> GetAllByListIdAsync(int todoListId)
    {
        var todoTasks = await this._taskRepository.GetAllByTodoListIdAsync(todoListId);
        return this._mapper.Map<IEnumerable<TodoTaskModel>>(todoTasks);
    }

    public async Task<TodoTaskModel?> GetByIdAsync(int id)
    {
        var entity = await this._taskRepository.GetByIdAsync(id);
        return this._mapper.Map<TodoTaskModel>(entity);
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await this._taskRepository.GetByIdAsync(id);

        if (entity == null)
        {
            throw new KeyNotFoundException($"TodoTask with id {id} not found");
        }

        this._taskRepository.Delete(entity);
        await this._taskRepository.SaveChangesAsync();
    }

    public async Task UpdateAsync(int id, TodoTask taskDto)
    {
        var entity = await this._taskRepository.GetByIdAsync(id);

        if (entity == null)
        {
            throw new KeyNotFoundException($"TodoTask with id {id} not found");
        }

        this._mapper.Map(taskDto, entity);
        this._taskRepository.Update(entity);
        await this._taskRepository.SaveChangesAsync();
    }

    public async Task ChangeStatusAsync(int id, TaskStatus newStatus)
    {
        var entity = await this._taskRepository.GetByIdAsync(id);

        if (entity == null)
        {
            throw new KeyNotFoundException($"TodoTask with id {id} not found");
        }

        entity.Status = newStatus;
        this._taskRepository.Update(entity);
        await this._taskRepository.SaveChangesAsync();
    }

    public async Task<IEnumerable<TodoTaskModel>> GetAssignedTasksAsync(string userId, TaskStatus? statusFilter = null, string? sortBy = null)
    {
        var todoTasks = await this._taskRepository.GetAssignedTasksAsync(userId, statusFilter, sortBy);
        return this._mapper.Map<IEnumerable<TodoTaskModel>>(todoTasks);
    }
}
