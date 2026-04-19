using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialMediaApp.Application.Abstraction.Contracts._Common;
using SocialMediaApp.Core.Entities._Common.Enums;
using Swashbuckle.AspNetCore.Annotations;

namespace SocialMediaApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EnumsController(IEnumService _enumService) : ControllerBase
    {
        [HttpGet("social-platforms")]
        [SwaggerOperation(Summary = "Get social platforms", Description = "Retrieves a list of available social platform options.")]
        [SwaggerResponse(200, "Options retrieved successfully", typeof(IEnumerable<object>))]
        public ActionResult GetSocialPlatforms()
        {
            var options = _enumService.GetEnumOptions<SocialPlatform>();
            return Ok(options);
        }
        
        [HttpGet("content-type")]
        [SwaggerOperation(Summary = "Get content types", Description = "Retrieves a list of available content types (Post, Reel, Story).")]
        [SwaggerResponse(200, "Options retrieved successfully", typeof(IEnumerable<object>))]
        public ActionResult GetContentTypes()
        {
            var options = _enumService.GetEnumOptions<ContentType>();
            return Ok(options);
        }
        
        [HttpGet("notification-type")]
        [SwaggerOperation(Summary = "Get notification types", Description = "Retrieves a list of available notification types.")]
        [SwaggerResponse(200, "Options retrieved successfully", typeof(IEnumerable<object>))]
        public ActionResult GetNotificationTypes()
        {
            var options = _enumService.GetEnumOptions<NotificationType>();
            return Ok(options);
        }

        [HttpGet("reaction-type")]
        [SwaggerOperation(Summary = "Get reaction types", Description = "Retrieves a list of available message reaction types.")]
        [SwaggerResponse(200, "Options retrieved successfully", typeof(IEnumerable<object>))]
        public ActionResult GetReactionTypes()
        {
            var options = _enumService.GetEnumOptions<ReactionType>();
            return Ok(options);
        }

        [HttpGet("media-kind")]
        [SwaggerOperation(Summary = "Get media kinds", Description = "Retrieves a list of available media kinds.")]
        [SwaggerResponse(200, "Options retrieved successfully", typeof(IEnumerable<object>))]
        public ActionResult GetMediaKinds()
        {
            var options = _enumService.GetEnumOptions<MediaKind>();
            return Ok(options);
        }
    }
}
