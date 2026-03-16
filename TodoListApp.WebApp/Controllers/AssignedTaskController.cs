using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services;

namespace TodoListApp.WebApp.Controllers;

/// <summary>
/// Controller for viewing and managing tasks assigned to the current user.
/// </summary>
[Authorize]
public partial class AssignedTaskController : Controller
{
    private readonly ITodoTaskWebApiService taskService;
    private readonly ILogger<AssignedTaskController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="AssignedTaskController"/> class.
    /// </summary>
    /// <param name="taskService">The task API service.</param>
    /// <param name="logger">The logger instance.</param>
    public AssignedTaskController(ITodoTaskWebApiService taskService, ILogger<AssignedTaskController> logger)
    {
        ArgumentNullException.ThrowIfNull(taskService);
        ArgumentNullException.ThrowIfNull(logger);
        this.taskService = taskService;
        this.logger = logger;
    }

    /// <summary>
    /// Displays a paginated and filtered list of tasks assigned to the current user.
    /// </summary>
    /// <param name="parameters">Pagination parameters.</param>
    /// <param name="statusFilter">Optional status filter. Defaults to Active.</param>
    /// <param name="sortBy">Optional sort option. Defaults to Default.</param>
    /// <returns>The index view with assigned tasks.</returns>
    [HttpGet]
    public Task<IActionResult> Index(
        [FromQuery] PaginationParameters parameters,
        [FromQuery] TodoTaskStatus? statusFilter = TodoTaskStatus.Active,
        [FromQuery] TaskSortOption? sortBy = TaskSortOption.Default)
    {
        ArgumentNullException.ThrowIfNull(parameters);

        return IndexInternalAsync();

        async Task<IActionResult> IndexInternalAsync()
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(new List<TodoTaskWebApiModel>());
            }

            this.LogGettingAssignedTasks(parameters.PageNumber, parameters.PageSize);

            var tasks = await this.taskService.GetAssignedTasksAsync(parameters, statusFilter, sortBy);

            this.ViewBag.CurrentStatus = statusFilter;
            this.ViewBag.CurrentSort = sortBy;
            this.ViewBag.CurrentPage = parameters.PageNumber;
            this.ViewBag.PageSize = parameters.PageSize;

            return this.View(tasks);
        }
    }

    /// <summary>
    /// Changes the status of an assigned task.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="newStatus">The new status to set.</param>
    /// <param name="returnUrl">Optional return URL for redirect.</param>
    /// <returns>A redirect to the return URL or the index.</returns>
    [HttpPost]
    public async Task<IActionResult> ChangeStatus(int id, TodoTaskStatus newStatus, Uri? returnUrl)
    {
        if (!this.ModelState.IsValid)
        {
            return this.RedirectToAction(nameof(this.Index));
        }

        this.LogChangingTaskStatus(id, newStatus);

        await this.taskService.ChangeTaskStatusAsync(id, newStatus);

        if (returnUrl != null)
        {
            return this.Redirect(returnUrl.ToString());
        }

        return this.RedirectToAction(nameof(this.Index));
    }

    [LoggerMessage(EventId = 301, Level = LogLevel.Information, Message = "Getting assigned tasks. Page: {Page}, Size: {Size}")]
    private partial void LogGettingAssignedTasks(int page, int size);

    [LoggerMessage(EventId = 302, Level = LogLevel.Information, Message = "Changing status for task ID: {Id} to {Status}")]
    private partial void LogChangingTaskStatus(int id, TodoTaskStatus status);
}
