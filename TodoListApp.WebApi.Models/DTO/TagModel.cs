using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models.DTO;

public class TagModel
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50, ErrorMessage = "The tag name is too long.")]
    public string Name { get; set; } = string.Empty;
}
