using Microsoft.EntityFrameworkCore;
using TodoListApp.Todo.DataAccess.Entities;

namespace TodoListApp.Todo.DataAccess.Data;

/// <summary>
/// Database context for the to-do list application, managing entities and relationships.
/// </summary>
public class TodoListDbContext : DbContext
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListDbContext"/> class.
    /// </summary>
    /// <param name="options">The context options.</param>
    public TodoListDbContext(DbContextOptions<TodoListDbContext> options)
    : base(options)
    {
    }

    /// <summary>
    /// Gets or sets the database set for to-do list entities.
    /// </summary>
    public DbSet<TodoListEntity> TodoLists { get; set; } = null!;

    /// <summary>
    /// Gets or sets the database set for to-do task entities.
    /// </summary>
    public DbSet<TodoTaskEntity> Tasks { get; set; } = null!;

    /// <summary>
    /// Gets or sets the database set for tag entities.
    /// </summary>
    public DbSet<TagEntity> Tags { get; set; } = null!;

    /// <summary>
    /// Gets or sets the database set for comment entities.
    /// </summary>
    public DbSet<CommentEntity> Comments { get; set; } = null!;

    /// <summary>
    /// Gets or sets the database set for to-do list collaborator relationships.
    /// </summary>
    public DbSet<TodoListCollaboratorEntity> TodoListCollaborators { get; set; } = null!;

    /// <summary>
    /// Configures the model entities and their relationships.
    /// </summary>
    /// <param name="modelBuilder">The builder being used to construct the model for this context.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TodoTaskEntity>()
            .HasMany(task => task.Tags)
            .WithMany(tag => tag.Tasks)
            .UsingEntity(joinTable => joinTable.ToTable("TaskTags"));
    }
}
