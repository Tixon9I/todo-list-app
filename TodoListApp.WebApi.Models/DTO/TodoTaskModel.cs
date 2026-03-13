using TodoListApp.WebApi.Models.Enums;

namespace TodoListApp.WebApi.Models.DTO;

public class TodoTaskModel : TodoTask
{
    public int Id { get; set; }

    public string TodoListTitle { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; }

    public TodoTaskStatus Status { get; set; }

    public string? AssignedToUserId { get; set; }

    public int TodoListId { get; set; }

    public IEnumerable<TagModel> Tags { get; set; } = null!;

    public IEnumerable<CommentModel> Comments { get; set; } = null!;
}
