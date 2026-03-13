using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services;

namespace TodoListApp.WebApp.Controllers;

public class TodoListController : Controller
{
    private readonly ITodoListWebApiService todoListService;

    public TodoListController(ITodoListWebApiService todoListService)
    {
        ArgumentNullException.ThrowIfNull(todoListService);
        this.todoListService = todoListService;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] PaginationParameters parameters)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View(new List<TodoListWebApiModel>());
        }

        var todoLists = await this.todoListService.GetTodoListsAsync(parameters);

        return this.View(todoLists);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return this.View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(TodoList todoList)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        if (!this.ModelState.IsValid)
        {
            return this.View(todoList);
        }

        await this.todoListService.CreateTodoListAsync(todoList);

        return this.RedirectToAction(nameof(this.Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.NotFound();
        }

        var todoList = await this.todoListService.GetTodoListByIdAsync(id);

        if (todoList == null)
        {
            return this.NotFound();
        }

        this.ViewData["Title"] = "Edit List Settings";

        return this.View(todoList);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, TodoList todoList)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        if (!this.ModelState.IsValid)
        {
            return this.View(todoList);
        }

        await this.todoListService.UpdateTodoListAsync(id, todoList);
        return this.RedirectToAction(nameof(this.Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.NotFound();
        }

        var todoList = await this.todoListService.GetTodoListByIdAsync(id);

        if (todoList == null)
        {
            return this.NotFound();
        }

        this.ViewData["ActionName"] = "Delete Confirmation";

        return this.View(todoList);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.RedirectToAction(nameof(this.Index));
        }

        await this.todoListService.DeleteTodoListAsync(id);
        return this.RedirectToAction(nameof(this.Index));
    }
}
