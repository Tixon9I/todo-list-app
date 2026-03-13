using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Helpers;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public partial class TodoListController : ControllerBase
{
    private readonly ITodoListDatabaseService todoListService;
    private readonly ILogger<TodoListController> logger;

    public TodoListController(ITodoListDatabaseService todoListService, ILogger<TodoListController> logger)
    {
        this.todoListService = todoListService;
        this.logger = logger;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        this.LogGettingListById(id);
        var todoList = await this.todoListService.GetTodoListByIdAsync(id);
        return this.Ok(todoList);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoListModel>>> GetAll(
        [FromQuery] PaginationParameters pagination)
    {
        ArgumentNullException.ThrowIfNull(pagination);
        var (validPageNumber, validPageSize) = PaginationHelper.GetValidPagination(pagination.PageNumber, pagination.PageSize);
        pagination.PageNumber = validPageNumber;
        pagination.PageSize = validPageSize;

        this.LogGettingAllTodoLists(validPageNumber, validPageSize);

        var lists = await this.todoListService.GetAllAsync(pagination);
        return this.Ok(lists);
    }

    [HttpPost]
    public async Task<ActionResult<TodoListModel>> Create([FromBody] TodoList todoList)
    {
        this.LogCreatingTodoList();

        var createdList = await this.todoListService.AddAsync(todoList);
        return this.StatusCode(201, createdList);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] TodoList todoList)
    {
        this.LogUpdatingTodoList(id);

        await this.todoListService.UpdateAsync(id, todoList);
        return this.NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        this.LogDeletingTodoList(id);

        await this.todoListService.DeleteAsync(id);
        return this.NoContent();
    }

    [LoggerMessage(EventId = 101, Level = LogLevel.Information, Message = "Getting all todo lists. Page: {PageNumber}, Size: {PageSize}")]
    private partial void LogGettingAllTodoLists(int pageNumber, int pageSize);

    [LoggerMessage(EventId = 102, Level = LogLevel.Information, Message = "Creating a new todo list.")]
    private partial void LogCreatingTodoList();

    [LoggerMessage(EventId = 103, Level = LogLevel.Information, Message = "Updating todo list with ID: {Id}")]
    private partial void LogUpdatingTodoList(int id);

    [LoggerMessage(EventId = 104, Level = LogLevel.Information, Message = "Deleting todo list with ID: {Id}")]
    private partial void LogDeletingTodoList(int id);

    [LoggerMessage(EventId = 105, Level = LogLevel.Information, Message = "Getting task by ID: {Id}")]
    private partial void LogGettingListById(int id);
}
