using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.WebApi.Controllers;
[ApiController]
[Route("api/[controller]")]
public class TodoListController : ControllerBase
{
    private readonly ITodoListDatabaseService todoListService;

    public TodoListController(ITodoListDatabaseService todoListService)
    {
        this.todoListService = todoListService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoListModel>>> GetAll()
    {
        var lists = await this.todoListService.GetAllAsync();
        return this.Ok(lists);
    }

    [HttpPost]
    public async Task<ActionResult<TodoListModel>> Create([FromBody] TodoList todoList)
    {
        var createdList = await this.todoListService.AddAsync(todoList);
        return this.StatusCode(201, createdList);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] TodoList todoList)
    {
        await this.todoListService.UpdateAsync(id, todoList);
        return this.NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await this.todoListService.DeleteAsync(id);
        return this.NoContent();
    }
}
