using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services;

namespace TodoListApp.WebApp.Controllers;

/// <summary>
/// Controller for managing individual to-do tasks, including CRUD operations, tags, and comments.
/// </summary>
[Authorize]
public partial class TodoTaskController : Controller
{
    private readonly ITodoTaskWebApiService taskService;
    private readonly ITodoListWebApiService listService;
    private readonly ILogger<TodoTaskController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskController"/> class.
    /// </summary>
    /// <param name="taskService">The task API service.</param>
    /// <param name="listService">The to-do list API service.</param>
    /// <param name="logger">The logger instance.</param>
    public TodoTaskController(ITodoTaskWebApiService taskService, ITodoListWebApiService listService, ILogger<TodoTaskController> logger)
    {
        ArgumentNullException.ThrowIfNull(taskService);
        ArgumentNullException.ThrowIfNull(listService);
        ArgumentNullException.ThrowIfNull(logger);
        this.taskService = taskService;
        this.listService = listService;
        this.logger = logger;
    }

    /// <summary>
    /// Displays a paginated list of tasks for a specific to-do list.
    /// </summary>
    /// <param name="todoListId">The to-do list identifier.</param>
    /// <param name="parameters">Pagination parameters.</param>
    /// <returns>The index view with tasks.</returns>
    [HttpGet]
    public Task<IActionResult> Index(int todoListId, [FromQuery] PaginationParameters parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);

        return IndexInternalAsync();

        async Task<IActionResult> IndexInternalAsync()
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(new List<TodoTaskWebApiModel>());
            }

            this.LogGettingTasksForList(todoListId);

            var tasks = await this.taskService.GetTasksByTodoListIdAsync(todoListId, parameters);
            this.ViewBag.TodoListId = todoListId;

            var listDetails = await this.listService.GetTodoListByIdAsync(todoListId);
            this.ViewBag.CanEditList = listDetails?.CanEdit ?? false;
            this.ViewBag.ListOwnerId = listDetails?.OwnerId;

            if (listDetails != null)
            {
                try
                {
                    this.ViewBag.Collaborators = await this.listService.GetCollaboratorsAsync(todoListId);
                }
                catch (HttpRequestException)
                {
                    this.ViewBag.Collaborators = new List<CollaboratorDto>();
                }
            }
            else
            {
                this.ViewBag.Collaborators = new List<CollaboratorDto>();
            }

            this.ViewBag.CurrentPage = parameters.PageNumber;
            this.ViewBag.PageSize = parameters.PageSize;

            return this.View(tasks);
        }
    }

    /// <summary>
    /// Adds a collaborator to a to-do list.
    /// </summary>
    /// <param name="todoListId">The to-do list identifier.</param>
    /// <param name="userId">The user email to add.</param>
    /// <param name="role">The role to assign (Editor or Viewer).</param>
    /// <returns>A redirect to the task index.</returns>
    [HttpPost]
    public Task<IActionResult> AddCollaborator(int todoListId, string userId, string role)
    {
        ArgumentNullException.ThrowIfNull(userId);
        ArgumentNullException.ThrowIfNull(role);

        return AddCollaboratorInternalAsync();

        async Task<IActionResult> AddCollaboratorInternalAsync()
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest();
            }

            if (!string.IsNullOrWhiteSpace(userId) && !string.IsNullOrWhiteSpace(role))
            {
                var collaborator = new CollaboratorDto { UserId = userId, Role = role };
                try
                {
                    await this.listService.AddCollaboratorAsync(todoListId, collaborator);
                }
                catch (HttpRequestException)
                {
                    this.TempData["Error"] = "Failed to add collaborator.";
                }
            }

            return this.RedirectToAction(nameof(this.Index), new { todoListId });
        }
    }

    /// <summary>
    /// Removes a collaborator from a to-do list.
    /// </summary>
    /// <param name="todoListId">The to-do list identifier.</param>
    /// <param name="userId">The user identifier to remove.</param>
    /// <returns>A redirect to the task index.</returns>
    [HttpPost]
    public Task<IActionResult> RemoveCollaborator(int todoListId, string userId)
    {
        ArgumentNullException.ThrowIfNull(userId);

        return RemoveCollaboratorInternalAsync();

        async Task<IActionResult> RemoveCollaboratorInternalAsync()
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest();
            }

            if (!string.IsNullOrWhiteSpace(userId))
            {
                try
                {
                    await this.listService.RemoveCollaboratorAsync(todoListId, userId);
                }
                catch (HttpRequestException)
                {
                    this.TempData["Error"] = "Failed to remove collaborator.";
                }
            }

            return this.RedirectToAction(nameof(this.Index), new { todoListId });
        }
    }

    /// <summary>
    /// Displays the form for creating a new task in a to-do list.
    /// </summary>
    /// <param name="todoListId">The to-do list identifier.</param>
    /// <returns>The create view with a new task model.</returns>
    [HttpGet]
    public async Task<IActionResult> Create(int todoListId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest();
        }

        this.ViewBag.TodoListId = todoListId;

        try
        {
            var assignees = await this.listService.GetCollaboratorsAsync(todoListId);
            this.ViewBag.Assignees = assignees;
        }
        catch (HttpRequestException)
        {
            this.ViewBag.Assignees = new List<CollaboratorDto>();
        }

        var model = new TodoTask
        {
            DueDate = DateTime.Today.AddDays(1),
            Status = TodoTaskStatus.Active,
        };

        return this.View(model);
    }

    /// <summary>
    /// Creates a new task in a to-do list.
    /// </summary>
    /// <param name="todoListId">The to-do list identifier.</param>
    /// <param name="task">The task data.</param>
    /// <returns>A redirect to the task index on success, or the form view on validation failure.</returns>
    [HttpPost]
    public Task<IActionResult> Create(int todoListId, TodoTask task)
    {
        ArgumentNullException.ThrowIfNull(task);

        return CreateInternalAsync();

        async Task<IActionResult> CreateInternalAsync()
        {
            if (!this.ModelState.IsValid)
            {
                this.ViewBag.TodoListId = todoListId;
                try
                {
                    this.ViewBag.Assignees = await this.listService.GetCollaboratorsAsync(todoListId);
                }
                catch (HttpRequestException)
                {
                    this.ViewBag.Assignees = new List<CollaboratorDto>();
                }

                return this.View(task);
            }

            this.LogCreatingTask(todoListId);

            await this.taskService.CreateTaskAsync(todoListId, task);
            return this.RedirectToAction(nameof(this.Index), new { todoListId });
        }
    }

    /// <summary>
    /// Displays the task details page.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="returnUrl">Optional return URL for the back button.</param>
    /// <returns>The details view.</returns>
    [HttpGet]
    public async Task<IActionResult> Details(int id, string? returnUrl = null)
    {
        if (!this.ModelState.IsValid)
        {
            return this.NotFound();
        }

        this.LogGettingTaskDetails(id);

        var task = await this.taskService.GetTaskByIdAsync(id);

        this.ViewBag.ReturnUrl = returnUrl;

        return this.View(task);
    }

    /// <summary>
    /// Displays the form for editing an existing task.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <returns>The edit view, or NotFound if the task does not exist.</returns>
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.RedirectToAction(nameof(this.Index));
        }

        var task = await this.taskService.GetTaskByIdAsync(id);

        if (task == null)
        {
            return this.NotFound();
        }

        this.ViewBag.TodoListId = task.TodoListId;
        this.ViewData["PageSubtitle"] = "Modify task properties";

        try
        {
            this.ViewBag.Assignees = await this.listService.GetCollaboratorsAsync(task.TodoListId);
        }
        catch (HttpRequestException)
        {
            this.ViewBag.Assignees = new List<CollaboratorDto>();
        }

        return this.View(task);
    }

    /// <summary>
    /// Updates an existing task.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="task">The updated task data.</param>
    /// <returns>A redirect to the task index on success, or the form view on validation failure.</returns>
    [HttpPost]
    public Task<IActionResult> Edit(int id, TodoTaskWebApiModel task)
    {
        ArgumentNullException.ThrowIfNull(task);

        return EditInternalAsync();

        async Task<IActionResult> EditInternalAsync()
        {
            var originalTask = await this.taskService.GetTaskByIdAsync(id);

            if (originalTask is { Status: TodoTaskStatus.Active } && originalTask.DueDate.Date < DateTime.Today)
            {
                if (originalTask.Status != task.Status)
                {
                    await this.taskService.ChangeTaskStatusAsync(id, task.Status);
                }

                return this.RedirectToAction(nameof(this.Index), new { todoListId = task.TodoListId });
            }

            this.ModelState.Clear();
            if (string.IsNullOrWhiteSpace(task.Title))
            {
                this.ModelState.AddModelError(nameof(task.Title), "Task Title is required.");
            }

            if (task.DueDate.Date <= DateTime.Today)
            {
                this.ModelState.AddModelError(nameof(task.DueDate), "The due date cannot be in the past.");
            }

            if (!this.ModelState.IsValid)
            {
                this.ViewBag.TodoListId = task.TodoListId;
                return this.View(task);
            }

            this.LogUpdatingTask(id);

            await this.taskService.UpdateTaskAsync(id, task);
            return this.RedirectToAction(nameof(this.Index), new { todoListId = task.TodoListId });
        }
    }

    /// <summary>
    /// Displays the confirmation page for deleting a task.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <returns>The delete confirmation view, or NotFound if the task does not exist.</returns>
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.NotFound();
        }

        var task = await this.taskService.GetTaskByIdAsync(id);
        if (task == null)
        {
            return this.NotFound();
        }

        return this.View(task);
    }

    /// <summary>
    /// Deletes a task after confirmation.
    /// </summary>
    /// <param name="id">The task identifier.</param>
    /// <param name="todoListId">The to-do list identifier for redirect.</param>
    /// <returns>A redirect to the task index.</returns>
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id, int todoListId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.RedirectToAction(nameof(this.Index), new { todoListId });
        }

        this.LogDeletingTask(id);

        await this.taskService.DeleteTaskAsync(id);
        return this.RedirectToAction(nameof(this.Index), new { todoListId });
    }

    /// <summary>
    /// Adds a tag to a task.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="tagName">The tag name to add.</param>
    /// <returns>A redirect to the task details page.</returns>
    [HttpPost]
    public Task<IActionResult> AddTag(int taskId, string tagName, string? returnUrl = null)
    {
        ArgumentNullException.ThrowIfNull(tagName);

        return AddTagInternalAsync();

        async Task<IActionResult> AddTagInternalAsync()
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest();
            }

            if (!string.IsNullOrWhiteSpace(tagName))
            {
                this.LogAddingTag(taskId, tagName);
                await this.taskService.AddTagToTaskAsync(taskId, tagName);
            }

            return this.RedirectToAction(nameof(this.Details), new { id = taskId, returnUrl = returnUrl });
        }
    }

    /// <summary>
    /// Removes a tag from a task.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="tagId">The tag identifier to remove.</param>
    /// <returns>A redirect to the task details page.</returns>
    [HttpPost]
    public async Task<IActionResult> RemoveTag(int taskId, int tagId, string? returnUrl = null)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest();
        }

        this.LogRemovingTag(taskId, tagId);
        await this.taskService.RemoveTagFromTaskAsync(taskId, tagId);
        return this.RedirectToAction(nameof(this.Details), new { id = taskId, returnUrl = returnUrl });
    }

    /// <summary>
    /// Adds a comment to a task.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="commentText">The comment text.</param>
    /// <returns>A redirect to the task details page.</returns>
    [HttpPost]
    public Task<IActionResult> AddComment(int taskId, string commentText, string? returnUrl = null)
    {
        ArgumentNullException.ThrowIfNull(commentText);

        return AddCommentInternalAsync();

        async Task<IActionResult> AddCommentInternalAsync()
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest();
            }

            if (!string.IsNullOrWhiteSpace(commentText))
            {
                this.LogAddingComment(taskId);
                var comment = new Comment { Text = commentText };
                await this.taskService.AddCommentToTaskAsync(taskId, comment);
            }

            return this.RedirectToAction(nameof(this.Details), new { id = taskId, returnUrl = returnUrl });
        }
    }

    /// <summary>
    /// Deletes a comment from a task.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="commentId">The comment identifier.</param>
    /// <returns>A redirect to the task details page.</returns>
    [HttpPost]
    public async Task<IActionResult> DeleteComment(int taskId, int commentId, string? returnUrl = null)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest();
        }

        this.LogDeletingComment(taskId, commentId);
        await this.taskService.DeleteCommentAsync(taskId, commentId);
        return this.RedirectToAction(nameof(this.Details), new { id = taskId, returnUrl = returnUrl });
    }

    /// <summary>
    /// Edits an existing comment on a task.
    /// </summary>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="commentId">The comment identifier.</param>
    /// <param name="commentText">The new comment text.</param>
    /// <returns>A redirect to the task details page.</returns>
    [HttpPost]
    public Task<IActionResult> EditComment(int taskId, int commentId, string commentText, string? returnUrl = null)
    {
        ArgumentNullException.ThrowIfNull(commentText);

        return EditCommentInternalAsync();

        async Task<IActionResult> EditCommentInternalAsync()
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest();
            }

            if (!string.IsNullOrWhiteSpace(commentText))
            {
                this.LogUpdatingComment(taskId, commentId);
                var comment = new Comment { Text = commentText };
                await this.taskService.UpdateCommentAsync(taskId, commentId, comment);
            }

            return this.RedirectToAction(nameof(this.Details), new { id = taskId, returnUrl = returnUrl });
        }
    }

    [LoggerMessage(EventId = 201, Level = LogLevel.Information, Message = "Getting tasks for list {TodoListId}")]
    private partial void LogGettingTasksForList(int todoListId);

    [LoggerMessage(EventId = 202, Level = LogLevel.Information, Message = "Creating a new task in list {TodoListId}")]
    private partial void LogCreatingTask(int todoListId);

    [LoggerMessage(EventId = 203, Level = LogLevel.Information, Message = "Getting task details for ID: {Id}")]
    private partial void LogGettingTaskDetails(int id);

    [LoggerMessage(EventId = 204, Level = LogLevel.Information, Message = "Updating task with ID: {Id}")]
    private partial void LogUpdatingTask(int id);

    [LoggerMessage(EventId = 205, Level = LogLevel.Information, Message = "Deleting task with ID: {Id}")]
    private partial void LogDeletingTask(int id);

    [LoggerMessage(EventId = 206, Level = LogLevel.Information, Message = "Adding tag '{TagName}' to task ID: {TaskId}")]
    private partial void LogAddingTag(int taskId, string tagName);

    [LoggerMessage(EventId = 207, Level = LogLevel.Information, Message = "Removing tag ID: {TagId} from task ID: {TaskId}")]
    private partial void LogRemovingTag(int taskId, int tagId);

    [LoggerMessage(EventId = 208, Level = LogLevel.Information, Message = "Adding a comment to task ID: {TaskId}")]
    private partial void LogAddingComment(int taskId);

    [LoggerMessage(EventId = 209, Level = LogLevel.Information, Message = "Deleting comment ID: {CommentId} from task ID: {TaskId}")]
    private partial void LogDeletingComment(int taskId, int commentId);

    [LoggerMessage(EventId = 210, Level = LogLevel.Information, Message = "Updating comment ID: {CommentId} for task ID: {TaskId}")]
    private partial void LogUpdatingComment(int taskId, int commentId);
}
