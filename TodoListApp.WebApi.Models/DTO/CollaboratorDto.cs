using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models.DTO;

/// <summary>
/// Data transfer object for a to-do list collaborator.
/// </summary>
public class CollaboratorDto
{
    /// <summary>
    /// Gets or sets the user identifier or email.
    /// </summary>
    [Required(ErrorMessage = "User ID/Email is required")]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the role assigned to the collaborator.
    /// </summary>
    [Required]
    public string Role { get; set; } = string.Empty;
}
