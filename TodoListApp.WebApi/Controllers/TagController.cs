using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Models.DTO;

namespace TodoListApp.WebApi.Controllers;

/// <summary>
/// API controller for managing tags associated with tasks.
/// </summary>
[Authorize]
[ApiController]
[Route("api/[controller]")]
public partial class TagController : ControllerBase
{
    private readonly ITagDatabaseService tagService;
    private readonly ILogger<TagController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TagController"/> class.
    /// </summary>
    /// <param name="tagService">The tag database service.</param>
    /// <param name="logger">The logger instance.</param>
    public TagController(ITagDatabaseService tagService, ILogger<TagController> logger)
    {
        this.tagService = tagService;
        this.logger = logger;
    }

    /// <summary>
    /// Gets all tags accessible to the current user.
    /// </summary>
    /// <returns>A collection of tags.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TagModel>>> GetAllMyTags()
    {
        this.LogGettingAllTags();

        var currentUserId = this.GetCurrentUserId();
        var tags = await this.tagService.GetAllTagsForUserAsync(currentUserId);

        return this.Ok(tags);
    }

    private string GetCurrentUserId()
    {
        var userId = this.User.FindFirst("Id")?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            throw new UnauthorizedAccessException("User is not authenticated.");
        }

        return userId;
    }

    [LoggerMessage(EventId = 301, Level = LogLevel.Information, Message = "Getting all tags for the current user.")]
    private partial void LogGettingAllTags();
}
