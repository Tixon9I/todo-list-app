namespace TodoListApp.WebApi.Models.DTO;

public class CommentModel : Comment
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; }

    public int TodoTaskId { get; set; }
}
