using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialMediaApp.API.Controllers._Common;
using SocialMediaApp.Application.Abstraction.Contracts.Like;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Likes;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Specifications._Common.Feed;
using Swashbuckle.AspNetCore.Annotations;

namespace SocialMediaApp.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class LikeController(ILikeService _likeService) : BaseController
    {
        [HttpPost("toggle")]
        [SwaggerOperation(Summary = "Toggle like content", Description = "Likes or unlikes a specific piece of content (Post, Reel).")]
        [SwaggerResponse(200, "Content liked/unliked successfully", typeof(Result<LikeToggleResponseDto>))]

        [SwaggerResponse(404, "Content not found", typeof(Result))]
        public async Task<ActionResult<Result<LikeToggleResponseDto>>> ToggleLike([FromBody] LikeToggleRequest request, CancellationToken ct)

        {
            var result = await _likeService.ToggleLikeAsync(User, request.ContentId, request.ContentType, request.ReactionType, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpGet("users")]
        [SwaggerOperation(Summary = "Get users who liked content", Description = "Retrieves a paginated list of users who liked the specified content.")]
        [SwaggerResponse(200, "Users retrieved successfully", typeof(Result))]
        public async Task<ActionResult<Result>> GetUsersWhoLiked([FromQuery] int contentId, [FromQuery] ContentType contentType, [FromQuery] PagingSpecParams specParams, CancellationToken ct)
        {
            var result = await _likeService.GetUsersWhoLikedContentAsync(contentId, contentType, specParams, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }
    }
}
