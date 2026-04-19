using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Common;
using SocialMediaApp.Application.DTOs.Likes;

using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Specifications._Common.Feed;
using System.Security.Claims;

namespace SocialMediaApp.Application.Abstraction.Contracts.Like
{
    public interface ILikeService
    {
        Task<Result<LikeToggleResponseDto>> ToggleLikeAsync(ClaimsPrincipal claimsPrincipal, int contentId, ContentType type, ReactionType reactionType, CancellationToken cancellationToken = default);

        Task<Result> GetUsersWhoLikedContentAsync(int contentId, ContentType ContentType, PagingSpecParams specParams, CancellationToken cancellationToken = default);
    }
}
