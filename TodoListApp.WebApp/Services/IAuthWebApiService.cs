using TodoListApp.WebApi.Models.DTO;
using TodoListApp.WebApp.Models;
using AuthResultModel = TodoListApp.WebApp.Models.AuthResultModel;
using LoginModel = TodoListApp.WebApp.Models.LoginModel;
using RegisterModel = TodoListApp.WebApp.Models.RegisterModel;

namespace TodoListApp.WebApp.Services;

/// <summary>
/// Interface for WebApp authentication service that communicates with the WebApi.
/// </summary>
public interface IAuthWebApiService
{
    /// <summary>
    /// Authenticates a user by calling the WebApi login endpoint.
    /// </summary>
    /// <param name="model">The login credentials.</param>
    /// <returns>The authentication result.</returns>
    Task<AuthResultModel> LoginAsync(LoginModel model);

    /// <summary>
    /// Registers a new user by calling the WebApi registration endpoint.
    /// </summary>
    /// <param name="model">The registration data.</param>
    /// <returns>The authentication result.</returns>
    Task<AuthResultModel> RegisterAsync(RegisterModel model);

    /// <summary>
    /// Refreshes an expired JWT token by calling the WebApi refresh endpoint.
    /// </summary>
    /// <param name="model">The token request containing the refresh token.</param>
    /// <returns>The authentication result with new tokens.</returns>
    Task<AuthResultModel> RefreshTokenAsync(TokenRequestModel model);

    /// <summary>
    /// Sends a forgot password request to the WebApi.
    /// </summary>
    /// <param name="model">The forgot password data.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task ForgotPasswordAsync(ForgotPasswordViewModel model);

    /// <summary>
    /// Sends a reset password request to the WebApi.
    /// </summary>
    /// <param name="model">The reset password data.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task ResetPasswordAsync(ResetPasswordViewModel model);
}
