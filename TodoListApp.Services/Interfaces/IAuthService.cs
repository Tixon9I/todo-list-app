using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.Interfaces;

/// <summary>
/// Service interface for user authentication operations.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Registers a new user.
    /// </summary>
    /// <param name="model">The registration data.</param>
    /// <returns>The authentication result with tokens.</returns>
    Task<AuthResultModel> RegisterAsync(RegisterModel model);

    /// <summary>
    /// Authenticates a user with their credentials.
    /// </summary>
    /// <param name="model">The login credentials.</param>
    /// <returns>The authentication result with tokens.</returns>
    Task<AuthResultModel> LoginAsync(LoginModel model);

    /// <summary>
    /// Refreshes an expired JWT token.
    /// </summary>
    /// <param name="model">The token refresh request.</param>
    /// <returns>The authentication result with new tokens.</returns>
    Task<AuthResultModel> RefreshTokenAsync(TokenRequestModel model);

    /// <summary>
    /// Sends password recovery instructions to the specified email.
    /// </summary>
    /// <param name="model">The forgot password data.</param>
    /// <param name="resetLinkBaseUrl">The base URL for the reset password link.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task ForgotPasswordAsync(ForgotPasswordModel model, Uri resetLinkBaseUrl);

    /// <summary>
    /// Resets the user password using a token.
    /// </summary>
    /// <param name="model">The reset password data.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task ResetPasswordAsync(ResetPasswordModel model);
}
