namespace TodoListApp.WebApp.Models;

/// <summary>
/// View model for displaying error information.
/// </summary>
public class ErrorViewModel
{
    /// <summary>
    /// Gets or sets the request identifier to trace the error.
    /// </summary>
    public string? RequestId { get; set; }

    /// <summary>
    /// Gets a value indicating whether to show the request identifier.
    /// </summary>
    public bool ShowRequestId => !string.IsNullOrEmpty(this.RequestId);
}
