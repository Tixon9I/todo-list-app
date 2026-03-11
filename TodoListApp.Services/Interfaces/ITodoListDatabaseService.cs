using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.Interfaces;

public interface ITodoListDatabaseService
{
    Task<IEnumerable<TodoListModel>> GetAllAsync(int pageNumber = 1, int pageSize = 10);

    Task<TodoListModel> AddAsync(TodoList todoList);

    Task DeleteAsync(int id);

    Task UpdateAsync(int id, TodoList todoList);
}
