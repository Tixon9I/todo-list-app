using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services;

/// <summary>
/// Interface for WebApp to-do list service that communicates with the WebApi.
/// </summary>
public interface ITodoListWebApiService
{
    /// <summary>
    /// Gets a to-do list by its identifier from the WebApi.
    /// </summary>
    /// <param name="id">The to-do list identifier.</param>
    /// <returns>The to-do list view model, or null if not found.</returns>
    Task<TodoListWebApiModel?> GetTodoListByIdAsync(int id);

    /// <summary>
    /// Gets a paginated collection of to-do lists from the WebApi.
    /// </summary>
    /// <param name="parameters">Pagination parameters.</param>
    /// <returns>A collection of to-do list view models.</returns>
    Task<IEnumerable<TodoListWebApiModel>> GetTodoListsAsync(PaginationParameters parameters);

    /// <summary>
    /// Creates a new to-do list via the WebApi.
    /// </summary>
    /// <param name="todoList">The to-do list data.</param>
    /// <returns>The created to-do list view model.</returns>
    Task<TodoListWebApiModel> CreateTodoListAsync(TodoList todoList);

    /// <summary>
    /// Updates an existing to-do list via the WebApi.
    /// </summary>
    /// <param name="id">The to-do list identifier.</param>
    /// <param name="todoList">The updated to-do list data.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpdateTodoListAsync(int id, TodoList todoList);

    /// <summary>
    /// Deletes a to-do list via the WebApi.
    /// </summary>
    /// <param name="id">The to-do list identifier.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task DeleteTodoListAsync(int id);

    /// <summary>
    /// Gets the collaborators for a to-do list from the WebApi.
    /// </summary>
    /// <param name="listId">The to-do list identifier.</param>
    /// <returns>A collection of collaborator DTOs.</returns>
    Task<IEnumerable<CollaboratorDto>> GetCollaboratorsAsync(int listId);

    /// <summary>
    /// Adds a collaborator to a to-do list via the WebApi.
    /// </summary>
    /// <param name="listId">The to-do list identifier.</param>
    /// <param name="collaborator">The collaborator data.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task AddCollaboratorAsync(int listId, CollaboratorDto collaborator);

    /// <summary>
    /// Removes a collaborator from a to-do list via the WebApi.
    /// </summary>
    /// <param name="listId">The to-do list identifier.</param>
    /// <param name="userId">The collaborator user identifier.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task RemoveCollaboratorAsync(int listId, string userId);
}
