using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Specifications._Common.Feed;
using System.Security.Claims;

namespace SocialMediaApp.Application.Abstraction.Contracts.FeedService
{
    public interface IFeedService
    {
        Task<Result> GetUserContentFeedAsync(ClaimsPrincipal claimsPrincipal, ContentType ContentType, PagingSpecParams specParams, string? userId = null, CancellationToken cancellationToken = default);
    }
}
