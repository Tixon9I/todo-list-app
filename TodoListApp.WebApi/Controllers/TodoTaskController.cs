using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.Todo.DataAccess.Enums;
using TodoListApp.WebApi.Helpers;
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
        [FromQuery] PaginationParameters pagination)
    {
        ArgumentNullException.ThrowIfNull(pagination);

        var (validPageNumber, validPageSize) = PaginationHelper.GetValidPagination(pagination.PageNumber, pagination.PageSize);
        pagination.PageNumber = validPageNumber;
        pagination.PageSize = validPageSize;

        this.LogGettingTasksForList(todoListId, validPageNumber, validPageSize);

        var todoTasks = await this.taskService.GetAllByListIdAsync(todoListId, pagination);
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

        var dbStatus = (Todo.DataAccess.Enums.TaskStatus)newStatus;
        await this.taskService.ChangeStatusAsync(id, dbStatus);

        return this.NoContent();
    }

    [HttpGet("assigned")]
    public async Task<ActionResult<IEnumerable<TodoTaskModel>>> GetAssignedTasksAsync(
        string userId,
        [FromQuery] PaginationParameters pagination,
        [FromQuery] TodoTaskStatus? statusFilter = null,
        [FromQuery] TaskSortOption? sortBy = null)
    {
        ArgumentNullException.ThrowIfNull(pagination);

        var (validPageNumber, validPageSize) = PaginationHelper.GetValidPagination(pagination.PageNumber, pagination.PageSize);
        pagination.PageNumber = validPageNumber;
        pagination.PageSize = validPageSize;

        this.LogGettingAssignedTasks(validPageNumber, validPageSize);

        var fakeUserId = "test-user-id-123";

        Todo.DataAccess.Enums.TaskStatus? dbStatus = null;
        if (statusFilter.HasValue)
        {
            dbStatus = (Todo.DataAccess.Enums.TaskStatus)statusFilter.Value;
        }

        var tasks = await this.taskService.GetAssignedTasksAsync(fakeUserId, pagination, dbStatus, sortBy);
        return this.Ok(tasks);
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<TodoTaskModel>>> SearchTasks(
        [FromQuery] TaskSearchParameters filter)
    {
        ArgumentNullException.ThrowIfNull(filter);

        var (validPageNumber, validPageSize) = PaginationHelper.GetValidPagination(filter.PageNumber, filter.PageSize);
        filter.PageNumber = validPageNumber;
        filter.PageSize = validPageSize;

        this.LogSearchingTasks(filter.Title, filter.CreationDate, filter.DueDate, validPageNumber, validPageSize);

        var fakeUserId = "test-user-id-123";

        var tasks = await this.taskService.SearchTasksAsync(fakeUserId, filter);

        return this.Ok(tasks);
    }

    [HttpPost("{id}/tags")]
    public async Task<IActionResult> AddTag(int id, [FromQuery] string tagName)
    {
        if (string.IsNullOrWhiteSpace(tagName))
        {
            return this.BadRequest("Tag name cannot be empty.");
        }

        this.LogAddingTagToTask(id, tagName);
        await this.taskService.AddTagToTaskAsync(id, tagName);

        return this.NoContent();
    }

    [HttpDelete("{id}/tags/{tagId}")]
    public async Task<IActionResult> RemoveTag(int id, int tagId)
    {
        this.LogRemovingTagFromTask(id, tagId);
        await this.taskService.RemoveTagFromTaskAsync(id, tagId);

        return this.NoContent();
    }

    [HttpPost("{id}/comments")]
    public async Task<ActionResult<CommentModel>> AddComment(int id, [FromBody] Comment commentDto)
    {
        this.LogAddingComment(id);

        var result = await this.taskService.AddCommentToTaskAsync(id, commentDto);
        return this.Ok(result);
    }

    [HttpPut("{id}/comments/{commentId}")]
    public async Task<ActionResult<CommentModel>> UpdateComment(int id, int commentId, [FromBody] Comment commentDto)
    {
        this.LogUpdatingComment(id, commentId);

        var result = await this.taskService.UpdateCommentAsync(id, commentId, commentDto);
        return this.Ok(result);
    }

    [HttpDelete("{id}/comments/{commentId}")]
    public async Task<IActionResult> DeleteComment(int id, int commentId)
    {
        this.LogDeletingComment(id, commentId);

        await this.taskService.RemoveCommentFromTaskAsync(id, commentId);
        return this.NoContent();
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

    [LoggerMessage(EventId = 208, Level = LogLevel.Information, Message = "Searching tasks. Title: {Title}, Created: {CreationDate}, Due: {DueDate}, Page: {Page}, Size: {Size}")]
    private partial void LogSearchingTasks(string? title, DateTime? creationDate, DateTime? dueDate, int page, int size);

    [LoggerMessage(EventId = 209, Level = LogLevel.Information, Message = "Adding tag '{TagName}' to task ID: {TaskId}")]
    private partial void LogAddingTagToTask(int taskId, string tagName);

    [LoggerMessage(EventId = 210, Level = LogLevel.Information, Message = "Removing tag ID: {TagId} from task ID: {TaskId}")]
    private partial void LogRemovingTagFromTask(int taskId, int tagId);

    [LoggerMessage(EventId = 211, Level = LogLevel.Information, Message = "Adding a comment to task ID: {TaskId}")]
    private partial void LogAddingComment(int taskId);

    [LoggerMessage(EventId = 212, Level = LogLevel.Information, Message = "Updating comment ID: {CommentId} for task ID: {TaskId}")]
    private partial void LogUpdatingComment(int taskId, int commentId);

    [LoggerMessage(EventId = 213, Level = LogLevel.Information, Message = "Deleting comment ID: {CommentId} from task ID: {TaskId}")]
    private partial void LogDeletingComment(int taskId, int commentId);
}
