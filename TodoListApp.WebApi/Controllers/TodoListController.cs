using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.Identity.DataAccess.Repositories;
using TodoListApp.Services.Interfaces;
using TodoListApp.Todo.DataAccess.Filters;
using TodoListApp.WebApi.Helpers;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.WebApi.Controllers;

/// <summary>
/// API controller for managing to-do lists, including CRUD operations and collaborator management.
/// </summary>
[Authorize]
[ApiController]
[Route("api/[controller]")]
public partial class TodoListController : ControllerBase
{
    private readonly ITodoListDatabaseService todoListService;
    private readonly IAuthRepository authRepository;
    private readonly ILogger<TodoListController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListController"/> class.
    /// </summary>
    /// <param name="todoListService">The to-do list database service.</param>
    /// <param name="authRepository">The authentication repository for user lookup.</param>
    /// <param name="logger">The logger instance.</param>
    public TodoListController(
        ITodoListDatabaseService todoListService,
        IAuthRepository authRepository,
        ILogger<TodoListController> logger)
    {
        this.todoListService = todoListService;
        this.authRepository = authRepository;
        this.logger = logger;
    }

    /// <summary>
    /// Gets a to-do list by its identifier.
    /// </summary>
    /// <param name="id">The to-do list identifier.</param>
    /// <returns>The to-do list details.</returns>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        this.LogGettingListById(id);

        var currentUserId = this.GetCurrentUserId();
        var todoList = await this.todoListService.GetTodoListByIdAsync(id, currentUserId);

        return this.Ok(todoList);
    }

    /// <summary>
    /// Gets all to-do lists accessible to the current user with pagination.
    /// </summary>
    /// <param name="pagination">Pagination parameters.</param>
    /// <returns>A paginated collection of to-do lists.</returns>
    [HttpGet]
    public Task<ActionResult<IEnumerable<TodoListModel>>> GetAll(
        [FromQuery] PaginationParameters pagination)
    {
        ArgumentNullException.ThrowIfNull(pagination);

        return GetAllInternalAsync();

        async Task<ActionResult<IEnumerable<TodoListModel>>> GetAllInternalAsync()
        {
            var (validPageNumber, validPageSize) = PaginationHelper.GetValidPagination(pagination.PageNumber, pagination.PageSize);
            pagination.PageNumber = validPageNumber;
            pagination.PageSize = validPageSize;

            this.LogGettingAllTodoLists(validPageNumber, validPageSize);

            var currentUserId = this.GetCurrentUserId();

            var lists = await this.todoListService.GetAllAsync(currentUserId, pagination);
            return this.Ok(lists);
        }
    }

    /// <summary>
    /// Creates a new to-do list.
    /// </summary>
    /// <param name="todoList">The to-do list data.</param>
    /// <returns>The created to-do list.</returns>
    [HttpPost]
    public async Task<ActionResult<TodoListModel>> Create([FromBody] TodoList todoList)
    {
        this.LogCreatingTodoList();

        var currentUserId = this.GetCurrentUserId();

        var createdList = await this.todoListService.AddAsync(todoList, currentUserId);
        return this.StatusCode(201, createdList);
    }

    /// <summary>
    /// Updates an existing to-do list.
    /// </summary>
    /// <param name="id">The to-do list identifier.</param>
    /// <param name="todoList">The updated to-do list data.</param>
    /// <returns>No content on success.</returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] TodoList todoList)
    {
        this.LogUpdatingTodoList(id);

        var currentUserId = this.GetCurrentUserId();
        await this.todoListService.UpdateAsync(id, todoList, currentUserId);

        return this.NoContent();
    }

    /// <summary>
    /// Deletes a to-do list.
    /// </summary>
    /// <param name="id">The to-do list identifier.</param>
    /// <returns>No content on success.</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        this.LogDeletingTodoList(id);

        var currentUserId = this.GetCurrentUserId();
        await this.todoListService.DeleteAsync(id, currentUserId);

        return this.NoContent();
    }

    /// <summary>
    /// Gets all collaborators for a to-do list, including the owner.
    /// </summary>
    /// <param name="id">The to-do list identifier.</param>
    /// <returns>A collection of collaborators with their roles.</returns>
    [HttpGet("{id}/collaborators")]
    public async Task<ActionResult<IEnumerable<CollaboratorDto>>> GetCollaborators(int id)
    {
        var currentUserId = this.GetCurrentUserId();

        var collaborators = (await this.todoListService.GetCollaboratorsAsync(id, currentUserId)).ToList();
        var listDetails = await this.todoListService.GetTodoListByIdAsync(id, currentUserId);

        var listWithOwner = new List<CollaboratorDto>();

        var owner = await this.authRepository.FindUserByIdAsync(listDetails.OwnerId);
        listWithOwner.Add(new CollaboratorDto
        {
            UserId = owner?.Email ?? listDetails.OwnerId,
            Role = "Owner",
        });

        foreach (var collab in collaborators)
        {
            var user = await this.authRepository.FindUserByIdAsync(collab.UserId);
            if (user != null && !string.IsNullOrEmpty(user.Email))
            {
                collab.UserId = user.Email;
            }

            listWithOwner.Add(collab);
        }

        return this.Ok(listWithOwner);
    }

    /// <summary>
    /// Adds a collaborator to a to-do list.
    /// </summary>
    /// <param name="id">The to-do list identifier.</param>
    /// <param name="collaboratorDto">The collaborator data with email and role.</param>
    /// <returns>No content on success.</returns>
    [HttpPost("{id}/collaborators")]
    public Task<IActionResult> AddCollaborator(int id, [FromBody] CollaboratorDto collaboratorDto)
    {
        ArgumentNullException.ThrowIfNull(collaboratorDto);

        return AddCollaboratorInternalAsync();

        async Task<IActionResult> AddCollaboratorInternalAsync()
        {
            if (!this.ModelState.IsValid)
            {
                return this.BadRequest(this.ModelState);
            }

            var currentUserId = this.GetCurrentUserId();

            var targetUser = await this.authRepository.FindUserByEmailAsync(collaboratorDto.UserId);
            if (targetUser == null)
            {
                return this.NotFound(new { message = "User with this email not found." });
            }

            collaboratorDto.UserId = targetUser.Id;

            await this.todoListService.AddCollaboratorAsync(id, collaboratorDto, currentUserId);

            return this.NoContent();
        }
    }

    /// <summary>
    /// Removes a collaborator from a to-do list.
    /// </summary>
    /// <param name="id">The to-do list identifier.</param>
    /// <param name="userId">The user identifier or email of the collaborator to remove.</param>
    /// <returns>No content on success.</returns>
    [HttpDelete("{id}/collaborators/{userId}")]
    public async Task<IActionResult> RemoveCollaborator(int id, string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return this.BadRequest(new { message = "User ID cannot be empty." });
        }

        var currentUserId = this.GetCurrentUserId();

        if (userId.Contains('@', StringComparison.OrdinalIgnoreCase))
        {
            var targetUser = await this.authRepository.FindUserByEmailAsync(userId);
            if (targetUser != null)
            {
                userId = targetUser.Id;
            }
        }

        await this.todoListService.RemoveCollaboratorAsync(id, userId, currentUserId);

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
