namespace TodoListApp.WebApi.Models.DTO;

public class TodoListModel : TodoList
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; }
}
