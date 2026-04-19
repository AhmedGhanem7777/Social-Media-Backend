using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialMediaApp.API.Controllers._Common;
using SocialMediaApp.Application.Abstraction.Contracts.User;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.User;
using SocialMediaApp.Core.Specifications._Common.Feed;
using Swashbuckle.AspNetCore.Annotations;

namespace SocialMediaApp.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UserController(IUserService _userService) : BaseController
    {
        [HttpGet("profile/{userId}")]
        [SwaggerOperation(Summary = "Get user profile details", Description = "Retrieves full profile details for the specified user.")]
        [SwaggerResponse(200, "Profile details retrieved successfully", typeof(Result))]
        [SwaggerResponse(404, "User not found", typeof(Result))]
        public async Task<ActionResult<Result>> GetUserProfileDetails(string userId, CancellationToken ct)
        {
            var result = await _userService.GetUserProfileDetailsAsync(userId, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpPut("me")]
        [SwaggerOperation(Summary = "Update own profile", Description = "Updates the authenticated user's profile information and profile picture.")]
        [SwaggerResponse(200, "Profile updated successfully", typeof(Result))]
        [SwaggerResponse(400, "Invalid input or update failed", typeof(Result))]
        public async Task<ActionResult<Result>> UpdateUserProfile([FromForm] UpdateUserDto dto, CancellationToken ct)
        {
            var result = await _userService.UpdateUserProfileAsync(User, dto, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpPut("me/social-links")]
        [SwaggerOperation(Summary = "Update social links", Description = "Updates the authenticated user's social platform links.")]
        [SwaggerResponse(200, "Social links updated successfully", typeof(Result))]
        public async Task<ActionResult<Result>> UpdateSocialLinks([FromBody] List<UpdateSocialLinkDto> socialLinks, CancellationToken ct)
        {
            var result = await _userService.UpdateSocialLinksAsync(User, socialLinks, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpGet("search")]
        [SwaggerOperation(Summary = "Search users", Description = "Searches for users by query string with pagination.")]
        [SwaggerResponse(200, "Search results retrieved successfully", typeof(Result))]
        public async Task<ActionResult<Result>> SearchUser([FromQuery] string query, [FromQuery] PagingSpecParams pagingSpecParams, CancellationToken ct)
        {
            var result = await _userService.SearchUserAsync(User, query, pagingSpecParams, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }
    }
}
