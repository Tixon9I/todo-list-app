using System.ComponentModel.DataAnnotations;

namespace TodoListApp.Todo.DataAccess.Entities;

public class TagEntity : BaseEntity
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public ICollection<TodoTaskEntity> Tasks { get; private set; } = new List<TodoTaskEntity>();
}
