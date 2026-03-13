using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services;

namespace TodoListApp.WebApp.Controllers;

public class AssignedTaskController : Controller
{
    private readonly ITodoTaskWebApiService taskService;

    public AssignedTaskController(ITodoTaskWebApiService taskService)
    {
        this.taskService = taskService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        [FromQuery] PaginationParameters parameters,
        [FromQuery] TodoTaskStatus? statusFilter = TodoTaskStatus.Active,
        [FromQuery] TaskSortOption? sortBy = TaskSortOption.Default)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View(new List<TodoTaskWebApiModel>());
        }

        var fakeUserId = "test-user-id-123";

        var tasks = await this.taskService.GetAssignedTasksAsync(fakeUserId, parameters, statusFilter, sortBy);

        this.ViewBag.CurrentStatus = statusFilter;
        this.ViewBag.CurrentSort = sortBy;

        return this.View(tasks);
    }

    [HttpPost]
    public async Task<IActionResult> ChangeStatus(int id, TodoTaskStatus newStatus, Uri? returnUrl)
    {
        if (!this.ModelState.IsValid)
        {
            return this.RedirectToAction(nameof(this.Index));
        }

        await this.taskService.ChangeTaskStatusAsync(id, newStatus);

        if (returnUrl != null)
        {
            return this.Redirect(returnUrl.ToString());
        }

        return this.RedirectToAction(nameof(this.Index));
    }
}
