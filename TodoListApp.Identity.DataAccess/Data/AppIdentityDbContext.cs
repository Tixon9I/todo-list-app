using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TodoListApp.Identity.DataAccess.Entities;

namespace TodoListApp.Identity.DataAccess.Data;

/// <summary>
/// The Entity Framework Core database context for Identity and Authentication.
/// </summary>
public class AppIdentityDbContext : IdentityDbContext<IdentityUser>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AppIdentityDbContext"/> class.
    /// </summary>
    /// <param name="options">The context options.</param>
    public AppIdentityDbContext(DbContextOptions<AppIdentityDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Gets or sets the RefreshTokens set.
    /// </summary>
    public DbSet<RefreshTokenEntity> RefreshTokens { get; set; } = null!;
}
