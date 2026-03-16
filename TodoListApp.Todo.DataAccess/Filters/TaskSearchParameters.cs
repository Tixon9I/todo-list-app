namespace TodoListApp.Todo.DataAccess.Filters;

public class TaskSearchParameters : PaginationParameters
{
    public string? Title { get; set; }

    public DateTime? CreationDate { get; set; }

    public DateTime? DueDate { get; set; }

    public string? TagName { get; set; }
}
