using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Common;
using SocialMediaApp.Application.DTOs.User;
using SocialMediaApp.Core.Specifications._Common.Feed;
using System.Security.Claims;

namespace SocialMediaApp.Application.Abstraction.Contracts.User
{
    public interface IUserService
    {
        Task<Result> GetUserProfileDetailsAsync(string userId, CancellationToken cancellationToken = default);
        Task<Result> UpdateUserProfileAsync(ClaimsPrincipal claimsPrincipal, UpdateUserDto dto, CancellationToken cancellationToken = default);
        Task<Result> UpdateSocialLinksAsync(ClaimsPrincipal claimsPrincipal, List<UpdateSocialLinkDto> socialLinks, CancellationToken cancellationToken = default);
        Task<Result> SearchUserAsync(ClaimsPrincipal claimsPrincipal, string query, PagingSpecParams pagingSpecParams, CancellationToken cancellationToken = default);
    }
}
