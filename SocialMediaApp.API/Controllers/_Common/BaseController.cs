using Microsoft.AspNetCore.Mvc;
using SocialMediaApp.Application.Abstraction.Results.Errors;
using SocialMediaApp.Application.Abstraction.Results.Pattern;

namespace SocialMediaApp.API.Controllers._Common
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController : ControllerBase
    {
        protected ActionResult HandleFailure(Result result) =>
            result switch
            {
                { IsSuccess: true } => throw new InvalidOperationException(),
                _ => result.Error!.Type switch
                {
                    ErrorType.Unauthorized => Unauthorized(result),
                    ErrorType.NotFound => NotFound(result),
                    ErrorType.Validation => BadRequest(result),
                    ErrorType.Conflict => Conflict(result),
                    ErrorType.Forbidden => Forbid(),
                    _ => StatusCode(500, result)
                }
            };
    }
}
