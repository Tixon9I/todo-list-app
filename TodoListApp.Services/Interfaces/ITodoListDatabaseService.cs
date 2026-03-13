using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.Interfaces;

public interface ITodoListDatabaseService
{
    Task<TodoListModel> GetTodoListByIdAsync(int id);

    Task<IEnumerable<TodoListModel>> GetAllAsync(PaginationParameters parameters);

    Task<TodoListModel> AddAsync(TodoList todoList);

    Task DeleteAsync(int id);

    Task UpdateAsync(int id, TodoList todoList);
}
