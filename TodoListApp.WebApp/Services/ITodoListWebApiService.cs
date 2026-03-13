using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Services;

public interface ITodoListWebApiService
{
    Task<TodoListWebApiModel?> GetTodoListByIdAsync(int id);

    Task<IEnumerable<TodoListWebApiModel>> GetTodoListsAsync(PaginationParameters parameters);

    Task<TodoListWebApiModel> CreateTodoListAsync(TodoList todoList);

    Task UpdateTodoListAsync(int id, TodoList todoList);

    Task DeleteTodoListAsync(int id);
}
