namespace TodoListApp.WebApp.Models;

public class TodoListWebApiModel : TodoList
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; }
}
