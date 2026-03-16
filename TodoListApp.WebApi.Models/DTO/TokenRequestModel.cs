using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models.DTO;

/// <summary>
/// Data transfer object for requesting a new token pair using a refresh token.
/// </summary>
public class TokenRequestModel
{
    /// <summary>
    /// Gets or sets the expired or current JWT access token.
    /// </summary>
    [Required]
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the refresh token.
    /// </summary>
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}
