using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using SocialMediaApp.API.Controllers._Common;
using SocialMediaApp.Application.Abstraction.Contracts.FeedService;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Specifications._Common.Feed;
using Swashbuckle.AspNetCore.Annotations;

namespace SocialMediaApp.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class FeedController(IFeedService _feedService) : BaseController
    {
        [HttpGet("posts")]
        [SwaggerOperation(Summary = "Get post feed", Description = "Retrieves a paginated feed of posts for the authenticated user.")]
        [SwaggerResponse(200, "Post feed retrieved successfully", typeof(Result))]
        [SwaggerResponse(400, "Invalid content type", typeof(Result))]
        public async Task<ActionResult<Result>> GetPostFeed([FromQuery] PagingSpecParams specParams, CancellationToken cancellationToken)
        {
            var result = await _feedService.GetUserContentFeedAsync(User, ContentType.Post, specParams, null, cancellationToken);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpGet("reels")]
        [SwaggerOperation(Summary = "Get reel feed", Description = "Retrieves a paginated feed of reels for the authenticated user.")]
        [SwaggerResponse(200, "Reel feed retrieved successfully", typeof(Result))]
        [SwaggerResponse(400, "Invalid content type", typeof(Result))]
        public async Task<ActionResult<Result>> GetReelFeed([FromQuery] PagingSpecParams specParams, CancellationToken cancellationToken)
        {
            var result = await _feedService.GetUserContentFeedAsync(User, ContentType.Reel, specParams, null, cancellationToken);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpGet("stories")]
        [SwaggerOperation(Summary = "Get story feed", Description = "Retrieves a paginated feed of stories for the authenticated user.")]
        [SwaggerResponse(200, "Story feed retrieved successfully", typeof(Result))]
        [SwaggerResponse(400, "Invalid content type", typeof(Result))]
        public async Task<ActionResult<Result>> GetStoryFeed([FromQuery] PagingSpecParams specParams, [FromQuery] string? userId, CancellationToken cancellationToken)
        {
            var result = await _feedService.GetUserContentFeedAsync(User, ContentType.Story, specParams, userId, cancellationToken);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }
    }
}
