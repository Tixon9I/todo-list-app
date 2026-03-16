using System.Text;
using System.Text.Json;
using TodoListApp.WebApi.Models.DTO;
using TodoListApp.WebApp.Models;
using AuthResultModel = TodoListApp.WebApp.Models.AuthResultModel;
using LoginModel = TodoListApp.WebApp.Models.LoginModel;
using RegisterModel = TodoListApp.WebApp.Models.RegisterModel;

namespace TodoListApp.WebApp.Services;

/// <summary>
/// Implementation of the WebApi authentication service.
/// </summary>
public class AuthWebApiService : IAuthWebApiService
{
    private readonly HttpClient httpClient;
    private readonly JsonSerializerOptions jsonOptions;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthWebApiService"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client used to send requests to the WebApi.</param>
    public AuthWebApiService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
        this.jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }

    /// <inheritdoc/>
    public Task<AuthResultModel> RefreshTokenAsync(TokenRequestModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return RefreshTokenInternalAsync();

        async Task<AuthResultModel> RefreshTokenInternalAsync()
        {
            var json = JsonSerializer.Serialize(model);
            using var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await this.httpClient.PostAsync(new Uri("api/auth/refresh", UriKind.Relative), stringContent);

            if (!response.IsSuccessStatusCode)
            {
                return new AuthResultModel { Success = false };
            }

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<AuthResultModel>(content, this.jsonOptions) !;
        }
    }

    /// <inheritdoc/>
    public Task ForgotPasswordAsync(ForgotPasswordViewModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return ForgotPasswordInternalAsync();

        async Task ForgotPasswordInternalAsync()
        {
            var response = await this.httpClient.PostAsJsonAsync("api/auth/forgot-password", model);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Forgot password failed: {error}");
            }
        }
    }

    /// <inheritdoc/>
    public Task ResetPasswordAsync(ResetPasswordViewModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return ResetPasswordInternalAsync();

        async Task ResetPasswordInternalAsync()
        {
            var apiModel = new
            {
                model.Email,
                model.Token,
                model.NewPassword,
            };

            var response = await this.httpClient.PostAsJsonAsync("api/auth/reset-password", apiModel);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Reset failed: {error}");
            }
        }
    }

    /// <inheritdoc/>
    public Task<AuthResultModel> LoginAsync(LoginModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return LoginInternalAsync();

        async Task<AuthResultModel> LoginInternalAsync()
        {
            var json = JsonSerializer.Serialize(model);
            using var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await this.httpClient.PostAsync(new Uri("api/auth/login", UriKind.Relative), stringContent);

            if (!response.IsSuccessStatusCode)
            {
                return new AuthResultModel { Success = false };
            }

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<AuthResultModel>(content, this.jsonOptions) !;
        }
    }

    /// <inheritdoc/>
    public Task<AuthResultModel> RegisterAsync(RegisterModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return RegisterInternalAsync();

        async Task<AuthResultModel> RegisterInternalAsync()
        {
            var json = JsonSerializer.Serialize(model);
            using var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await this.httpClient.PostAsync(new Uri("api/auth/register", UriKind.Relative), stringContent);

            if (!response.IsSuccessStatusCode)
            {
                return new AuthResultModel { Success = false };
            }

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<AuthResultModel>(content, this.jsonOptions) !;
        }
    }
}
