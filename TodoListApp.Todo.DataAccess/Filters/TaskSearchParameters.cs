namespace TodoListApp.WebApi.Models.DTO;

public class TaskSearchParameters : PaginationParameters
{
    public string? Title { get; set; }

    public DateTime? CreationDate { get; set; }

    public DateTime? DueDate { get; set; }

    public string? TagName { get; set; }
}
