using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using TodoListApp.Identity.DataAccess.Entities;
using TodoListApp.Identity.DataAccess.Repositories;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.Services.DatabaseServices;

/// <summary>
/// Service for generating and refreshing JWT tokens.
/// </summary>
public class JwtService : IJwtService
{
    private readonly IConfiguration configuration;
    private readonly IAuthRepository authRepository;
    private readonly TokenValidationParameters tokenValidationParameters;

    /// <summary>
    /// Initializes a new instance of the <see cref="JwtService"/> class.
    /// </summary>
    /// <param name="configuration">The application configuration.</param>
    /// <param name="authRepository">The authentication repository.</param>
    /// <param name="tokenValidationParameters">The token validation parameters.</param>
    public JwtService(IConfiguration configuration, IAuthRepository authRepository, TokenValidationParameters tokenValidationParameters)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(authRepository);
        ArgumentNullException.ThrowIfNull(tokenValidationParameters);

        this.configuration = configuration;
        this.authRepository = authRepository;
        this.tokenValidationParameters = tokenValidationParameters;
    }

    /// <inheritdoc/>
    public Task<AuthResultModel> GenerateTokensAsync(IdentityUser user)
    {
        ArgumentNullException.ThrowIfNull(user);

        return GenerateTokensInternalAsync();

        async Task<AuthResultModel> GenerateTokensInternalAsync()
        {
            var jwtTokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(this.configuration["JwtSettings:SecurityKey"] !);

            var jti = Guid.NewGuid().ToString();

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim("Id", user.Id),
                    new Claim(JwtRegisteredClaimNames.Email, user.Email!),
                    new Claim(JwtRegisteredClaimNames.Sub, user.Email!),
                    new Claim(JwtRegisteredClaimNames.Jti, jti),
                }),

                Expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(this.configuration["JwtSettings:ExpiryInMinutes"], CultureInfo.InvariantCulture)),
                Issuer = this.configuration["JwtSettings:Issuer"],
                Audience = this.configuration["JwtSettings:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
            };

            var token = jwtTokenHandler.CreateToken(tokenDescriptor);
            var jwtToken = jwtTokenHandler.WriteToken(token);

            var refreshToken = new RefreshTokenEntity
            {
                JwtId = jti,
                IsUsed = false,
                IsRevoked = false,
                UserId = user.Id,
                AddedDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddDays(7),
                Token = GenerateRandomString(32),
            };

            await this.authRepository.AddRefreshTokenAsync(refreshToken);

            return new AuthResultModel
            {
                AccessToken = jwtToken,
                RefreshToken = refreshToken.Token,
                Success = true,
            };
        }
    }

    /// <inheritdoc/>
    public Task<AuthResultModel> RefreshTokenAsync(TokenRequestModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return RefreshTokenInternalAsync();

        async Task<AuthResultModel> RefreshTokenInternalAsync()
        {
            var jwtTokenHandler = new JwtSecurityTokenHandler();

#pragma warning disable CA5404
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = this.tokenValidationParameters.ValidateIssuer,
                ValidateAudience = this.tokenValidationParameters.ValidateAudience,
                ValidateIssuerSigningKey = this.tokenValidationParameters.ValidateIssuerSigningKey,
                ValidIssuer = this.tokenValidationParameters.ValidIssuer,
                ValidAudience = this.tokenValidationParameters.ValidAudience,
                IssuerSigningKey = this.tokenValidationParameters.IssuerSigningKey,
                ValidateLifetime = false,
            };
#pragma warning restore CA5404

            var validationResult = await jwtTokenHandler.ValidateTokenAsync(model.AccessToken, validationParameters);

            EnsureTokenIsValid(validationResult);
            var jti = ExtractJti(validationResult);

            var storedTokenData = await this.authRepository.GetRefreshTokenAsync(model.RefreshToken);
            var storedToken = ValidateAndGetStoredRefreshToken(storedTokenData);

            if (storedToken.JwtId != jti)
            {
                throw new ArgumentException("Refresh token does not match the provided JWT.");
            }

            storedToken.IsUsed = true;
            await this.authRepository.UpdateRefreshTokenAsync(storedToken);

            var email = ExtractEmail(validationResult);
            var user = await this.authRepository.FindUserByEmailAsync(email);
            if (user == null)
            {
                throw new KeyNotFoundException("User associated with this token no longer exists.");
            }

            return await this.GenerateTokensAsync(user);
        }
    }

    private static void EnsureTokenIsValid(TokenValidationResult validationResult)
    {
        if (!validationResult.IsValid)
        {
            throw new ArgumentException("Invalid token signature or payload.");
        }

        if (validationResult.SecurityToken is not JwtSecurityToken jwtSecurityToken ||
            !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Invalid token format.");
        }
    }

    private static string ExtractJti(TokenValidationResult validationResult)
    {
        var jti = validationResult.ClaimsIdentity.FindFirst(JwtRegisteredClaimNames.Jti)?.Value ??
                  validationResult.ClaimsIdentity.FindFirst("jti")?.Value;

        if (string.IsNullOrEmpty(jti))
        {
            throw new ArgumentException("Invalid token claims.");
        }

        return jti;
    }

    private static string ExtractEmail(TokenValidationResult validationResult)
    {
        var email = validationResult.ClaimsIdentity.FindFirst(JwtRegisteredClaimNames.Email)?.Value ??
                    validationResult.ClaimsIdentity.FindFirst(ClaimTypes.Email)?.Value;

        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("Token does not contain an email claim.");
        }

        return email;
    }

    private static RefreshTokenEntity ValidateAndGetStoredRefreshToken(RefreshTokenEntity? storedToken)
    {
        if (storedToken == null)
        {
            throw new KeyNotFoundException("Refresh token does not exist.");
        }

        if (storedToken.ExpiryDate < DateTime.UtcNow)
        {
            throw new ArgumentException("Refresh token has expired.");
        }

        if (storedToken.IsUsed)
        {
            throw new ArgumentException("Refresh token has already been used.");
        }

        if (storedToken.IsRevoked)
        {
            throw new ArgumentException("Refresh token has been revoked.");
        }

        return storedToken;
    }

    private static string GenerateRandomString(int length)
    {
        var randomBytes = new byte[length];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes);
    }
}
