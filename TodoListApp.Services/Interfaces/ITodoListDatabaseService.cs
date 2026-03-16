using TodoListApp.Todo.DataAccess.Filters;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.Interfaces;

/// <summary>
/// Service interface for to-do list database operations.
/// </summary>
public interface ITodoListDatabaseService
{
    /// <summary>
    /// Gets a to-do list by its identifier.
    /// </summary>
    /// <param name="id">The to-do list identifier.</param>
    /// <param name="currentUserId">The current user identifier.</param>
    /// <returns>The to-do list model.</returns>
    Task<TodoListModel> GetTodoListByIdAsync(int id, string currentUserId);

    /// <summary>
    /// Gets all to-do lists accessible to a user with pagination.
    /// </summary>
    /// <param name="userId">The user identifier.</param>
    /// <param name="parameters">Pagination parameters.</param>
    /// <returns>A collection of to-do list models.</returns>
    Task<IEnumerable<TodoListModel>> GetAllAsync(string userId, PaginationParameters parameters);

    /// <summary>
    /// Creates a new to-do list.
    /// </summary>
    /// <param name="todoList">The to-do list data.</param>
    /// <param name="ownerId">The owner user identifier.</param>
    /// <returns>The created to-do list model.</returns>
    Task<TodoListModel> AddAsync(TodoList todoList, string ownerId);

    /// <summary>
    /// Deletes a to-do list by its identifier.
    /// </summary>
    /// <param name="id">The to-do list identifier.</param>
    /// <param name="currentUserId">The current user identifier.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task DeleteAsync(int id, string currentUserId);

    /// <summary>
    /// Updates a to-do list with new data.
    /// </summary>
    /// <param name="id">The to-do list identifier.</param>
    /// <param name="todoList">The updated to-do list data.</param>
    /// <param name="currentUserId">The current user identifier.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpdateAsync(int id, TodoList todoList, string currentUserId);

    /// <summary>
    /// Gets collaborators for a to-do list.
    /// </summary>
    /// <param name="listId">The to-do list identifier.</param>
    /// <param name="currentUserId">The current user identifier.</param>
    /// <returns>A collection of collaborator DTOs.</returns>
    Task<IEnumerable<CollaboratorDto>> GetCollaboratorsAsync(int listId, string currentUserId);

    /// <summary>
    /// Adds a collaborator to a to-do list.
    /// </summary>
    /// <param name="listId">The to-do list identifier.</param>
    /// <param name="collaborator">The collaborator data.</param>
    /// <param name="currentUserId">The current user identifier.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task AddCollaboratorAsync(int listId, CollaboratorDto collaborator, string currentUserId);

    /// <summary>
    /// Removes a collaborator from a to-do list.
    /// </summary>
    /// <param name="listId">The to-do list identifier.</param>
    /// <param name="collaboratorId">The collaborator user identifier.</param>
    /// <param name="currentUserId">The current user identifier.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task RemoveCollaboratorAsync(int listId, string collaboratorId, string currentUserId);
}
