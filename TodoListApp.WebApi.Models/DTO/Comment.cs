using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Models.DTO;

public class Comment
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "Comment text is required.")]
    [MaxLength(500, ErrorMessage = "Comment cannot exceed 500 characters.")]
    public string Text { get; set; } = string.Empty;
}
