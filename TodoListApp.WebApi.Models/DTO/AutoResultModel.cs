namespace TodoListApp.WebApi.Models.DTO;

/// <summary>
/// Data transfer object for authentication results.
/// </summary>
public class AuthResultModel
{
    /// <summary>
    /// Gets or sets the JWT access token.
    /// </summary>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the refresh token for getting new access tokens.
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
