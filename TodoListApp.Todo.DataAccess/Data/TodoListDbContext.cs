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
}
