using System.Net;
using System.Net.Http.Headers;
using TodoListApp.WebApi.Models.DTO;
using TodoListApp.WebApp.Services;

namespace TodoListApp.WebApp.Handlers;

public class AuthDelegatingHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor httpContextAccessor;
    private readonly IAuthWebApiService authService;

    public AuthDelegatingHandler(IHttpContextAccessor httpContextAccessor, IAuthWebApiService authService)
    {
        this.httpContextAccessor = httpContextAccessor;
        this.authService = authService;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return this.SendInternalAsync(request, cancellationToken);
    }

    private async Task<HttpResponseMessage> SendInternalAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var context = this.httpContextAccessor.HttpContext;
        if (context == null)
        {
            return await base.SendAsync(request, cancellationToken);
        }

        var token = context.Request.Cookies["JwtToken"];
        if (!string.IsNullOrEmpty(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            var refreshToken = context.Request.Cookies["RefreshToken"];

            if (!string.IsNullOrEmpty(token) && !string.IsNullOrEmpty(refreshToken))
            {
                var tokenRequest = new TokenRequestModel { AccessToken = token, RefreshToken = refreshToken };
                var refreshResult = await this.authService.RefreshTokenAsync(tokenRequest);

                if (refreshResult.Success)
                {
                    var cookieOptions = new CookieOptions
                    {
                        HttpOnly = true, Secure = true, SameSite = SameSiteMode.Strict, Expires = DateTime.UtcNow.AddDays(7),
                    };
                    context.Response.Cookies.Append("JwtToken", refreshResult.AccessToken, cookieOptions);
                    context.Response.Cookies.Append("RefreshToken", refreshResult.RefreshToken, cookieOptions);

                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", refreshResult.AccessToken);
                    response = await base.SendAsync(request, cancellationToken);
                }
                else
                {
                    context.Response.Cookies.Delete("JwtToken");
                    context.Response.Cookies.Delete("RefreshToken");
                }
            }
        }

        return response;
    }
}
