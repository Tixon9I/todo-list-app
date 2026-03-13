namespace TodoListApp.WebApp.Models;

public class TodoTaskWebApiModel : TodoTask
{
    public int Id { get; set; }

    public string TodoListTitle { get; set; } = string.Empty;

    public int TodoListId { get; set; }

    public DateTime CreatedDate { get; set; }

    public string AssignedToUserId { get; set; } = string.Empty;
}
