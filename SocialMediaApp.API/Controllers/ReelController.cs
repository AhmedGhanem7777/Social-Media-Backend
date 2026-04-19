using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialMediaApp.API.Controllers._Common;
using SocialMediaApp.Application.Abstraction.Contracts.Reel;
using SocialMediaApp.Application.DTOs.Common;
using SocialMediaApp.Core.Specifications._Common.Feed;
using SocialMediaApp.Application.DTOs.Reels;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Share;
using Swashbuckle.AspNetCore.Annotations;

namespace SocialMediaApp.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ReelController(IReelService _reelService) : BaseController
    {
        [HttpGet]
        [SwaggerOperation(Summary = "Get reels for user", Description = "Retrieves a paginated list of reels for the specified user.")]
        [SwaggerResponse(200, "Reels retrieved successfully", typeof(Result))]
        public async Task<ActionResult<Result>> GetReelsForUser([FromQuery] string userId, [FromQuery] PagingSpecParams specParams, CancellationToken cancellationToken)
        {
            var result = await _reelService.GetReelsForUser(User, userId, specParams, cancellationToken);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpGet("{reelId:int}")]
        [SwaggerOperation(Summary = "Get reel details", Description = "Retrieves detailed information about a specific reel, including media and comments.")]
        [SwaggerResponse(200, "Reel details retrieved successfully", typeof(Result))]
        [SwaggerResponse(404, "Reel not found", typeof(Result))]
        public async Task<ActionResult<Result>> GetReelDetails([FromRoute] int reelId, CancellationToken cancellationToken)
        {
            var result = await _reelService.GetReelDetailsAsync(User, reelId, cancellationToken);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpPost]
        [SwaggerOperation(Summary = "Create a new reel", Description = "Creates a new reel with a video file.")]
        [SwaggerResponse(200, "Reel created successfully", typeof(Result))]
        [SwaggerResponse(400, "Invalid input or upload failure", typeof(Result))]
        public async Task<ActionResult<Result>> CreateReel([FromForm] ReelToCreateDto dto, CancellationToken cancellationToken)
        {
            var result = await _reelService.CreateReelAsync(User, dto, cancellationToken);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpPost("share")]
        [SwaggerOperation(Summary = "Share a reel", Description = "Shares an existing reel as a new content item.")]
        [SwaggerResponse(200, "Reel shared successfully", typeof(Result<int>))]
        [SwaggerResponse(404, "Reel not found", typeof(Result))]
        public async Task<ActionResult<Result<int>>> ShareReel([FromBody] ReelShareDto dto, CancellationToken cancellationToken)
        {
            var result = await _reelService.ShareReelAsync(User, dto, cancellationToken);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }
        [HttpDelete("{reelId:int}")]
        [SwaggerOperation(Summary = "Delete a reel", Description = "Deletes a reel or a shared reel. Only the poster or the original content creator can delete it.")]
        [SwaggerResponse(200, "Reel deleted successfully", typeof(Result))]
        [SwaggerResponse(403, "Forbidden", typeof(Result))]
        [SwaggerResponse(404, "Reel not found", typeof(Result))]
        public async Task<ActionResult<Result>> DeleteReel(int reelId, CancellationToken cancellationToken)
        {
            var result = await _reelService.DeleteReelAsync(User, reelId, cancellationToken);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }
    }
}
