using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Models.DTO;
using TodoListApp.WebApi.Models.Enums;

namespace TodoListApp.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public partial class TodoTaskController : ControllerBase
{
    private readonly ITodoTaskDatabaseService taskService;
    private readonly ILogger<TodoTaskController> logger;

    public TodoTaskController(ITodoTaskDatabaseService taskService, ILogger<TodoTaskController> logger)
    {
        this.taskService = taskService;
        this.logger = logger;
    }

    [HttpPost("list/{todoListId}")]
    public async Task<ActionResult<TodoTaskModel>> Create(int todoListId, [FromBody] TodoTask taskDto)
    {
        this.LogCreatingTask(todoListId);

        var fakeUserId = "test-user-id-123";
        var createdTask = await this.taskService.AddAsync(todoListId, taskDto, fakeUserId);

        return this.CreatedAtAction(nameof(this.GetById), new { id = createdTask.Id }, createdTask);
    }

    [HttpGet("list/{todoListId}")]
    public async Task<ActionResult<IEnumerable<TodoTaskModel>>> GetAllByListId(
        int todoListId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        this.LogGettingTasksForList(todoListId, pageNumber, pageSize);

        var todoTasks = await this.taskService.GetAllByListIdAsync(todoListId, pageNumber, pageSize);
        return this.Ok(todoTasks);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TodoTaskModel?>> GetById(int id)
    {
        this.LogGettingTaskById(id);

        var task = await this.taskService.GetByIdAsync(id);
        return this.Ok(task);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        this.LogDeletingTask(id);

        await this.taskService.DeleteAsync(id);
        return this.NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] TodoTask taskDto)
    {
        this.LogUpdatingTask(id);

        await this.taskService.UpdateAsync(id, taskDto);
        return this.NoContent();
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> ChangeStatus(int id, [FromQuery] TodoTaskStatus newStatus)
    {
        this.LogChangingTaskStatus(id, newStatus);

        var dbStatus = (TodoListApp.Todo.DataAccess.Enums.TaskStatus)newStatus;
        await this.taskService.ChangeStatusAsync(id, dbStatus);

        return this.NoContent();
    }

    [HttpGet("assigned")]
    public async Task<ActionResult<IEnumerable<TodoTaskModel>>> GetAssignedTasksAsync(
        string userId,
        [FromQuery] TodoTaskStatus? statusFilter = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        this.LogGettingAssignedTasks(pageNumber, pageSize);

        var fakeUserId = "test-user-id-123";

        TodoListApp.Todo.DataAccess.Enums.TaskStatus? dbStatus = null;
        if (statusFilter.HasValue)
        {
            dbStatus = (TodoListApp.Todo.DataAccess.Enums.TaskStatus)statusFilter.Value;
        }

        var tasks = await this.taskService.GetAssignedTasksAsync(fakeUserId, dbStatus, sortBy, pageNumber, pageSize);
        return this.Ok(tasks);
    }

    [LoggerMessage(EventId = 201, Level = LogLevel.Information, Message = "Creating a new task in list {TodoListId}")]
    private partial void LogCreatingTask(int todoListId);

    [LoggerMessage(EventId = 202, Level = LogLevel.Information, Message = "Getting tasks for list {TodoListId}. Page: {Page}, Size: {Size}")]
    private partial void LogGettingTasksForList(int todoListId, int page, int size);

    [LoggerMessage(EventId = 203, Level = LogLevel.Information, Message = "Getting task by ID: {Id}")]
    private partial void LogGettingTaskById(int id);

    [LoggerMessage(EventId = 204, Level = LogLevel.Information, Message = "Deleting task with ID: {Id}")]
    private partial void LogDeletingTask(int id);

    [LoggerMessage(EventId = 205, Level = LogLevel.Information, Message = "Updating task with ID: {Id}")]
    private partial void LogUpdatingTask(int id);

    [LoggerMessage(EventId = 206, Level = LogLevel.Information, Message = "Changing status for task ID: {Id} to {Status}")]
    private partial void LogChangingTaskStatus(int id, TodoTaskStatus status);

    [LoggerMessage(EventId = 207, Level = LogLevel.Information, Message = "Getting assigned tasks. Page: {Page}, Size: {Size}")]
    private partial void LogGettingAssignedTasks(int page, int size);
}
