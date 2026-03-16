using System.Text;
using System.Text.Json;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services;

/// <summary>
/// Implementation of the WebApi to-do task service.
/// </summary>
public class TodoTaskWebApiService : ITodoTaskWebApiService
{
    private const string ApplicationJsonMediaType = "application/json";
    private readonly HttpClient httpClient;
    private readonly JsonSerializerOptions jsonOptions;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskWebApiService"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client.</param>
    public TodoTaskWebApiService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
        this.jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        };

        this.jsonOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    }

    /// <inheritdoc/>
    public Task<IEnumerable<TodoTaskWebApiModel>> GetTasksByTodoListIdAsync(int todoListId, PaginationParameters parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);

        return GetTasksByTodoListIdInternalAsync();

        async Task<IEnumerable<TodoTaskWebApiModel>> GetTasksByTodoListIdInternalAsync()
        {
            var url = $"api/todotask/list/{todoListId}?pageNumber={parameters.PageNumber}&pageSize={parameters.PageSize}";

            using var response = await this.httpClient.GetAsync(new Uri(url, UriKind.Relative));
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<IEnumerable<TodoTaskWebApiModel>>(content, this.jsonOptions);

            return result ?? new List<TodoTaskWebApiModel>();
        }
    }

    /// <inheritdoc/>
    public async Task<TodoTaskWebApiModel?> GetTaskByIdAsync(int id)
    {
        using var response = await this.httpClient.GetAsync(new Uri($"api/todotask/{id}", UriKind.Relative));
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<TodoTaskWebApiModel>(content, this.jsonOptions) !;
    }

    /// <inheritdoc/>
    public async Task<TodoTaskWebApiModel> CreateTaskAsync(int todoListId, TodoTask task)
    {
        var json = JsonSerializer.Serialize(task);

        using var stringContent = new StringContent(json, Encoding.UTF8, ApplicationJsonMediaType);

        using var response = await this.httpClient.PostAsync(new Uri($"api/todotask/list/{todoListId}", UriKind.Relative), stringContent);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<TodoTaskWebApiModel>(content, this.jsonOptions) !;
    }

    /// <inheritdoc/>
    public Task UpdateTaskAsync(int id, TodoTask task)
    {
        ArgumentNullException.ThrowIfNull(task);

        return UpdateTaskInternalAsync();

        async Task UpdateTaskInternalAsync()
        {
            var json = JsonSerializer.Serialize(task);

            using var stringContent = new StringContent(json, Encoding.UTF8, ApplicationJsonMediaType);

            using var response = await this.httpClient.PutAsync(new Uri($"api/todotask/{id}", UriKind.Relative), stringContent);
            response.EnsureSuccessStatusCode();

            using var statusResponse = await this.httpClient.PatchAsync(new Uri($"api/todotask/{id}/status?newStatus={task.Status}", UriKind.Relative), null);
            statusResponse.EnsureSuccessStatusCode();
        }
    }

    /// <inheritdoc/>
    public async Task DeleteTaskAsync(int id)
    {
        using var response = await this.httpClient.DeleteAsync(new Uri($"api/todotask/{id}", UriKind.Relative));
        response.EnsureSuccessStatusCode();
    }

    /// <inheritdoc/>
    public Task<IEnumerable<TodoTaskWebApiModel>> GetAssignedTasksAsync(PaginationParameters parameters, TodoTaskStatus? statusFilter = null, TaskSortOption? sortBy = null)
    {
        ArgumentNullException.ThrowIfNull(parameters);

        return GetAssignedTasksInternalAsync();

        async Task<IEnumerable<TodoTaskWebApiModel>> GetAssignedTasksInternalAsync()
        {
            var url = $"api/todotask/assigned?pageNumber={parameters.PageNumber}&pageSize={parameters.PageSize}";

            if (statusFilter.HasValue)
            {
                url += $"&statusFilter={statusFilter.Value}";
            }

            if (sortBy.HasValue)
            {
                url += $"&sortBy={sortBy.Value}";
            }

            using var response = await this.httpClient.GetAsync(new Uri(url, UriKind.Relative));
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<IEnumerable<TodoTaskWebApiModel>>(content, this.jsonOptions);

            return result ?? new List<TodoTaskWebApiModel>();
        }
    }

    /// <inheritdoc/>
    public async Task ChangeTaskStatusAsync(int id, TodoTaskStatus newStatus)
    {
        using var response = await this.httpClient.PatchAsync(new Uri($"api/todotask/{id}/status?newStatus={newStatus}", UriKind.Relative), null);
        response.EnsureSuccessStatusCode();
    }

    /// <inheritdoc/>
    public async Task AddTagToTaskAsync(int taskId, string tagName)
    {
        using var response = await this.httpClient.PostAsync(
            new Uri($"api/todotask/{taskId}/tags?tagName={Uri.EscapeDataString(tagName)}", UriKind.Relative),
            null);

        response.EnsureSuccessStatusCode();
    }

    /// <inheritdoc/>
    public async Task RemoveTagFromTaskAsync(int taskId, int tagId)
    {
        using var response = await this.httpClient.DeleteAsync(
            new Uri($"api/todotask/{taskId}/tags/{tagId}", UriKind.Relative));

        response.EnsureSuccessStatusCode();
    }

    /// <inheritdoc/>
    public Task AddCommentToTaskAsync(int taskId, Comment commentDto)
    {
        ArgumentNullException.ThrowIfNull(commentDto);

        return AddCommentToTaskInternalAsync();

        async Task AddCommentToTaskInternalAsync()
        {
            var json = JsonSerializer.Serialize(commentDto);
            using var stringContent = new StringContent(json, Encoding.UTF8, ApplicationJsonMediaType);

            using var response = await this.httpClient.PostAsync(
                new Uri($"api/todotask/{taskId}/comments", UriKind.Relative),
                stringContent);

            response.EnsureSuccessStatusCode();
        }
    }

    /// <inheritdoc/>
    public Task UpdateCommentAsync(int taskId, int commentId, Comment commentDto)
    {
        ArgumentNullException.ThrowIfNull(commentDto);

        return UpdateCommentInternalAsync();

        async Task UpdateCommentInternalAsync()
        {
            var json = JsonSerializer.Serialize(commentDto);
            using var stringContent = new StringContent(json, Encoding.UTF8, ApplicationJsonMediaType);

            using var response = await this.httpClient.PutAsync(
                new Uri($"api/todotask/{taskId}/comments/{commentId}", UriKind.Relative),
                stringContent);

            response.EnsureSuccessStatusCode();
        }
    }

    /// <inheritdoc/>
    public async Task DeleteCommentAsync(int taskId, int commentId)
    {
        using var response = await this.httpClient.DeleteAsync(
            new Uri($"api/todotask/{taskId}/comments/{commentId}", UriKind.Relative));

        response.EnsureSuccessStatusCode();
    }

    /// <inheritdoc/>
    public Task<IEnumerable<TodoTaskWebApiModel>> SearchTasksAsync(TaskSearchParameters parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);

        return SearchTasksInternalAsync();

        async Task<IEnumerable<TodoTaskWebApiModel>> SearchTasksInternalAsync()
        {
            var url = $"api/todotask/search?pageNumber={parameters.PageNumber}&pageSize={parameters.PageSize}";

            if (!string.IsNullOrWhiteSpace(parameters.Title))
            {
                url += $"&title={Uri.EscapeDataString(parameters.Title)}";
            }

            if (parameters.CreationDate.HasValue)
            {
                url += $"&creationDate={parameters.CreationDate.Value:yyyy-MM-dd}";
            }

            if (parameters.DueDate.HasValue)
            {
                url += $"&dueDate={parameters.DueDate.Value:yyyy-MM-dd}";
            }

            if (!string.IsNullOrWhiteSpace(parameters.TagName))
            {
                url += $"&tagName={Uri.EscapeDataString(parameters.TagName)}";
            }

            using var response = await this.httpClient.GetAsync(new Uri(url, UriKind.Relative));
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<IEnumerable<TodoTaskWebApiModel>>(content, this.jsonOptions);

            return result ?? new List<TodoTaskWebApiModel>();
        }
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<TagModel>> GetAllTagsAsync()
    {
        using var response = await this.httpClient.GetAsync(new Uri("api/tag", UriKind.Relative));
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<IEnumerable<TagModel>>(content, this.jsonOptions);

        return result ?? new List<TagModel>();
    }
}
