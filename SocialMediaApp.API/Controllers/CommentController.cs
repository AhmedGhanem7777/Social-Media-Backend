using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialMediaApp.API.Controllers._Common;
using SocialMediaApp.Application.Abstraction.Contracts.Comment;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Comment;
using SocialMediaApp.Core.Specifications._Common.Feed;
using Swashbuckle.AspNetCore.Annotations;

namespace SocialMediaApp.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CommentController(ICommentService _commentService) : BaseController
    {
        [HttpGet]
        [SwaggerOperation(Summary = "Get comments for content", Description = "Retrieves a paginated list of comments for specific content (Post, Reel, Story).")]
        [SwaggerResponse(200, "Comments retrieved successfully", typeof(Result))]
        public async Task<ActionResult<Result>> GetCommentsForSpecificContent([FromQuery] CommentsDto dto, [FromQuery] PagingSpecParams specParams, CancellationToken ct)
        {
            var result = await _commentService.GetCommentsForSpecificContentAsync(User, dto, specParams, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpGet("users")]
        [SwaggerOperation(Summary = "Get users who commented", Description = "Retrieves a paginated list of users who commented on specific content.")]
        [SwaggerResponse(200, "Users retrieved successfully", typeof(Result))]
        public async Task<ActionResult<Result>> GetUsersWhoCommented([FromQuery] CommentsDto dto, [FromQuery] PagingSpecParams specParams, CancellationToken ct)
        {
            var result = await _commentService.GetUsersWhoCommentedAsync(User, dto, specParams, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpPost]
        [SwaggerOperation(Summary = "Add a comment", Description = "Adds a new comment or a reply to an existing comment.")]
        [SwaggerResponse(200, "Comment added successfully", typeof(Result<int>))]
        [SwaggerResponse(400, "Invalid input", typeof(Result<int>))]
        public async Task<ActionResult<Result<int>>> AddComment([FromBody] AddCommentDto dto, CancellationToken ct)
        {
            var result = await _commentService.AddCommentAsync(User, dto, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpPut]
        [SwaggerOperation(Summary = "Update a comment", Description = "Updates the text of an existing comment. Only the author can update.")]
        [SwaggerResponse(200, "Comment updated successfully", typeof(Result))]
        [SwaggerResponse(403, "Forbidden - Not the author", typeof(Result))]
        public async Task<ActionResult<Result>> UpdateComment([FromBody] UpdateCommentDto dto, CancellationToken ct)
        {
            var result = await _commentService.UpdateCommentAsync(User, dto, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpDelete]
        [SwaggerOperation(Summary = "Delete a comment", Description = "Deletes an existing comment. Only the author can delete.")]
        [SwaggerResponse(200, "Comment deleted successfully", typeof(Result))]
        [SwaggerResponse(403, "Forbidden - Not the author", typeof(Result))]
        public async Task<ActionResult<Result>> DeleteComment([FromQuery] int commentId, CancellationToken ct)
        {
            var result = await _commentService.DeleteCommentAsync(User, commentId, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }


        [HttpGet("replies")]
        [SwaggerOperation(Summary = "Get replies for a comment", Description = "Retrieves a paginated list of replies for a specific comment.")]
        [SwaggerResponse(200, "Replies retrieved successfully", typeof(Result))]
        public async Task<ActionResult<Result>> GetRepliesForComment([FromQuery]int commentId, [FromQuery] PagingSpecParams specParams, CancellationToken ct)
        {
            var result = await _commentService.GetRepliesForCommentAsync(User, commentId, specParams, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }
    }
}
