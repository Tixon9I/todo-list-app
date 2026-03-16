using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models.DTO;

/// <summary>
/// Data transfer object for user registration details.
/// </summary>
public class RegisterModel
{
    /// <summary>
    /// Gets or sets the email address for the new user.
    /// </summary>
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the desired password for the new user.
    /// </summary>
    [Required]
    [MinLength(6)]
    public string Password { get; set; } = string.Empty;
}
