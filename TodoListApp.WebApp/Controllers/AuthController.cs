using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services;

namespace TodoListApp.WebApp.Controllers;

/// <summary>
/// Controller for user authentication operations (register, login, logout, password recovery).
/// </summary>
public partial class AuthController : Controller
{
    private readonly IAuthWebApiService authService;
    private readonly ILogger<AuthController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthController"/> class.
    /// </summary>
    /// <param name="authService">The authentication API service.</param>
    /// <param name="logger">The logger instance.</param>
    public AuthController(IAuthWebApiService authService, ILogger<AuthController> logger)
    {
        ArgumentNullException.ThrowIfNull(authService);
        ArgumentNullException.ThrowIfNull(logger);
        this.authService = authService;
        this.logger = logger;
    }

    /// <summary>
    /// Displays the registration form.
    /// </summary>
    /// <returns>The register view.</returns>
    [HttpGet]
    public IActionResult Register()
    {
        return this.View();
    }

    /// <summary>
    /// Registers a new user account.
    /// </summary>
    /// <param name="model">The registration data.</param>
    /// <returns>A redirect to the main page on success, or the register view on failure.</returns>
    [HttpPost]
    public Task<IActionResult> Register(RegisterModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return RegisterInternalAsync();

        async Task<IActionResult> RegisterInternalAsync()
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            this.LogUserRegistration(model.Email);

            var result = await this.authService.RegisterAsync(model);

            if (result.Success)
            {
                await this.SignInUserAsync(model.Email, result);
                return this.RedirectToAction("Index", "TodoList");
            }

            this.ModelState.AddModelError(string.Empty, "Registration failed. Email might already be taken.");
            return this.View(model);
        }
    }

    /// <summary>
    /// Displays the login form.
    /// </summary>
    /// <param name="returnUrl">Optional return URL after login.</param>
    /// <returns>The login view.</returns>
    [HttpGet]
    public IActionResult Login(Uri? returnUrl = null)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View();
        }

        this.ViewData["ReturnUrl"] = returnUrl;
        return this.View();
    }

    /// <summary>
    /// Authenticates a user and signs them in.
    /// </summary>
    /// <param name="model">The login credentials.</param>
    /// <param name="returnUrl">Optional return URL after login.</param>
    /// <returns>A redirect to the return URL or main page on success, or the login view on failure.</returns>
    [HttpPost]
    public Task<IActionResult> Login(LoginModel model, Uri? returnUrl = null)
    {
        ArgumentNullException.ThrowIfNull(model);

        return LoginInternalAsync();

        async Task<IActionResult> LoginInternalAsync()
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            this.LogUserLogin(model.Email);

            var result = await this.authService.LoginAsync(model);

            if (result.Success)
            {
                await this.SignInUserAsync(model.Email, result);

                if (returnUrl != null && this.Url.IsLocalUrl(returnUrl.ToString()))
                {
                    return this.Redirect(returnUrl.ToString());
                }

                return this.RedirectToAction("Index", "TodoList");
            }

            this.ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return this.View(model);
        }
    }

    /// <summary>
    /// Signs out the current user and clears authentication cookies.
    /// </summary>
    /// <returns>A redirect to the login page.</returns>
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        this.LogUserLogout();

        await this.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        this.Response.Cookies.Delete("JwtToken");
        this.Response.Cookies.Delete("RefreshToken");

        return this.RedirectToAction("Login");
    }

    /// <summary>
    /// Displays the forgot password form.
    /// </summary>
    /// <returns>The forgot password view.</returns>
    [HttpGet]
    [AllowAnonymous]
    public IActionResult ForgotPassword()
    {
        return this.View();
    }

    /// <summary>
    /// Sends password recovery instructions to the specified email.
    /// </summary>
    /// <param name="model">The forgot password data containing the email.</param>
    /// <returns>The forgot password confirmation view.</returns>
    [HttpPost]
    [AllowAnonymous]
    public Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return ForgotPasswordInternalAsync();

        async Task<IActionResult> ForgotPasswordInternalAsync()
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            this.LogForgotPassword(model.Email);

            await this.authService.ForgotPasswordAsync(model);

            this.ViewBag.Message = "If your email is registered in our system, you will receive a password recovery link shortly.";
            return this.View("ForgotPasswordConfirmation");
        }
    }

    /// <summary>
    /// Displays the reset password form.
    /// </summary>
    /// <param name="email">The user email from the reset link.</param>
    /// <param name="token">The reset token from the reset link.</param>
    /// <returns>The reset password view, or a redirect to login if parameters are missing.</returns>
    [HttpGet]
    [AllowAnonymous]
    public IActionResult ResetPassword(string email, string token)
    {
        ArgumentNullException.ThrowIfNull(email);
        ArgumentNullException.ThrowIfNull(token);

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token))
        {
            return this.RedirectToAction("Login");
        }

        var model = new ResetPasswordViewModel { Email = email, Token = token };
        return this.View(model);
    }

    /// <summary>
    /// Resets the user password using the provided token.
    /// </summary>
    /// <param name="model">The reset password data.</param>
    /// <returns>A redirect to login on success, or the reset password view on failure.</returns>
    [HttpPost]
    [AllowAnonymous]
    public Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return ResetPasswordInternalAsync();

        async Task<IActionResult> ResetPasswordInternalAsync()
        {
            if (!this.ModelState.IsValid)
            {
                return this.View(model);
            }

            this.LogResetPassword(model.Email);

            try
            {
                await this.authService.ResetPasswordAsync(model);
                this.TempData["SuccessMessage"] = "Your password has been reset successfully! You can now log in.";
                return this.RedirectToAction("Login");
            }
            catch (HttpRequestException)
            {
                this.ModelState.AddModelError(string.Empty, "Error resetting password. The link might be expired or invalid.");
                return this.View(model);
            }
        }
    }

    private async Task SignInUserAsync(string email, AuthResultModel authResult)
    {
        var claims = new List<Claim> { new Claim(ClaimTypes.Name, email) };
        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        var authProperties = new AuthenticationProperties
        {
            IsPersistent = true,
            ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7),
        };

        await this.HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity),
            authProperties);

        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddDays(7),
        };

        this.Response.Cookies.Append("JwtToken", authResult.AccessToken, cookieOptions);
        this.Response.Cookies.Append("RefreshToken", authResult.RefreshToken, cookieOptions);
    }

    [LoggerMessage(EventId = 501, Level = LogLevel.Information, Message = "User registration attempt for email: {Email}")]
    private partial void LogUserRegistration(string email);

    [LoggerMessage(EventId = 502, Level = LogLevel.Information, Message = "User login attempt for email: {Email}")]
    private partial void LogUserLogin(string email);

    [LoggerMessage(EventId = 503, Level = LogLevel.Information, Message = "User logged out.")]
    private partial void LogUserLogout();

    [LoggerMessage(EventId = 504, Level = LogLevel.Information, Message = "Password reset requested for email: {Email}")]
    private partial void LogForgotPassword(string email);

    [LoggerMessage(EventId = 505, Level = LogLevel.Information, Message = "Password reset attempt for email: {Email}")]
    private partial void LogResetPassword(string email);
}
