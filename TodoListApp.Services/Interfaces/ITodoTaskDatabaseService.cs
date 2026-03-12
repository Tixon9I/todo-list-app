using TodoListApp.Todo.DataAccess.Enums;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.Interfaces;

public interface ITodoTaskDatabaseService
{
    Task<TodoTaskModel> AddAsync(int todoListId, TodoTask taskDto, string currentUserId);

    Task<IEnumerable<TodoTaskModel>> GetAllByListIdAsync(int todoListId, PaginationParameters parameters);

    Task<TodoTaskModel?> GetByIdAsync(int id);

    Task DeleteAsync(int id);

    Task UpdateAsync(int id, TodoTask taskDto);

    Task ChangeStatusAsync(int id, TodoListApp.Todo.DataAccess.Enums.TaskStatus newStatus);

    Task<IEnumerable<TodoTaskModel>> GetAssignedTasksAsync(
        string userId,
        PaginationParameters parameters,
        TodoListApp.Todo.DataAccess.Enums.TaskStatus? statusFilter = null,
        TaskSortOption? sortBy = null);

    Task<IEnumerable<TodoTaskModel>> SearchTasksAsync(
        string userId,
        TaskSearchParameters parameters);

    Task AddTagToTaskAsync(int taskId, string tagName);

    Task RemoveTagFromTaskAsync(int taskId, int tagId);

    Task<CommentModel> AddCommentToTaskAsync(int taskId, Comment commentDto);

    Task<CommentModel> UpdateCommentAsync(int taskId, int commentId, Comment commentDto);

    Task RemoveCommentFromTaskAsync(int taskId, int commentId);
}
