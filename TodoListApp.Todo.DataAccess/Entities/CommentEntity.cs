using System.ComponentModel.DataAnnotations;

namespace TodoListApp.Todo.DataAccess.Entities;

public class CommentEntity : BaseEntity
{
    [Required]
    [MaxLength(500)]
    public string Text { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public int TodoTaskEntityId { get; set; }

    public TodoTaskEntity? TodoTask { get; set; }
}
