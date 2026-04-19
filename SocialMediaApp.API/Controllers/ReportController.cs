using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialMediaApp.API.Controllers._Common;
using SocialMediaApp.Application.Abstraction.Contracts.Report;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Report;
using Swashbuckle.AspNetCore.Annotations;

namespace SocialMediaApp.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ReportController(IReportService _reportService) : BaseController
    {
        [HttpPost]
        [SwaggerOperation(Summary = "Report content", Description = "Submits a report for a specific piece of content (Post, Reel, Story).")]
        [SwaggerResponse(200, "Report submitted successfully", typeof(Result))]
        [SwaggerResponse(400, "Invalid input or content not found", typeof(Result))]
        public async Task<ActionResult<Result>> Report(ReportToCreateDto dto, CancellationToken cancellationToken)
        {
            var result = await _reportService.ReportAsync(User, dto, cancellationToken);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }
    }
}
