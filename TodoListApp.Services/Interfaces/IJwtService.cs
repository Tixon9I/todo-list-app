using Microsoft.AspNetCore.Identity;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.Interfaces;

/// <summary>
/// Service interface for JWT token generation and refresh operations.
/// </summary>
public interface IJwtService
{
    /// <summary>
    /// Generates access and refresh tokens for the specified user.
    /// </summary>
    /// <param name="user">The identity user.</param>
    /// <returns>The authentication result with tokens.</returns>
    Task<AuthResultModel> GenerateTokensAsync(IdentityUser user);

    /// <summary>
    /// Refreshes an expired JWT token using a refresh token.
    /// </summary>
    /// <param name="model">The token refresh request.</param>
    /// <returns>The authentication result with new tokens.</returns>
    Task<AuthResultModel> RefreshTokenAsync(TokenRequestModel model);
}
