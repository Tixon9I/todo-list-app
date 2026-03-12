using System.ComponentModel.DataAnnotations;
using TaskStatus = TodoListApp.Todo.DataAccess.Enums.TaskStatus;

namespace TodoListApp.Todo.DataAccess.Entities;

public class TodoTaskEntity : BaseEntity
{
    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }

    public DateTime CreatedDate { get; set; }

    public TaskStatus Status { get; set; } = TaskStatus.Active;

    public string? AssignedToUserId { get; set; }

    public int TodoListId { get; set; }

    public TodoListEntity TodoList { get; set; } = null!;

    public ICollection<TagEntity> Tags { get; private set; } = new List<TagEntity>();

    public ICollection<CommentEntity> Comments { get; private set; } = new List<CommentEntity>();
}
