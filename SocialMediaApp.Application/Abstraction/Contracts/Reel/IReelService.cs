using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Common;
using SocialMediaApp.Application.DTOs.Reels;
using SocialMediaApp.Application.DTOs.Share;
using SocialMediaApp.Core.Specifications._Common.Feed;
using System.Security.Claims;

namespace SocialMediaApp.Application.Abstraction.Contracts.Reel
{
    public interface IReelService
    {
        Task<Result> GetReelsForUser(ClaimsPrincipal claimsPrincipal, string userId, PagingSpecParams pagingSpecParams, CancellationToken cancellationToken = default);
        Task<Result> CreateReelAsync(ClaimsPrincipal claimsPrincipal, ReelToCreateDto dto, CancellationToken cancellationToken = default);
        Task<Result<int>> ShareReelAsync(ClaimsPrincipal claimsPrincipal, ReelShareDto dto, CancellationToken cancellationToken = default);
        Task<Result> DeleteReelAsync(ClaimsPrincipal claimsPrincipal, int reelId, CancellationToken cancellationToken = default);
        Task<Result> GetReelDetailsAsync(ClaimsPrincipal claimsPrincipal, int reelId, CancellationToken cancellationToken = default);
    }
}
