using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialMediaApp.API.Controllers._Common;
using SocialMediaApp.Application.Abstraction.Contracts.Admin;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Core.Specifications._Common.Feed;
using Swashbuckle.AspNetCore.Annotations;

namespace SocialMediaApp.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController(IAdminService _adminService) : BaseController
    {
        [HttpGet("users")]
        [SwaggerOperation(Summary = "Get all users", Description = "Retrieves a paginated list of all users. Admin only.")]
        [SwaggerResponse(200, "Users retrieved successfully", typeof(Result))]
        [SwaggerResponse(401, "Unauthorized")]
        [SwaggerResponse(403, "Forbidden - Admin only")]
        public async Task<ActionResult<Result>> GetUsers([FromQuery] PagingSpecParams specParams, CancellationToken cancellationToken)
        {
            var result = await _adminService.GetUsersAsync(specParams, cancellationToken);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpPost("users/{userId}/ban")]
        [SwaggerOperation(Summary = "Ban a user", Description = "Bans the specified user from the platform. Admin only.")]
        [SwaggerResponse(200, "User banned successfully", typeof(Result))]
        [SwaggerResponse(404, "User not found", typeof(Result))]
        public async Task<ActionResult<Result>> BanUser(string userId, CancellationToken cancellationToken)
        {
            var result = await _adminService.BanUserAsync(userId, cancellationToken);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpPost("users/{userId}/unban")]
        [SwaggerOperation(Summary = "Unban a user", Description = "Unbans the specified user. Admin only.")]
        [SwaggerResponse(200, "User unbanned successfully", typeof(Result))]
        [SwaggerResponse(404, "User not found", typeof(Result))]
        public async Task<ActionResult<Result>> UnbanUser(string userId, CancellationToken cancellationToken)
        {
            var result = await _adminService.UnbanUserAsync(userId, cancellationToken);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpGet("reports")]
        [SwaggerOperation(Summary = "Get all reports", Description = "Retrieves a paginated list of all content reports. Admin only.")]
        [SwaggerResponse(200, "Reports retrieved successfully", typeof(Result))]
        public async Task<ActionResult<Result>> GetReports([FromQuery] PagingSpecParams specParams, CancellationToken cancellationToken)
        {
            var result = await _adminService.GetReportsAsync(specParams, cancellationToken);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpPost("reports/{reportId}/resolve")]
        [SwaggerOperation(Summary = "Resolve a report", Description = "Marks the specified report as resolved. Admin only.")]
        [SwaggerResponse(200, "Report resolved successfully", typeof(Result))]
        [SwaggerResponse(404, "Report not found", typeof(Result))]
        public async Task<ActionResult<Result>> ResolveReport(int reportId, CancellationToken cancellationToken)
        {
            var result = await _adminService.ResolveReportAsync(reportId, cancellationToken);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }
    }
}
