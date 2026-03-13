using System.Text;
using System.Text.Json;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services;

public class TodoTaskWebApiService : ITodoTaskWebApiService
{
    private readonly HttpClient httpClient;
    private readonly JsonSerializerOptions jsonOptions;

    public TodoTaskWebApiService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
        this.jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        };

        this.jsonOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    }

    public async Task<IEnumerable<TodoTaskWebApiModel>> GetTasksByTodoListIdAsync(int todoListId, PaginationParameters parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);

        var url = $"api/todotask/list/{todoListId}?pageNumber={parameters.PageNumber}&pageSize={parameters.PageSize}";

        using var response = await this.httpClient.GetAsync(new Uri(url, UriKind.Relative));
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<IEnumerable<TodoTaskWebApiModel>>(content, this.jsonOptions);

        return result ?? new List<TodoTaskWebApiModel>();
    }

    public async Task<TodoTaskWebApiModel?> GetTaskByIdAsync(int id)
    {
        using var response = await this.httpClient.GetAsync(new Uri($"api/todotask/{id}", UriKind.Relative));
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<TodoTaskWebApiModel>(content, this.jsonOptions) !;
    }

    public async Task<TodoTaskWebApiModel> CreateTaskAsync(int todoListId, TodoTask task)
    {
        var json = JsonSerializer.Serialize(task);

        using var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

        using var response = await this.httpClient.PostAsync(new Uri($"api/todotask/list/{todoListId}", UriKind.Relative), stringContent);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<TodoTaskWebApiModel>(content, this.jsonOptions) !;
    }

    public async Task UpdateTaskAsync(int id, TodoTask task)
    {
        ArgumentNullException.ThrowIfNull(task);

        var json = JsonSerializer.Serialize(task);

        using var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

        using var response = await this.httpClient.PutAsync(new Uri($"api/todotask/{id}", UriKind.Relative), stringContent);
        response.EnsureSuccessStatusCode();

        using var statusResponse = await this.httpClient.PatchAsync(new Uri($"api/todotask/{id}/status?newStatus={task.Status}", UriKind.Relative), null);
        statusResponse.EnsureSuccessStatusCode();
    }

    public async Task DeleteTaskAsync(int id)
    {
        using var response = await this.httpClient.DeleteAsync(new Uri($"api/todotask/{id}", UriKind.Relative));
        response.EnsureSuccessStatusCode();
    }

    public async Task<IEnumerable<TodoTaskWebApiModel>> GetAssignedTasksAsync(string userId, PaginationParameters parameters, TodoTaskStatus? statusFilter = null, TaskSortOption? sortBy = null)
    {
        ArgumentNullException.ThrowIfNull(parameters);

        var url = $"api/todotask/assigned?userId={userId}&pageNumber={parameters.PageNumber}&pageSize={parameters.PageSize}";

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

    public async Task ChangeTaskStatusAsync(int id, TodoTaskStatus newStatus)
    {
        using var response = await this.httpClient.PatchAsync(new Uri($"api/todotask/{id}/status?newStatus={newStatus}", UriKind.Relative), null);
        response.EnsureSuccessStatusCode();
    }
}
