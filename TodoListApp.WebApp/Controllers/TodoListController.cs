using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services;

namespace TodoListApp.WebApp.Controllers;

/// <summary>
/// Controller for managing to-do lists (view, create, edit, delete).
/// </summary>
[Authorize]
public partial class TodoListController : Controller
{
    private readonly ITodoListWebApiService todoListService;
    private readonly ILogger<TodoListController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListController"/> class.
    /// </summary>
    /// <param name="todoListService">The to-do list API service.</param>
    /// <param name="logger">The logger instance.</param>
    public TodoListController(ITodoListWebApiService todoListService, ILogger<TodoListController> logger)
    {
        ArgumentNullException.ThrowIfNull(todoListService);
        ArgumentNullException.ThrowIfNull(logger);
        this.todoListService = todoListService;
        this.logger = logger;
    }

    /// <summary>
    /// Displays a paginated list of to-do lists owned by or accessible to the current user.
    /// </summary>
    /// <param name="parameters">Pagination parameters.</param>
    /// <returns>The index view with to-do lists.</returns>
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] PaginationParameters parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);

        return IndexInternalAsync();

        async Task<IActionResult> IndexInternalAsync()
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(new List<TodoListWebApiModel>());
            }

            parameters.PageSize = 9;

            this.LogGettingTodoLists(parameters.PageNumber, parameters.PageSize);

            var todoLists = await this.todoListService.GetTodoListsAsync(parameters);

            this.ViewBag.CurrentPage = parameters.PageNumber;
            this.ViewBag.PageSize = parameters.PageSize;

            return this.View(todoLists);
        }
    }

    /// <summary>
    /// Displays the form for creating a new to-do list.
    /// </summary>
    /// <returns>The create view.</returns>
    [HttpGet]
    public IActionResult Create()
    {
        return this.View();
    }

    /// <summary>
    /// Creates a new to-do list.
    /// </summary>
    /// <param name="todoList">The to-do list data.</param>
    /// <returns>A redirect to the index on success, or the form view on validation failure.</returns>
    [HttpPost]
    public Task<IActionResult> Create(TodoList todoList)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        return CreateInternalAsync();

        async Task<IActionResult> CreateInternalAsync()
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(todoList);
            }

            this.LogCreatingTodoList();

            await this.todoListService.CreateTodoListAsync(todoList);

            return this.RedirectToAction(nameof(this.Index));
        }
    }

    /// <summary>
    /// Displays the form for editing an existing to-do list.
    /// </summary>
    /// <param name="id">The to-do list identifier.</param>
    /// <returns>The edit view, or NotFound if the list does not exist.</returns>
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.NotFound();
        }

        var todoList = await this.todoListService.GetTodoListByIdAsync(id);

        if (todoList == null)
        {
            return this.NotFound();
        }

        this.ViewData["Title"] = "Edit List Settings";

        return this.View(todoList);
    }

    /// <summary>
    /// Updates an existing to-do list.
    /// </summary>
    /// <param name="id">The to-do list identifier.</param>
    /// <param name="todoList">The updated to-do list data.</param>
    /// <returns>A redirect to the index on success, or the form view on validation failure.</returns>
    [HttpPost]
    public Task<IActionResult> Edit(int id, TodoListWebApiModel todoList)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        return EditInternalAsync();

        async Task<IActionResult> EditInternalAsync()
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(todoList);
            }

            this.LogUpdatingTodoList(id);

            await this.todoListService.UpdateTodoListAsync(id, todoList);
            return this.RedirectToAction(nameof(this.Index));
        }
    }

    /// <summary>
    /// Displays the confirmation page for deleting a to-do list.
    /// </summary>
    /// <param name="id">The to-do list identifier.</param>
    /// <returns>The delete confirmation view, or NotFound if the list does not exist.</returns>
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.NotFound();
        }

        var todoList = await this.todoListService.GetTodoListByIdAsync(id);

        if (todoList == null)
        {
            return this.NotFound();
        }

        this.ViewData["ActionName"] = "Delete Confirmation";

        return this.View(todoList);
    }

    /// <summary>
    /// Deletes a to-do list after confirmation.
    /// </summary>
    /// <param name="id">The to-do list identifier.</param>
    /// <returns>A redirect to the index.</returns>
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.RedirectToAction(nameof(this.Index));
        }

        this.LogDeletingTodoList(id);

        await this.todoListService.DeleteTodoListAsync(id);
        return this.RedirectToAction(nameof(this.Index));
    }

    [LoggerMessage(EventId = 101, Level = LogLevel.Information, Message = "Getting all todo lists. Page: {PageNumber}, Size: {PageSize}")]
    private partial void LogGettingTodoLists(int pageNumber, int pageSize);

    [LoggerMessage(EventId = 102, Level = LogLevel.Information, Message = "Creating a new todo list.")]
    private partial void LogCreatingTodoList();

    [LoggerMessage(EventId = 103, Level = LogLevel.Information, Message = "Updating todo list with ID: {Id}")]
    private partial void LogUpdatingTodoList(int id);

    [LoggerMessage(EventId = 104, Level = LogLevel.Information, Message = "Deleting todo list with ID: {Id}")]
    private partial void LogDeletingTodoList(int id);
}
