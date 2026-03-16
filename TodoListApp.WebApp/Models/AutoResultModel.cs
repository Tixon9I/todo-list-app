namespace TodoListApp.WebApp.Models;

/// <summary>
/// View model containing authentication results from the WebApi.
/// </summary>
public class AuthResultModel
{
    /// <summary>
    /// Gets or sets the JWT access token.
    /// </summary>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the refresh token.
    /// </summary>
    public string RefreshToken { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether authentication was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Gets or sets a collection of validation or identity errors.
    /// </summary>
    public IEnumerable<string>? Errors { get; set; }
}
