using Microsoft.AspNetCore.Identity;
using TodoListApp.Identity.DataAccess.Entities;

namespace TodoListApp.Identity.DataAccess.Repositories;

/// <summary>
/// Repository interface for authentication and token management.
/// </summary>
public interface IAuthRepository
{
    /// <summary>
    /// Registers a new user.
    /// </summary>
    /// <param name="user">The user to register.</param>
    /// <param name="password">The password for the user.</param>
    /// <returns>An identity result.</returns>
    Task<IdentityResult> RegisterUserAsync(IdentityUser user, string password);

    /// <summary>
    /// Finds a user by their identifier.
    /// </summary>
    /// <param name="userId">The user identifier.</param>
    /// <returns>The found user, or null if not found.</returns>
    Task<IdentityUser?> FindUserByIdAsync(string userId);

    /// <summary>
    /// Finds a user by their email.
    /// </summary>
    /// <param name="email">The email address.</param>
    /// <returns>The found user, or null if not found.</returns>
    Task<IdentityUser?> FindUserByEmailAsync(string email);

    /// <summary>
    /// Checks a user's password.
    /// </summary>
    /// <param name="user">The user to check.</param>
    /// <param name="password">The password to verify.</param>
    /// <returns>True if the password is valid; otherwise, false.</returns>
    Task<bool> CheckPasswordAsync(IdentityUser user, string password);

    /// <summary>
    /// Adds a refresh token to the database.
    /// </summary>
    /// <param name="refreshToken">The refresh token.</param>
    Task AddRefreshTokenAsync(RefreshTokenEntity refreshToken);

    /// <summary>
    /// Gets a refresh token from the database.
    /// </summary>
    /// <param name="token">The token string.</param>
    /// <returns>The found refresh token, or null.</returns>
    Task<RefreshTokenEntity?> GetRefreshTokenAsync(string token);

    /// <summary>
    /// Updates a refresh token in the database.
    /// </summary>
    /// <param name="refreshToken">The refresh token entity to update.</param>
    Task UpdateRefreshTokenAsync(RefreshTokenEntity refreshToken);

    /// <summary>
    /// Generates a password reset token for a user.
    /// </summary>
    /// <param name="user">The user.</param>
    /// <returns>The reset token.</returns>
    Task<string> GeneratePasswordResetTokenAsync(IdentityUser user);

    /// <summary>
    /// Resets a user's password using a token.
    /// </summary>
    /// <param name="user">The user.</param>
    /// <param name="token">The reset token.</param>
    /// <param name="newPassword">The new password.</param>
    /// <returns>An identity result indicating success or failure.</returns>
    Task<IdentityResult> ResetPasswordAsync(IdentityUser user, string token, string newPassword);
}
