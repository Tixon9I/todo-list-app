using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models.DTO;

/// <summary>
/// Data transfer object for a tag applied to tasks.
/// </summary>
public class TagModel
{
    /// <summary>
    /// Gets or sets the unique identifier of the tag.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the name of the tag.
    /// </summary>
    [Required]
    [MaxLength(50, ErrorMessage = "The tag name is too long.")]
    public string Name { get; set; } = string.Empty;
}
