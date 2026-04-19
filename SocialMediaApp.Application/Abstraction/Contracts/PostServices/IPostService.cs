using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Common;
using SocialMediaApp.Application.DTOs.Post;
using SocialMediaApp.Application.DTOs.Share;
using SocialMediaApp.Core.Specifications._Common.Feed;
using System.Security.Claims;

namespace SocialMediaApp.Application.Abstraction.Contracts.PostServices
{
    public interface IPostService
    {
        Task<Result> CreatePostAsync(ClaimsPrincipal claimsPrincipal, PostToCreateDto dto, CancellationToken cancellationToken = default);
        Task<Result> GetPostsForUser(ClaimsPrincipal claimsPrincipal, string userId, PagingSpecParams pagingSpecParams, CancellationToken cancellationToken = default);
        Task<Result<int>> SharePostAsync(ClaimsPrincipal claimsPrincipal, PostShareDto dto, CancellationToken cancellationToken = default);
        Task<Result> DeletePostAsync(ClaimsPrincipal claimsPrincipal, int postId, CancellationToken cancellationToken = default);
        Task<Result> GetPostDetailsAsync(ClaimsPrincipal claimsPrincipal, int postId, CancellationToken cancellationToken = default);
    }
}
