using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TodoListApp.Identity.DataAccess.Data;
using TodoListApp.Identity.DataAccess.Entities;

namespace TodoListApp.Identity.DataAccess.Repositories;

/// <summary>
/// Repository implementation for authentication and token management.
/// </summary>
public class AuthRepository : IAuthRepository
{
    private readonly UserManager<IdentityUser> userManager;
    private readonly AppIdentityDbContext dbContext;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthRepository"/> class.
    /// </summary>
    /// <param name="dbContext">The identity database context.</param>
    /// <param name="userManager">The user manager.</param>
    public AuthRepository(AppIdentityDbContext dbContext, UserManager<IdentityUser> userManager)
    {
        ArgumentNullException.ThrowIfNull(userManager);
        ArgumentNullException.ThrowIfNull(dbContext);

        this.dbContext = dbContext;
        this.userManager = userManager;
    }

    /// <inheritdoc/>
    public async Task<IdentityResult> RegisterUserAsync(IdentityUser user, string password)
    {
        return await this.userManager.CreateAsync(user, password);
    }

    /// <inheritdoc/>
    public async Task<IdentityUser?> FindUserByIdAsync(string userId)
    {
        return await this.userManager.FindByIdAsync(userId);
    }

    /// <inheritdoc/>
    public async Task<IdentityUser?> FindUserByEmailAsync(string email)
    {
        return await this.userManager.FindByEmailAsync(email);
    }

    /// <inheritdoc/>
    public async Task<bool> CheckPasswordAsync(IdentityUser user, string password)
    {
        return await this.userManager.CheckPasswordAsync(user, password);
    }

    /// <inheritdoc/>
    public async Task AddRefreshTokenAsync(RefreshTokenEntity refreshToken)
    {
        ArgumentNullException.ThrowIfNull(refreshToken);

        await this.dbContext.RefreshTokens.AddAsync(refreshToken);
        await this.dbContext.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task<RefreshTokenEntity?> GetRefreshTokenAsync(string token)
    {
        return await this.dbContext.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.Token == token);
    }

    /// <inheritdoc/>
    public async Task UpdateRefreshTokenAsync(RefreshTokenEntity refreshToken)
    {
        ArgumentNullException.ThrowIfNull(refreshToken);

        this.dbContext.RefreshTokens.Update(refreshToken);
        await this.dbContext.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task<string> GeneratePasswordResetTokenAsync(IdentityUser user)
    {
        ArgumentNullException.ThrowIfNull(user);

        return await this.userManager.GeneratePasswordResetTokenAsync(user);
    }

    /// <inheritdoc/>
    public async Task<IdentityResult> ResetPasswordAsync(IdentityUser user, string token, string newPassword)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentNullException.ThrowIfNull(token);
        ArgumentNullException.ThrowIfNull(newPassword);

        return await this.userManager.ResetPasswordAsync(user, token, newPassword);
    }
}
