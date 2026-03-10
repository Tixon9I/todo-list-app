namespace TodoListApp.WebApi.Models.DTO;

public class TodoTaskModel : TodoTask
{
    public int Id { get; set; }

    public int TodoListId { get; set; }
}
