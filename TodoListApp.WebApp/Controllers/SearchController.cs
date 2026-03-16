using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services;

namespace TodoListApp.WebApp.Controllers;

/// <summary>
/// Controller for searching tasks by various criteria (title, tag, dates).
/// </summary>
[Authorize]
public partial class SearchController : Controller
{
    private readonly ITodoTaskWebApiService taskService;
    private readonly ILogger<SearchController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="SearchController"/> class.
    /// </summary>
    /// <param name="taskService">The task API service.</param>
    /// <param name="logger">The logger instance.</param>
    public SearchController(ITodoTaskWebApiService taskService, ILogger<SearchController> logger)
    {
        ArgumentNullException.ThrowIfNull(taskService);
        ArgumentNullException.ThrowIfNull(logger);
        this.taskService = taskService;
        this.logger = logger;
    }

    /// <summary>
    /// Displays the search page with results filtered by the specified criteria.
    /// </summary>
    /// <param name="parameters">The search and pagination parameters.</param>
    /// <returns>The search results view.</returns>
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] TaskSearchParameters parameters) // Додали [FromQuery] для надійності
    {
        ArgumentNullException.ThrowIfNull(parameters);

        return IndexInternalAsync();

        async Task<IActionResult> IndexInternalAsync()
        {
            var allTags = await this.taskService.GetAllTagsAsync();
            this.ViewBag.TagsList = new SelectList(allTags.OrderBy(t => t.Name), "Name", "Name", parameters.TagName);

            this.ViewBag.SearchParameters = parameters;
            this.ViewBag.CurrentPage = parameters.PageNumber;
            this.ViewBag.PageSize = parameters.PageSize;

            if (!this.ModelState.IsValid)
            {
                return this.View(new List<TodoTaskWebApiModel>());
            }

            this.LogSearchingTasks(parameters.Title, parameters.TagName);
            var tasks = await this.taskService.SearchTasksAsync(parameters);

            return this.View(tasks);
        }
    }

    [LoggerMessage(EventId = 401, Level = LogLevel.Information, Message = "Searching tasks. Title: {Title}, Tag: {TagName}")]
    private partial void LogSearchingTasks(string? title, string? tagName);
}
