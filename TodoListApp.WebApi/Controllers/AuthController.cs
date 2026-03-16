using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.WebApi.Controllers;

/// <summary>
/// Controller for handling user authentication and registration.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public partial class AuthController : ControllerBase
{
    private readonly IAuthService authService;
    private readonly ILogger<AuthController> logger;
    private readonly IConfiguration configuration;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthController"/> class.
    /// </summary>
    public AuthController(IAuthService authService, ILogger<AuthController> logger, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(authService);
        ArgumentNullException.ThrowIfNull(logger);
        ArgumentNullException.ThrowIfNull(configuration);

        this.authService = authService;
        this.logger = logger;
        this.configuration = configuration;
    }

    /// <summary>
    /// Registers a new user.
    /// </summary>
    [HttpPost("register")]
    public Task<ActionResult<AuthResultModel>> Register([FromBody] RegisterModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return RegisterInternalAsync();

        async Task<ActionResult<AuthResultModel>> RegisterInternalAsync()
        {
            this.LogUserRegistration(model.Email);
            var result = await this.authService.RegisterAsync(model);
            return this.Ok(result);
        }
    }

    /// <summary>
    /// Authenticates a user and returns tokens.
    /// </summary>
    [HttpPost("login")]
    public Task<ActionResult<AuthResultModel>> Login([FromBody] LoginModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return LoginInternalAsync();

        async Task<ActionResult<AuthResultModel>> LoginInternalAsync()
        {
            this.LogUserLogin(model.Email);
            var result = await this.authService.LoginAsync(model);
            return this.Ok(result);
        }
    }

    /// <summary>
    /// Refreshes an expired JWT token.
    /// </summary>
    [HttpPost("refresh")]
    public Task<ActionResult<AuthResultModel>> Refresh([FromBody] TokenRequestModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return RefreshInternalAsync();

        async Task<ActionResult<AuthResultModel>> RefreshInternalAsync()
        {
            this.LogTokenRefresh();
            var result = await this.authService.RefreshTokenAsync(model);
            return this.Ok(result);
        }
    }

    /// <summary>
    /// Sends a password reset email if the user exists.
    /// </summary>
    [HttpPost("forgot-password")]
    public Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return ForgotPasswordInternalAsync();

        async Task<IActionResult> ForgotPasswordInternalAsync()
        {
            this.LogForgotPassword(model.Email);

            var frontendUrl = this.configuration["FrontendSettings:ResetPasswordUrl"];

            await this.authService.ForgotPasswordAsync(model, new Uri(frontendUrl!));

            return this.Ok(new { message = "If your email exists, a recovery link has been sent." });
        }
    }

    /// <summary>
    /// Resets the user's password using the provided token.
    /// </summary>
    [HttpPost("reset-password")]
    public Task<IActionResult> ResetPassword([FromBody] ResetPasswordModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return ResetPasswordInternalAsync();

        async Task<IActionResult> ResetPasswordInternalAsync()
        {
            this.LogResetPassword(model.Email);

            try
            {
                await this.authService.ResetPasswordAsync(model);
                return this.Ok(new { message = "Password has been reset successfully." });
            }
            catch (ArgumentException ex)
            {
                return this.BadRequest(new { message = ex.Message });
            }
        }
    }

    [LoggerMessage(EventId = 401, Level = LogLevel.Information, Message = "Registering new user with email: {Email}")]
    private partial void LogUserRegistration(string email);

    [LoggerMessage(EventId = 402, Level = LogLevel.Information, Message = "User login attempt for email: {Email}")]
    private partial void LogUserLogin(string email);

    [LoggerMessage(EventId = 403, Level = LogLevel.Information, Message = "Refreshing JWT token.")]
    private partial void LogTokenRefresh();

    [LoggerMessage(EventId = 404, Level = LogLevel.Information, Message = "Password reset requested for email: {Email}")]
    private partial void LogForgotPassword(string email);

    [LoggerMessage(EventId = 405, Level = LogLevel.Information, Message = "Password reset attempt for email: {Email}")]
    private partial void LogResetPassword(string email);
}
