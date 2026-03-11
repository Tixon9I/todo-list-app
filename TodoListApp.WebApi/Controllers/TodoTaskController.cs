using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Models.DTO;
using TodoListApp.WebApi.Models.Enums;

namespace TodoListApp.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoTaskController : ControllerBase
{
    private readonly ITodoTaskDatabaseService taskService;

    public TodoTaskController(ITodoTaskDatabaseService taskService)
    {
        this.taskService = taskService;
    }

    [HttpPost("list/{todoListId}")]
    public async Task<ActionResult<TodoTaskModel>> Create(int todoListId, [FromBody] TodoTask taskDto)
    {
        var fakeUserId = "test-user-id-123";
        var createdTask = await this.taskService.AddAsync(todoListId, taskDto, fakeUserId);

        return this.CreatedAtAction(nameof(this.GetById), new { id = createdTask.Id }, createdTask);
    }

    [HttpGet("list/{todoListId}")]
    public async Task<ActionResult<IEnumerable<TodoTaskModel>>> GetAllByListId(int todoListId)
    {
        var todoTasks = await this.taskService.GetAllByListIdAsync(todoListId);
        return this.Ok(todoTasks);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TodoTaskModel?>> GetById(int id)
    {
        var task = await this.taskService.GetByIdAsync(id);
        return this.Ok(task);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await this.taskService.DeleteAsync(id);
        return this.NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] TodoTask taskDto)
    {
        await this.taskService.UpdateAsync(id, taskDto);
        return this.NoContent();
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> ChangeStatus(int id, [FromQuery] TodoTaskStatus newStatus)
    {
        var dbStatus = (TodoListApp.Todo.DataAccess.Enums.TaskStatus)newStatus;

        await this.taskService.ChangeStatusAsync(id, dbStatus);
        return this.NoContent();
    }

    [HttpGet("assigned")]
    public async Task<ActionResult<IEnumerable<TodoTaskModel>>> GetAssignedTasksAsync(
        string userId,
        [FromQuery] TodoTaskStatus? statusFilter = null,
        [FromQuery] string? sortBy = null)
    {
        var fakeUserId = "test-user-id-123";

        TodoListApp.Todo.DataAccess.Enums.TaskStatus? dbStatus = null;
        if (statusFilter.HasValue)
        {
            dbStatus = (TodoListApp.Todo.DataAccess.Enums.TaskStatus)statusFilter.Value;
        }

        var tasks = await this.taskService.GetAssignedTasksAsync(fakeUserId, dbStatus, sortBy);
        return this.Ok(tasks);
    }
}
