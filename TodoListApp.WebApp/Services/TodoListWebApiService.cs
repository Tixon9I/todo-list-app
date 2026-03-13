using System.Text;
using System.Text.Json;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services;

public class TodoListWebApiService : ITodoListWebApiService
{
    private readonly HttpClient httpClient;
    private readonly JsonSerializerOptions jsonOptions;

    public TodoListWebApiService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
        this.jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }

    public async Task<TodoListWebApiModel?> GetTodoListByIdAsync(int id)
    {
        using var response = await this.httpClient.GetAsync(new Uri($"api/todolist/{id}", UriKind.Relative));
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<TodoListWebApiModel>(content, this.jsonOptions);

        return result!;
    }

    public async Task<IEnumerable<TodoListWebApiModel>> GetTodoListsAsync(PaginationParameters parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);

        using var response = await this.httpClient.GetAsync(new Uri($"api/todolist?pageNumber={parameters.PageNumber}&pageSize={parameters.PageSize}", UriKind.Relative));
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<IEnumerable<TodoListWebApiModel>>(content, this.jsonOptions);

        return result ?? new List<TodoListWebApiModel>();
    }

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

    public async Task UpdateTodoListAsync(int id, TodoList todoList)
    {
        var json = JsonSerializer.Serialize(todoList);

        using var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

        using var response = await this.httpClient.PutAsync(new Uri($"api/todolist/{id}", UriKind.Relative), stringContent);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteTodoListAsync(int id)
    {
        using var response = await this.httpClient.DeleteAsync(new Uri($"api/todolist/{id}", UriKind.Relative));
        response.EnsureSuccessStatusCode();
    }
}
