using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialMediaApp.API.Controllers._Common;
using SocialMediaApp.Application.Abstraction.Contracts.Story;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Stories;
using Swashbuckle.AspNetCore.Annotations;

namespace SocialMediaApp.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class StoryController(IStoryService _storyService) : BaseController
    {
        [HttpGet("{storyId}")]
        [SwaggerOperation(Summary = "Get story details", Description = "Retrieves details of a specific story and records a view for the authenticated user.")]
        [SwaggerResponse(200, "Story details retrieved successfully", typeof(Result))]
        [SwaggerResponse(404, "Story not found", typeof(Result))]
        public async Task<ActionResult<Result>> GetStoryDetails(int storyId, CancellationToken cancellationToken)
        {
            var result = await _storyService.GetStoryDetailsAsync(storyId, User, cancellationToken);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpPost]
        [SwaggerOperation(Summary = "Create a new story", Description = "Records and uploads a new story media file.")]
        [SwaggerResponse(200, "Story created successfully", typeof(Result))]
        [SwaggerResponse(400, "Invalid input or upload failure", typeof(Result))]
        public async Task<ActionResult<Result>> CreateStory([FromForm] StoryToCreateDto dto, CancellationToken cancellationToken)
        {
            var result = await _storyService.CreateStoryAsync(User, dto, cancellationToken);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpGet("active-users")]
        [SwaggerOperation(Summary = "Get users with active stories", Description = "Retrieves a list of users who have currently active stories.")]
        [SwaggerResponse(200, "Users retrieved successfully", typeof(Result))]
        public async Task<ActionResult<Result>> GetActiveStoryUsers(CancellationToken cancellationToken)
        {
            var result = await _storyService.GetUsersWithActiveStoriesAsync(User, cancellationToken);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }
    }
}
