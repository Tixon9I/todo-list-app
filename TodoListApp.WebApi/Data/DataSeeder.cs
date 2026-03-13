using TodoListApp.Todo.DataAccess.Data;
using TodoListApp.Todo.DataAccess.Entities;
using TaskStatus = TodoListApp.Todo.DataAccess.Enums.TaskStatus;

namespace TodoListApp.WebApi.Data;

public static class DataSeeder
{
    public static void SeedData(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TodoListDbContext>();

        context.Comments.RemoveRange(context.Comments);
        context.Tags.RemoveRange(context.Tags);
        context.Tasks.RemoveRange(context.Tasks);
        context.TodoLists.RemoveRange(context.TodoLists);
        context.SaveChanges();

        var testList = new TodoListEntity
        {
            Title = "Diploma Project (Test)",
            Description = "This list was auto-generated to test UI colors and statuses.",
            CreatedAt = DateTime.UtcNow,
        };
        context.TodoLists.Add(testList);
        context.SaveChanges();

        var fakeUserId = "test-user-id-123";

        var tasks = new List<TodoTaskEntity>
        {
            new TodoTaskEntity
            {
                TodoListId = testList.Id,
                Title = "Write MVC Controllers",
                Description = "This should have been done yesterday!",
                DueDate = DateTime.UtcNow.AddDays(-2),
                Status = TaskStatus.Active,
                CreatedDate = DateTime.UtcNow,
                AssignedToUserId = fakeUserId,
            },

            new TodoTaskEntity
            {
                TodoListId = testList.Id,
                Title = "Implement Bootstrap styles",
                DueDate = DateTime.UtcNow.AddDays(3),
                Status = TaskStatus.Active,
                CreatedDate = DateTime.UtcNow,
                AssignedToUserId = fakeUserId,
            },

            new TodoTaskEntity
            {
                TodoListId = testList.Id,
                Title = "Create database schema",
                DueDate = DateTime.UtcNow.AddDays(-5),
                Status = TaskStatus.Completed,
                CreatedDate = DateTime.UtcNow,
                AssignedToUserId = fakeUserId,
            },

            new TodoTaskEntity
            {
                TodoListId = testList.Id,
                Title = "Use Angular framework",
                Description = "Changed our minds, we are using ASP.NET Core MVC instead.",
                DueDate = DateTime.UtcNow.AddDays(1),
                Status = TaskStatus.Cancelled,
                CreatedDate = DateTime.UtcNow,
                AssignedToUserId = fakeUserId,
            },
        };

        context.Tasks.AddRange(tasks);
        context.SaveChanges();
    }
}
