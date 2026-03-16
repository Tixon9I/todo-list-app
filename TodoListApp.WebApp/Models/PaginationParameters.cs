namespace TodoListApp.WebApp.Models;

/// <summary>
/// View model for pagination query parameters.
/// </summary>
public class PaginationParameters
{
    /// <summary>
    /// Gets or sets the current page number.
    /// </summary>
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// Gets or sets the number of items per page.
    /// </summary>
    public int PageSize { get; set; } = 10;
}
