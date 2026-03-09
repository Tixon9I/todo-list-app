using Microsoft.EntityFrameworkCore;

namespace TodoListApp.WebApi;

public class TodoListDbContext : DbContext
{
    public TodoListDbContext(DbContextOptions<TodoListDbContext> options)
    : base(options)
    {
    }
}
