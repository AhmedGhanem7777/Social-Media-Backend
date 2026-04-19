using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialMediaApp.API.Controllers._Common;
using SocialMediaApp.Application.Abstraction.Contracts.Save;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Save;
using SocialMediaApp.Core.Entities._Common.Enums;
using Swashbuckle.AspNetCore.Annotations;

namespace SocialMediaApp.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class SaveController(ISaveService _saveService) : BaseController
    {
        [HttpGet("items")]
        [SwaggerOperation(Summary = "Get saved items", Description = "Retrieves stored items (Posts, Reels) for the authenticated user.")]
        [SwaggerResponse(200, "Saved items retrieved successfully", typeof(Result))]
        public async Task<ActionResult<Result>> GetSavedItemForUser([FromQuery] ContentType? contentType, CancellationToken ct)
        {
            var result = await _saveService.GetSavedItemForUserAsync(User, contentType, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpPost("toggle")]
        [SwaggerOperation(Summary = "Toggle save item", Description = "Saves or unsaves a specific piece of content (Post, Reel).")]
        [SwaggerResponse(200, "Item saved/unsaved successfully", typeof(Result<SaveToggleResponseDto>))]
        [SwaggerResponse(400, "Content cannot be saved or not found", typeof(Result<SaveToggleResponseDto>))]
        public async Task<ActionResult<Result<SaveToggleResponseDto>>> ToggleSaveItem([FromBody] SaveItemDto dto, CancellationToken ct)
        {
            var result = await _saveService.ToggleSaveItemAsync(User, dto, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }
    }
}
