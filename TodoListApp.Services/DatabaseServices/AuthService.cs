using Microsoft.AspNetCore.Identity;
using TodoListApp.Identity.DataAccess.Repositories;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.DatabaseServices;

/// <summary>
/// Service for user authentication and authorization logic.
/// </summary>
public class AuthService : IAuthService
{
    private readonly IAuthRepository authRepository;
    private readonly IJwtService jwtService;
    private readonly IEmailService emailService;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthService"/> class.
    /// </summary>
    /// <param name="authRepository">The authentication repository.</param>
    /// <param name="jwtService">The JWT service.</param>
    /// <param name="emailService">The email service.</param>
    public AuthService(IAuthRepository authRepository, IJwtService jwtService,  IEmailService emailService)
    {
        ArgumentNullException.ThrowIfNull(authRepository);
        ArgumentNullException.ThrowIfNull(jwtService);
        ArgumentNullException.ThrowIfNull(emailService);

        this.authRepository = authRepository;
        this.jwtService = jwtService;
        this.emailService = emailService;
    }

    /// <inheritdoc/>
    public Task<AuthResultModel> RegisterAsync(RegisterModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return RegisterInternalAsync();

        async Task<AuthResultModel> RegisterInternalAsync()
        {
            var existingUser = await this.authRepository.FindUserByEmailAsync(model.Email);
            if (existingUser != null)
            {
                throw new ArgumentException("User with this email already exists.");
            }

            var newUser = new IdentityUser
            {
                Email = model.Email,
                UserName = model.Email,
            };

            var isCreated = await this.authRepository.RegisterUserAsync(newUser, model.Password);
            if (!isCreated.Succeeded)
            {
                throw new ArgumentException(string.Join(", ", isCreated.Errors.Select(e => e.Description)));
            }

            return await this.jwtService.GenerateTokensAsync(newUser);
        }
    }

    /// <inheritdoc/>
    public Task<AuthResultModel> LoginAsync(LoginModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return LoginInternalAsync();

        async Task<AuthResultModel> LoginInternalAsync()
        {
            var user = await this.authRepository.FindUserByEmailAsync(model.Email);
            if (user == null)
            {
                throw new KeyNotFoundException("Invalid email or password.");
            }

            var isPasswordValid = await this.authRepository.CheckPasswordAsync(user, model.Password);
            if (!isPasswordValid)
            {
                throw new ArgumentException("Invalid email or password.");
            }

            return await this.jwtService.GenerateTokensAsync(user);
        }
    }

    /// <inheritdoc/>
    public Task<AuthResultModel> RefreshTokenAsync(TokenRequestModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return this.jwtService.RefreshTokenAsync(model);
    }

    /// <inheritdoc/>
    public Task ForgotPasswordAsync(ForgotPasswordModel model, Uri resetLinkBaseUrl)
    {
        ArgumentNullException.ThrowIfNull(model);

        return ForgotPasswordInternalAsync();

        async Task ForgotPasswordInternalAsync()
        {
            var user = await this.authRepository.FindUserByEmailAsync(model.Email);

            if (user == null)
            {
                return;
            }

            var token = await this.authRepository.GeneratePasswordResetTokenAsync(user);
            var encodedToken = Uri.EscapeDataString(token);

            var resetLink = $"{resetLinkBaseUrl}?email={model.Email}&token={encodedToken}";

            var emailBody = $@"
                <div style='font-family: Arial, sans-serif; padding: 20px;'>
                    <h2>Password Reset Request</h2>
                    <p>You requested a password reset for your TodoManager account.</p>
                    <p>Please click the button below to set a new password:</p>
                    <a href='{resetLink}' style='display: inline-block; padding: 10px 20px; color: white; background-color: #0d6efd; text-decoration: none; border-radius: 5px;'>Reset Password</a>
                    <p style='margin-top: 20px; font-size: 12px; color: #6c757d;'>If you did not request this, please ignore this email.</p>
                </div>";

            await this.emailService.SendEmailAsync(model.Email, "Reset Your TodoManager Password", emailBody);
        }
    }

    /// <inheritdoc/>
    public Task ResetPasswordAsync(ResetPasswordModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return ResetPasswordInternalAsync();

        async Task ResetPasswordInternalAsync()
        {
            var user = await this.authRepository.FindUserByEmailAsync(model.Email);
            if (user == null)
            {
                throw new ArgumentException("Invalid request.");
            }

            var decodedToken = Uri.UnescapeDataString(model.Token);
            var result = await this.authRepository.ResetPasswordAsync(user, decodedToken, model.NewPassword);

            if (!result.Succeeded)
            {
                throw new ArgumentException(string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }
    }
}
