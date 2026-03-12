using Microsoft.EntityFrameworkCore;
using TodoListApp.Todo.DataAccess.Entities;

namespace TodoListApp.Todo.DataAccess.Data;

public class TodoListDbContext : DbContext
{
    public TodoListDbContext(DbContextOptions<TodoListDbContext> options)
    : base(options)
    {
    }

    public DbSet<TodoListEntity> TodoLists { get; set; } = null!;

    public DbSet<TodoTaskEntity> Tasks { get; set; } = null!;

    public DbSet<TagEntity> Tags { get; set; } = null!;

    public DbSet<CommentEntity> Comments { get; set; } = null!;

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
