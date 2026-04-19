using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialMediaApp.API.Controllers._Common;
using SocialMediaApp.Application.Abstraction.Contracts.Friend;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Core.Specifications._Common.Feed;
using Swashbuckle.AspNetCore.Annotations;

namespace SocialMediaApp.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class FriendsController(IFriendService _friendService) : BaseController
    {
        [HttpGet]
        [SwaggerOperation(Summary = "Get friends list", Description = "Retrieves a paginated list of the authenticated user's friends.")]
        [SwaggerResponse(200, "Friends list retrieved successfully", typeof(Result))]
        public async Task<ActionResult<Result>> GetFriends([FromQuery]string userId,[FromQuery] PagingSpecParams specParams, CancellationToken ct)
        {
            var result = await _friendService.GetFriendsAsync(userId, specParams, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpGet("requests")]
        [SwaggerOperation(Summary = "Get pending friend requests", Description = "Retrieves a paginated list of pending friend requests for the authenticated user.")]
        [SwaggerResponse(200, "Pending friend requests retrieved successfully", typeof(Result))]
        [SwaggerResponse(404, "No pending friend requests found", typeof(Result))]
        public async Task<ActionResult<Result>> GetPendingFriendRequests([FromQuery] PagingSpecParams specParams, CancellationToken ct)
        {
            var result = await _friendService.GetPendingFriendRequestsAsync(User, specParams, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpPost("request/{addresseeId}")]
        [SwaggerOperation(Summary = "Send friend request", Description = "Sends a friend request to the specified user.")]
        [SwaggerResponse(200, "Request sent successfully", typeof(Result))]
        [SwaggerResponse(400, "Already friends or pending request", typeof(Result))]
        public async Task<ActionResult<Result>> SendFriendRequest(string addresseeId, CancellationToken ct)
        {
            var result = await _friendService.SendFriendRequestAsync(User, addresseeId, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpPatch("accept/{requesterId}")]
        [SwaggerOperation(Summary = "Accept friend request", Description = "Accepts a pending friend request from the specified user.")]
        [SwaggerResponse(200, "Request accepted successfully", typeof(Result))]
        [SwaggerResponse(404, "Request not found", typeof(Result))]
        public async Task<ActionResult<Result>> AcceptFriendRequest(string requesterId, CancellationToken ct)
        {
            var result = await _friendService.AcceptFriendRequestAsync(User, requesterId, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpPatch("reject/{requesterId}")]
        [SwaggerOperation(Summary = "Reject friend request", Description = "Rejects a pending friend request from the specified user.")]
        [SwaggerResponse(200, "Request rejected successfully", typeof(Result))]
        [SwaggerResponse(404, "Request not found", typeof(Result))]
        public async Task<ActionResult<Result>> RejectFriendRequest(string requesterId, CancellationToken ct)
        {
            var result = await _friendService.RejectFriendRequestAsync(User, requesterId, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpDelete("unfriend/{friendId}")]
        [SwaggerOperation(Summary = "Remove friend", Description = "Removes the specified user from the authenticated user's friends list.")]
        [SwaggerResponse(200, "Friend removed successfully", typeof(Result))]
        [SwaggerResponse(404, "Friendship not found", typeof(Result))]
        public async Task<ActionResult<Result>> Unfriend(string friendId, CancellationToken ct)
        {
            var result = await _friendService.UnfriendAsync(User, friendId, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpGet("following/{userId}")]
        [SwaggerOperation(Summary = "Get users followed by user", Description = "Retrieves a paginated list of users that the specified user is following.")]
        [SwaggerResponse(200, "Following list retrieved successfully", typeof(Result))]
        public async Task<ActionResult<Result>> GetFollowing(string userId, [FromQuery] PagingSpecParams specParams, CancellationToken ct)
        {
            var result = await _friendService.GetFollowingAsync(userId, specParams, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpGet("followers/{userId}")]
        [SwaggerOperation(Summary = "Get user's followers", Description = "Retrieves a paginated list of users who follow the specified user.")]
        [SwaggerResponse(200, "Followers retrieved successfully", typeof(Result))]
        public async Task<ActionResult<Result>> GetFollowers(string userId, [FromQuery] PagingSpecParams specParams, CancellationToken ct)
        {
            var result = await _friendService.GetFollowersAsync(userId, specParams, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpGet("suggestions")]
        [SwaggerOperation(Summary = "Get friend suggestions", Description = "Retrieves a paginated list of suggested friends for the authenticated user.")]
        [SwaggerResponse(200, "Suggestions retrieved successfully", typeof(Result))]
        public async Task<ActionResult<Result>> SuggestFriends([FromQuery] PagingSpecParams specParams, CancellationToken ct)
        {
            var result = await _friendService.SuggestFriendsAsync(User, specParams, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }
    }
}
