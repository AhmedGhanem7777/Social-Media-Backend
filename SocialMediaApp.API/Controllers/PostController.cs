using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialMediaApp.API.Controllers._Common;
using SocialMediaApp.Application.Abstraction.Contracts.PostServices;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Post;
using SocialMediaApp.Application.DTOs.Share;
using SocialMediaApp.Core.Specifications._Common.Feed;
using Swashbuckle.AspNetCore.Annotations;

namespace SocialMediaApp.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PostController(IPostService _postService) : BaseController
    {
        [HttpGet]
        [SwaggerOperation(Summary = "Get posts for user", Description = "Retrieves a paginated list of posts for the specified user.")]
        [SwaggerResponse(200, "Posts retrieved successfully", typeof(Result))]
        public async Task<ActionResult<Result>> GetPostsForUser([FromQuery] string userId, [FromQuery] PagingSpecParams specParams, CancellationToken cancellationToken)
        {
            var result = await _postService.GetPostsForUser(User, userId, specParams, cancellationToken);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpGet("{postId:int}")]
        [SwaggerOperation(Summary = "Get post details", Description = "Retrieves detailed information about a specific post, including media and comments.")]
        [SwaggerResponse(200, "Post details retrieved successfully", typeof(Result))]
        [SwaggerResponse(404, "Post not found", typeof(Result))]
        public async Task<ActionResult<Result>> GetPostDetails([FromRoute] int postId, CancellationToken cancellationToken)
        {
            var result = await _postService.GetPostDetailsAsync(User, postId, cancellationToken);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }   

        [HttpPost]
        [SwaggerOperation(Summary = "Create a new post", Description = "Creates a new post with optional media files.")]
        [SwaggerResponse(200, "Post created successfully", typeof(Result))]
        [SwaggerResponse(400, "Invalid input or upload failure", typeof(Result))]
        public async Task<ActionResult<Result>> CreatePost([FromForm] PostToCreateDto dto, CancellationToken cancellationToken)
        {
            var result = await _postService.CreatePostAsync(User, dto, cancellationToken);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpPost("share")]
        [SwaggerOperation(Summary = "Share a post", Description = "Shares an existing post as a new content item.")]
        [SwaggerResponse(200, "Post shared successfully", typeof(Result<int>))]
        [SwaggerResponse(404, "Post not found", typeof(Result))]
        public async Task<ActionResult<Result<int>>> SharePost([FromBody] PostShareDto dto, CancellationToken cancellationToken)
        {
            var result = await _postService.SharePostAsync(User, dto, cancellationToken);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }
        [HttpDelete("{postId:int}")]
        [SwaggerOperation(Summary = "Delete a post", Description = "Deletes a post or a shared post. Only the poster or the original content creator can delete it.")]
        [SwaggerResponse(200, "Post deleted successfully", typeof(Result))]
        [SwaggerResponse(403, "Forbidden", typeof(Result))]
        [SwaggerResponse(404, "Post not found", typeof(Result))]
        public async Task<ActionResult<Result>> DeletePost(int postId, CancellationToken cancellationToken)
        {
            var result = await _postService.DeletePostAsync(User, postId, cancellationToken);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }
    }
}
