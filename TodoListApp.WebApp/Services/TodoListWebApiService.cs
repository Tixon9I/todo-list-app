using System.Text;
using System.Text.Json;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services;

/// <summary>
/// Implementation of the WebApi to-do list service.
/// </summary>
public class TodoListWebApiService : ITodoListWebApiService
{
    private readonly HttpClient httpClient;
    private readonly JsonSerializerOptions jsonOptions;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListWebApiService"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client used to send requests to the WebApi.</param>
    public TodoListWebApiService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
        this.jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }

    /// <inheritdoc/>
    public async Task<TodoListWebApiModel?> GetTodoListByIdAsync(int id)
    {
        using var response = await this.httpClient.GetAsync(new Uri($"api/todolist/{id}", UriKind.Relative));
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<TodoListWebApiModel>(content, this.jsonOptions);

        return result!;
    }

    /// <inheritdoc/>
    public Task<IEnumerable<TodoListWebApiModel>> GetTodoListsAsync(PaginationParameters parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);

        return GetTodoListsInternalAsync();

        async Task<IEnumerable<TodoListWebApiModel>> GetTodoListsInternalAsync()
        {
            using var response = await this.httpClient.GetAsync(new Uri($"api/todolist?pageNumber={parameters.PageNumber}&pageSize={parameters.PageSize}", UriKind.Relative));
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<IEnumerable<TodoListWebApiModel>>(content, this.jsonOptions);

            return result ?? new List<TodoListWebApiModel>();
        }
    }

    /// <inheritdoc/>
    public async Task<TodoListWebApiModel> CreateTodoListAsync(TodoList todoList)
    {
        var json = JsonSerializer.Serialize(todoList);

        using var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

        using var response = await this.httpClient.PostAsync(new Uri("api/todolist", UriKind.Relative), stringContent);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<TodoListWebApiModel>(content, this.jsonOptions);

        return result!;
    }

    /// <inheritdoc/>
    public async Task UpdateTodoListAsync(int id, TodoList todoList)
    {
        var json = JsonSerializer.Serialize(todoList);

        using var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

        using var response = await this.httpClient.PutAsync(new Uri($"api/todolist/{id}", UriKind.Relative), stringContent);
        response.EnsureSuccessStatusCode();
    }

    /// <inheritdoc/>
    public async Task DeleteTodoListAsync(int id)
    {
        using var response = await this.httpClient.DeleteAsync(new Uri($"api/todolist/{id}", UriKind.Relative));
        response.EnsureSuccessStatusCode();
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<CollaboratorDto>> GetCollaboratorsAsync(int listId)
    {
        using var response = await this.httpClient.GetAsync(new Uri($"api/todolist/{listId}/collaborators", UriKind.Relative));
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<IEnumerable<CollaboratorDto>>(content, this.jsonOptions);

        return result ?? new List<CollaboratorDto>();
    }

    /// <inheritdoc/>
    public async Task AddCollaboratorAsync(int listId, CollaboratorDto collaborator)
    {
        var json = JsonSerializer.Serialize(collaborator);
        using var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

        using var response = await this.httpClient.PostAsync(new Uri($"api/todolist/{listId}/collaborators", UriKind.Relative), stringContent);
        response.EnsureSuccessStatusCode();
    }

    /// <inheritdoc/>
    public async Task RemoveCollaboratorAsync(int listId, string userId)
    {
        using var response = await this.httpClient.DeleteAsync(new Uri($"api/todolist/{listId}/collaborators/{userId}", UriKind.Relative));
        response.EnsureSuccessStatusCode();
    }
}
