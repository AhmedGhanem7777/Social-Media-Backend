using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SocialMediaApp.API.Controllers._Common;
using SocialMediaApp.Application.Abstraction.Contracts.Hide;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Hide;
using Swashbuckle.AspNetCore.Annotations;

namespace SocialMediaApp.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class HideController(IHideService _hideService) : BaseController
    {
        [HttpPost("toggle")]
        [SwaggerOperation(Summary = "Toggle hide item", Description = "Hides or unhides a specific piece of content (Post, Reel, Story).")]
        [SwaggerResponse(200, "Item hidden/unhidden successfully", typeof(Result))]
        [SwaggerResponse(404, "Content not found", typeof(Result))]
        public async Task<ActionResult<Result>> ToggleHide(HideItemDto dto, CancellationToken cancellationToken)
        {
            var result = await _hideService.ToggleHideItemAsync(User, dto, cancellationToken);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpGet]
        [SwaggerOperation(Summary = "Get hidden items", Description = "Retrieves all items hidden by the authenticated user.")]
        [SwaggerResponse(200, "Hidden items retrieved successfully", typeof(Result))]
        public async Task<ActionResult<Result>> GetHiddenItems(CancellationToken cancellationToken)
        {
            var result = await _hideService.GetHiddenItemsAsync(User, cancellationToken);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }
    }
}
