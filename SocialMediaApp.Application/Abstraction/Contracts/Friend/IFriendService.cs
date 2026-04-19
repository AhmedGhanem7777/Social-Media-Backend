using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Common;
using SocialMediaApp.Core.Specifications._Common.Feed;
using System.Security.Claims;

namespace SocialMediaApp.Application.Abstraction.Contracts.Friend
{
    public interface IFriendService
    {
        Task<Result> GetFriendsAsync(string userId, PagingSpecParams specParams, CancellationToken cancellationToken = default);
        Task<Result> GetPendingFriendRequestsAsync(ClaimsPrincipal userPrincipal, PagingSpecParams specParams, CancellationToken cancellationToken = default);
        Task<Result> SendFriendRequestAsync(ClaimsPrincipal userPrincipal, string addresseeId, CancellationToken cancellationToken = default);
        Task<Result> AcceptFriendRequestAsync(ClaimsPrincipal userPrincipal, string requesterId, CancellationToken cancellationToken = default);
        Task<Result> RejectFriendRequestAsync(ClaimsPrincipal userPrincipal, string requesterId, CancellationToken cancellationToken = default);
        Task<Result> UnfriendAsync(ClaimsPrincipal userPrincipal, string friendId, CancellationToken cancellationToken = default);
        Task<Result> GetFollowingAsync(string userId, PagingSpecParams specParams, CancellationToken cancellationToken = default);
        Task<Result> GetFollowersAsync(string userId, PagingSpecParams specParams, CancellationToken cancellationToken = default);
        Task<Result> SuggestFriendsAsync(ClaimsPrincipal claimsPrincipal, PagingSpecParams specParams, CancellationToken cancellationToken = default);
    }
}
