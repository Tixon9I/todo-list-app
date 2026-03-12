using System.ComponentModel.DataAnnotations;

namespace TodoListApp.Todo.DataAccess.Entities;

public class TodoListEntity : BaseEntity
{
    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public ICollection<TodoTaskEntity> TodoTasks { get; private set; } = new List<TodoTaskEntity>();
}
