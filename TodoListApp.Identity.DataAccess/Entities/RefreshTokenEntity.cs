using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace TodoListApp.Identity.DataAccess.Entities;

/// <summary>
/// Entity representing a refresh token stored in the database.
/// </summary>
public class RefreshTokenEntity
{
    /// <summary>
    /// Gets or sets the primary key.
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the foreign key to the user.
    /// </summary>
    [Required]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the refresh token string.
    /// </summary>
    [Required]
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the related JWT identifier.
    /// </summary>
    [Required]
    public string JwtId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether the token has been used.
    /// </summary>
    public bool IsUsed { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the token has been revoked.
    /// </summary>
    public bool IsRevoked { get; set; }

    /// <summary>
    /// Gets or sets the date the token was added.
    /// </summary>
    public DateTime AddedDate { get; set; }

    /// <summary>
    /// Gets or sets the expiry date of the token.
    /// </summary>
    public DateTime ExpiryDate { get; set; }

    /// <summary>
    /// Gets or sets the user attached to this token.
    /// </summary>
    [ForeignKey(nameof(UserId))]
    public IdentityUser User { get; set; } = null!;
}
