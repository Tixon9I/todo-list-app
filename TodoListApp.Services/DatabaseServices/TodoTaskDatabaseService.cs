using AutoMapper;
using TodoListApp.Services.Interfaces;
using TodoListApp.Todo.DataAccess.Entities;
using TodoListApp.Todo.DataAccess.Interfaces;
using TodoListApp.WebApi.Models.DTO;
using TaskStatus = TodoListApp.Todo.DataAccess.Enums.TaskStatus;

namespace TodoListApp.Services.DatabaseServices;

public class TodoTaskDatabaseService : ITodoTaskDatabaseService
{
    private readonly ITodoTaskRepository taskRepository;
    private readonly ITodoListRepository listRepository;
    private readonly IMapper mapper;

    public TodoTaskDatabaseService(ITodoTaskRepository taskRepository, ITodoListRepository todoListRepository, IMapper mapper)
    {
        this.taskRepository = taskRepository;
        this.listRepository = todoListRepository;
        this.mapper = mapper;
    }

    public async Task<TodoTaskModel> AddAsync(int todoListId, TodoTask taskDto, string currentUserId)
    {
        var todoList = await this.listRepository.GetByIdAsync(todoListId);

        if (todoList == null)
        {
            throw new KeyNotFoundException($"TodoList with id {todoListId} not found");
        }

        var entity = this.mapper.Map<TodoTaskEntity>(taskDto);
        entity.TodoListId = todoListId;
        entity.Status = TaskStatus.Active;
        entity.AssignedToUserId = currentUserId;

        await this.taskRepository.AddAsync(entity);
        await this.taskRepository.SaveChangesAsync();

        return this.mapper.Map<TodoTaskModel>(entity);
    }

    public async Task<IEnumerable<TodoTaskModel>> GetAllByListIdAsync(int todoListId, int pageNumber = 1, int pageSize = 10)
    {
        var todoTasks = await this.taskRepository.GetAllByTodoListIdAsync(todoListId, pageNumber, pageSize);
        return this.mapper.Map<IEnumerable<TodoTaskModel>>(todoTasks);
    }

    public async Task<TodoTaskModel?> GetByIdAsync(int id)
    {
        var entity = await this.taskRepository.GetByIdAsync(id);
        return this.mapper.Map<TodoTaskModel>(entity);
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await this.taskRepository.GetByIdAsync(id);

        if (entity == null)
        {
            throw new KeyNotFoundException($"TodoTask with id {id} not found");
        }

        this.taskRepository.Delete(entity);
        await this.taskRepository.SaveChangesAsync();
    }

    public async Task UpdateAsync(int id, TodoTask taskDto)
    {
        var entity = await this.taskRepository.GetByIdAsync(id);

        if (entity == null)
        {
            throw new KeyNotFoundException($"TodoTask with id {id} not found");
        }

        this.mapper.Map(taskDto, entity);
        this.taskRepository.Update(entity);
        await this.taskRepository.SaveChangesAsync();
    }

    public async Task ChangeStatusAsync(int id, TaskStatus newStatus)
    {
        var entity = await this.taskRepository.GetByIdAsync(id);

        if (entity == null)
        {
            throw new KeyNotFoundException($"TodoTask with id {id} not found");
        }

        entity.Status = newStatus;
        this.taskRepository.Update(entity);
        await this.taskRepository.SaveChangesAsync();
    }

    public async Task<IEnumerable<TodoTaskModel>> GetAssignedTasksAsync(string userId, TaskStatus? statusFilter = null, string? sortBy = null, int pageNumber = 1, int pageSize = 10)
    {
        var todoTasks = await this.taskRepository.GetAssignedTasksAsync(userId, statusFilter, sortBy, pageNumber, pageSize);
        return this.mapper.Map<IEnumerable<TodoTaskModel>>(todoTasks);
    }
}
