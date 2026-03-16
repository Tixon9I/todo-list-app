using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.Todo.DataAccess.Enums;
using TodoListApp.Todo.DataAccess.Filters;
using TodoListApp.WebApi.Helpers;
using TodoListApp.WebApi.Models.DTO;
using TodoListApp.WebApi.Models.Enums;

namespace TodoListApp.WebApi.Controllers;

/// <summary>
/// API controller for managing to-do tasks, including CRUD operations, tags, comments, search, and assignment.
/// </summary>
[Authorize]
[ApiController]
[Route("api/[controller]")]
public partial class TodoTaskController : ControllerBase
{
    private readonly ITodoTaskDatabaseService taskService;
    private readonly ILogger<TodoTaskController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskController"/> class.
    /// </summary>
    /// <param name="taskService">The task database service.</param>
    /// <param name="logger">The logger instance.</param>
    public TodoTaskController(ITodoTaskDatabaseService taskService, ILogger<TodoTaskController> logger)
    {
        this.taskService = taskService;
        this.logger = logger;
    }

    /// <summary>
    /// Creates a new task in the specified to-do list.
    /// </summary>
    /// <param name="todoListId">The to-do list identifier.</param>
    /// <param name="taskDto">The task data.</param>
    /// <returns>The created task.</returns>
    [HttpPost("list/{todoListId}")]
    public async Task<ActionResult<TodoTaskModel>> Create(int todoListId, [FromBody] TodoTask taskDto)
    {
        this.LogCreatingTask(todoListId);

        var currentUserId = this.GetCurrentUserId();
        var createdTask = await this.taskService.AddAsync(todoListId, taskDto, currentUserId);

        return this.CreatedAtAction(nameof(this.GetById), new { id = createdTask.Id }, createdTask);
    }

    /// <summary>
    /// Gets all tasks for a specific to-do list with pagination.
    /// </summary>
    /// <param name="todoListId">The to-do list identifier.</param>
    /// <param name="pagination">Pagination parameters.</param>
    /// <returns>A paginated collection of tasks.</returns>
    [HttpGet("list/{todoListId}")]
    public Task<ActionResult<IEnumerable<TodoTaskModel>>> GetAllByListId(
        int todoListId,
        [FromQuery] PaginationParameters pagination)
    {
        ArgumentNullException.ThrowIfNull(pagination);

        return GetAllByListIdInternalAsync();

        async Task<ActionResult<IEnumerable<TodoTaskModel>>> GetAllByListIdInternalAsync()
        {
            var (validPageNumber, validPageSize) = PaginationHelper.GetValidPagination(pagination.PageNumber, pagination.PageSize);
            pagination.PageNumber = validPageNumber;
            pagination.PageSize = validPageSize;

            this.LogGettingTasksForList(todoListId, validPageNumber, validPageSize);

            var currentUserId = this.GetCurrentUserId();

            var todoTasks = await this.taskService.GetAllByListIdAsync(todoListId, pagination, currentUserId);

            return this.Ok(todoTasks);
        }
    }

    /// <summary>
    /// Gets a task by its identifier.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <returns>The task details.</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<TodoTaskModel?>> GetById(int id)
    {
        this.LogGettingTaskById(id);

        var currentUserId = this.GetCurrentUserId();

        var task = await this.taskService.GetByIdAsync(id, currentUserId);

        return this.Ok(task);
    }

    /// <summary>
    /// Deletes a task by its identifier.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <returns>No content on success.</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        this.LogDeletingTask(id);

        var currentUserId = this.GetCurrentUserId();
        await this.taskService.DeleteAsync(id, currentUserId);

        return this.NoContent();
    }

    /// <summary>
    /// Updates an existing task.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="taskDto">The updated task data.</param>
    /// <returns>No content on success.</returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] TodoTask taskDto)
    {
        this.LogUpdatingTask(id);

        var currentUserId = this.GetCurrentUserId();
        await this.taskService.UpdateAsync(id, taskDto, currentUserId);

        return this.NoContent();
    }

    /// <summary>
    /// Changes the status of a task.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="newStatus">The new status to set.</param>
    /// <returns>No content on success.</returns>
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> ChangeStatus(int id, [FromQuery] TodoTaskStatus newStatus)
    {
        this.LogChangingTaskStatus(id, newStatus);

        var currentUserId = this.GetCurrentUserId();
        var dbStatus = (Todo.DataAccess.Enums.TaskStatus)newStatus;
        await this.taskService.ChangeStatusAsync(id, dbStatus, currentUserId);

        return this.NoContent();
    }

    /// <summary>
    /// Gets tasks assigned to the current user with optional filtering and sorting.
    /// </summary>
    /// <param name="pagination">Pagination parameters.</param>
    /// <param name="statusFilter">Optional status filter.</param>
    /// <param name="sortBy">Optional sort option.</param>
    /// <returns>A paginated collection of assigned tasks.</returns>
    [HttpGet("assigned")]
    public Task<ActionResult<IEnumerable<TodoTaskModel>>> GetAssignedTasksAsync(
        [FromQuery] PaginationParameters pagination,
        [FromQuery] TodoTaskStatus? statusFilter = null,
        [FromQuery] TaskSortOption? sortBy = null)
    {
        ArgumentNullException.ThrowIfNull(pagination);

        return GetAssignedTasksInternalAsync();

        async Task<ActionResult<IEnumerable<TodoTaskModel>>> GetAssignedTasksInternalAsync()
        {
            var (validPageNumber, validPageSize) = PaginationHelper.GetValidPagination(pagination.PageNumber, pagination.PageSize);
            pagination.PageNumber = validPageNumber;
            pagination.PageSize = validPageSize;

            this.LogGettingAssignedTasks(validPageNumber, validPageSize);

            var currentUserId = this.GetCurrentUserId();

            Todo.DataAccess.Enums.TaskStatus? dbStatus = null;
            if (statusFilter.HasValue)
            {
                dbStatus = (Todo.DataAccess.Enums.TaskStatus)statusFilter.Value;
            }

            var tasks = await this.taskService.GetAssignedTasksAsync(currentUserId, pagination, dbStatus, sortBy);
            return this.Ok(tasks);
        }
    }

    /// <summary>
    /// Searches for tasks based on the specified criteria.
    /// </summary>
    /// <param name="filter">Search and pagination parameters.</param>
    /// <returns>A paginated collection of matching tasks.</returns>
    [HttpGet("search")]
    public Task<ActionResult<IEnumerable<TodoTaskModel>>> SearchTasks(
        [FromQuery] TaskSearchParameters filter)
    {
        ArgumentNullException.ThrowIfNull(filter);

        return SearchTasksInternalAsync();

        async Task<ActionResult<IEnumerable<TodoTaskModel>>> SearchTasksInternalAsync()
        {
            var (validPageNumber, validPageSize) = PaginationHelper.GetValidPagination(filter.PageNumber, filter.PageSize);
            filter.PageNumber = validPageNumber;
            filter.PageSize = validPageSize;

            this.LogSearchingTasks(filter.Title, filter.CreationDate, filter.DueDate, validPageNumber, validPageSize);

            var currentUserId = this.GetCurrentUserId();

            var tasks = await this.taskService.SearchTasksAsync(currentUserId, filter);

            return this.Ok(tasks);
        }
    }

    /// <summary>
    /// Adds a tag to a task.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="tagName">The tag name to add.</param>
    /// <returns>No content on success.</returns>
    [HttpPost("{id}/tags")]
    public async Task<IActionResult> AddTag(int id, [FromQuery] string tagName)
    {
        if (string.IsNullOrWhiteSpace(tagName))
        {
            return this.BadRequest("Tag name cannot be empty.");
        }

        var currentUserId = this.GetCurrentUserId();

        this.LogAddingTagToTask(id, tagName);
        await this.taskService.AddTagToTaskAsync(id, tagName, currentUserId);

        return this.NoContent();
    }

    /// <summary>
    /// Removes a tag from a task.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="tagId">The tag identifier to remove.</param>
    /// <returns>No content on success.</returns>
    [HttpDelete("{id}/tags/{tagId}")]
    public async Task<IActionResult> RemoveTag(int id, int tagId)
    {
        this.LogRemovingTagFromTask(id, tagId);

        var currentUserId = this.GetCurrentUserId();
        await this.taskService.RemoveTagFromTaskAsync(id, tagId, currentUserId);

        return this.NoContent();
    }

    /// <summary>
    /// Adds a comment to a task.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="commentDto">The comment data.</param>
    /// <returns>The created comment.</returns>
    [HttpPost("{id}/comments")]
    public async Task<ActionResult<CommentModel>> AddComment(int id, [FromBody] Comment commentDto)
    {
        this.LogAddingComment(id);

        var currentUserId = this.GetCurrentUserId();

        var result = await this.taskService.AddCommentToTaskAsync(id, commentDto, currentUserId);
        return this.Ok(result);
    }

    /// <summary>
    /// Updates an existing comment on a task.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="commentId">The comment identifier.</param>
    /// <param name="commentDto">The updated comment data.</param>
    /// <returns>The updated comment.</returns>
    [HttpPut("{id}/comments/{commentId}")]
    public async Task<ActionResult<CommentModel>> UpdateComment(int id, int commentId, [FromBody] Comment commentDto)
    {
        this.LogUpdatingComment(id, commentId);

        var currentUserId = this.GetCurrentUserId();
        var result = await this.taskService.UpdateCommentAsync(id, commentId, commentDto, currentUserId);

        return this.Ok(result);
    }

    /// <summary>
    /// Deletes a comment from a task.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="commentId">The comment identifier.</param>
    /// <returns>No content on success.</returns>
    [HttpDelete("{id}/comments/{commentId}")]
    public async Task<IActionResult> DeleteComment(int id, int commentId)
    {
        this.LogDeletingComment(id, commentId);
        var currentUserId = this.GetCurrentUserId();
        await this.taskService.RemoveCommentFromTaskAsync(id, commentId, currentUserId);

        return this.NoContent();
    }

    private string GetCurrentUserId()
    {
        var userId = this.User.FindFirst("Id")?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            throw new UnauthorizedAccessException("User is not authenticated.");
        }

        return userId;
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
