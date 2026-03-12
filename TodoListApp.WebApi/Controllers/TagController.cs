using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.WebApi.Controllers;
[ApiController]
[Route("api/[controller]")]
public partial class TagController : ControllerBase
{
    private readonly ITagDatabaseService tagService;
    private readonly ILogger<TagController> logger;

    public TagController(ITagDatabaseService tagService, ILogger<TagController> logger)
    {
        this.tagService = tagService;
        this.logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TagModel>>> GetAllMyTags()
    {
        this.LogGettingAllTags();

        var fakeUserId = "test-user-id-123";
        var tags = await this.tagService.GetAllTagsForUserAsync(fakeUserId);

        return this.Ok(tags);
    }

    [LoggerMessage(EventId = 301, Level = LogLevel.Information, Message = "Getting all tags for the current user.")]
    private partial void LogGettingAllTags();
}
