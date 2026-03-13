using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services;

namespace TodoListApp.WebApp.Controllers;

public class TodoTaskController : Controller
{
    private readonly ITodoTaskWebApiService taskService;

    public TodoTaskController(ITodoTaskWebApiService taskService)
    {
        ArgumentNullException.ThrowIfNull(taskService);
        this.taskService = taskService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int todoListId, [FromQuery] PaginationParameters parameters)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View(new List<TodoTaskWebApiModel>());
        }

        var tasks = await this.taskService.GetTasksByTodoListIdAsync(todoListId, parameters);
        this.ViewBag.TodoListId = todoListId;
        return this.View(tasks);
    }

    [HttpGet]
    public IActionResult Create(int todoListId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest();
        }

        this.ViewBag.TodoListId = todoListId;

        var model = new TodoTask
        {
            DueDate = DateTime.Today.AddDays(1),
            Status = TodoTaskStatus.Active,
        };

        return this.View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(int todoListId, TodoTask task)
    {
        ArgumentNullException.ThrowIfNull(task);

        if (!this.ModelState.IsValid)
        {
            this.ViewBag.TodoListId = todoListId;
            return this.View(task);
        }

        await this.taskService.CreateTaskAsync(todoListId, task);

        return this.RedirectToAction(nameof(this.Index), new { todoListId });
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.NotFound();
        }

        var task = await this.taskService.GetTaskByIdAsync(id);

        return this.View(task);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.RedirectToAction(nameof(this.Index));
        }

        var task = await this.taskService.GetTaskByIdAsync(id);

        if (task == null)
        {
            return this.NotFound();
        }

        this.ViewBag.TodoListId = task.TodoListId;

        this.ViewData["PageSubtitle"] = "Modify task properties";

        return this.View(task);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, TodoTaskWebApiModel task)
    {
        ArgumentNullException.ThrowIfNull(task);

        if (!this.ModelState.IsValid)
        {
            this.ViewBag.TodoListId = task.TodoListId;
            return this.View(task);
        }

        await this.taskService.UpdateTaskAsync(id, task);

        return this.RedirectToAction(nameof(this.Index), new { todoListId = task.TodoListId });
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.NotFound();
        }

        var task = await this.taskService.GetTaskByIdAsync(id);

        if (task == null)
        {
            return this.NotFound();
        }

        return this.View(task);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id, int todoListId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.RedirectToAction(nameof(this.Index), new { todoListId });
        }

        await this.taskService.DeleteTaskAsync(id);
        return this.RedirectToAction(nameof(this.Index), new { todoListId });
    }
}
