using Microsoft.AspNetCore.Identity;
using TodoListApp.Identity.DataAccess.Data;
using TodoListApp.Todo.DataAccess.Data;
using TodoListApp.Todo.DataAccess.Entities;
using TaskStatus = TodoListApp.Todo.DataAccess.Enums.TaskStatus;

namespace TodoListApp.WebApi.Data;

public static class DataSeeder
{
    public static async Task SeedDataAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TodoListDbContext>();
        var identityContext = scope.ServiceProvider.GetRequiredService<AppIdentityDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        context.Comments.RemoveRange(context.Comments);
        context.Tasks.RemoveRange(context.Tasks);
        context.Tags.RemoveRange(context.Tags);
        context.TodoLists.RemoveRange(context.TodoLists);

        await context.SaveChangesAsync();

        if (identityContext.RefreshTokens.Any())
        {
            identityContext.RefreshTokens.RemoveRange(identityContext.RefreshTokens);
            await identityContext.SaveChangesAsync();
        }

        var users = userManager.Users.ToList();
        foreach (var user in users)
        {
            await userManager.DeleteAsync(user);
        }

        var johnId = await EnsureUserAsync(userManager, "john.owner@todo.com", "Password123!");
        var emmaId = await EnsureUserAsync(userManager, "emma.editor@todo.com", "Password123!");
        var alexId = await EnsureUserAsync(userManager, "alex.viewer@todo.com", "Password123!");

        var tagUrgent = new TagEntity { Name = "Urgent", CreatorId = johnId };
        var tagWork = new TagEntity { Name = "Work", CreatorId = johnId };
        var tagPersonal = new TagEntity { Name = "Personal", CreatorId = emmaId };
        var tagFeature = new TagEntity { Name = "Feature", CreatorId = johnId };
        var tagBug = new TagEntity { Name = "Bug", CreatorId = emmaId };

        context.Tags.AddRange(tagUrgent, tagWork, tagPersonal, tagFeature, tagBug);
        await context.SaveChangesAsync();

        var projectAlphaList = new TodoListEntity
        {
            Title = "Project Alpha Launch",
            Description = "Tasks related to the upcoming Project Alpha software release. Very critical.",
            CreatedAt = DateTime.UtcNow.AddDays(-15),
            OwnerId = johnId,
        };
        projectAlphaList.Collaborators.Add(new TodoListCollaboratorEntity { UserId = emmaId, Role = "Editor" });
        projectAlphaList.Collaborators.Add(new TodoListCollaboratorEntity { UserId = alexId, Role = "Viewer" });

        var marketingList = new TodoListEntity
        {
            Title = "Q3 Marketing Campaign",
            Description = "Social media posts, articles, and SEO optimization for Q3.",
            CreatedAt = DateTime.UtcNow.AddDays(-5),
            OwnerId = emmaId,
        };
        marketingList.Collaborators.Add(new TodoListCollaboratorEntity { UserId = johnId, Role = "Viewer" });

        var personalList = new TodoListEntity
        {
            Title = "Home & Family",
            Description = "Things I need to get done at home this weekend.",
            CreatedAt = DateTime.UtcNow,
            OwnerId = johnId,
        };

        context.TodoLists.AddRange(projectAlphaList, marketingList, personalList);
        await context.SaveChangesAsync();

        var taskAuthFix = new TodoTaskEntity
        {
            TodoListId = projectAlphaList.Id,
            Title = "[Critical] Fix Authentication Token Expiration",
            Description = "Users are getting logged out randomly after 5 minutes. Needs fixing ASAP before release.",
            DueDate = DateTime.UtcNow.AddDays(-3),
            Status = TaskStatus.Active,
            CreatedDate = DateTime.UtcNow.AddDays(-5),
            AssignedToUserId = johnId,
        };
        taskAuthFix.Tags.Add(tagUrgent);
        taskAuthFix.Tags.Add(tagBug);
        taskAuthFix.Tags.Add(tagWork);

        taskAuthFix.Comments.Add(new CommentEntity { Text = "I have identified the issue in the JwtTokenValidator class.", CreatedAt = DateTime.UtcNow.AddDays(-1), UserId = johnId });
        taskAuthFix.Comments.Add(new CommentEntity { Text = "Great! Please push a hotfix ASAP, customers are complaining.", CreatedAt = DateTime.UtcNow.AddHours(-10), UserId = emmaId });

        var taskDashboardUI = new TodoTaskEntity
        {
            TodoListId = projectAlphaList.Id,
            Title = "Design new Dashboard UI Components",
            Description = "Create mockups for the new analytics charts on the main dashboard.",
            DueDate = DateTime.UtcNow.AddDays(1),
            Status = TaskStatus.Active,
            CreatedDate = DateTime.UtcNow.AddDays(-2),
            AssignedToUserId = emmaId,
        };
        taskDashboardUI.Tags.Add(tagFeature);
        taskDashboardUI.Tags.Add(tagWork);

        var taskDbMigration = new TodoTaskEntity
        {
            TodoListId = projectAlphaList.Id,
            Title = "Migrate database to PostgreSQL 15",
            Description = "Run all EF Core migrations and verify indexes.",
            DueDate = DateTime.UtcNow.AddDays(-1),
            Status = TaskStatus.Completed,
            CreatedDate = DateTime.UtcNow.AddDays(-14),
            AssignedToUserId = johnId,
        };
        taskDbMigration.Tags.Add(tagWork);
        taskDbMigration.Comments.Add(new CommentEntity { Text = "Migration completed successfully with 0 downtime.", CreatedAt = DateTime.UtcNow.AddDays(-1), UserId = johnId });

        var taskSeo = new TodoTaskEntity
        {
            TodoListId = marketingList.Id,
            Title = "Optimize Landing Page SEO",
            Description = "Update meta tags, descriptions, and improve lighthouse score to at least 95.",
            DueDate = DateTime.UtcNow.AddDays(5),
            Status = TaskStatus.Active,
            CreatedDate = DateTime.UtcNow.AddDays(-1),
            AssignedToUserId = alexId,
        };
        taskSeo.Tags.Add(tagUrgent);

        var taskGroceries = new TodoTaskEntity
        {
            TodoListId = personalList.Id,
            Title = "Buy Groceries for BBQ",
            Description = "Steaks, chicken, vegetables, charcoal, and drinks.",
            DueDate = DateTime.UtcNow.AddDays(2),
            Status = TaskStatus.Active,
            CreatedDate = DateTime.UtcNow,
            AssignedToUserId = johnId,
        };
        taskGroceries.Tags.Add(tagPersonal);

        context.Tasks.AddRange(taskAuthFix, taskDashboardUI, taskDbMigration, taskSeo, taskGroceries);

        var paginationTasks = new List<TodoTaskEntity>();
        for (int i = 1; i <= 15; i++)
        {
            paginationTasks.Add(new TodoTaskEntity
            {
                TodoListId = personalList.Id,
                Title = $"Pagination Test Task #{i}",
                Description = $"This is an auto-generated task specifically designed to test the Assigned Task pagination feature. Task index: {i}.",
                DueDate = DateTime.UtcNow.AddDays(i),
                Status = TaskStatus.Active,
                CreatedDate = DateTime.UtcNow.AddHours(-i),
                AssignedToUserId = johnId,
            });
        }

        context.Tasks.AddRange(paginationTasks);

        await context.SaveChangesAsync();
    }

    private static async Task<string> EnsureUserAsync(UserManager<IdentityUser> userManager, string email, string password)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
            };
            await userManager.CreateAsync(user, password);
        }

        return user.Id;
    }
}
