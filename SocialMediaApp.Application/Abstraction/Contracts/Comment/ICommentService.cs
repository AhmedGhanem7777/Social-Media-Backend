using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Common;
using SocialMediaApp.Application.DTOs.Comment;
using SocialMediaApp.Core.Specifications._Common.Feed;
using System.Security.Claims;

namespace SocialMediaApp.Application.Abstraction.Contracts.Comment
{
    public interface ICommentService
    {
        Task<Result<int>> AddCommentAsync(ClaimsPrincipal claimsPrincipal, AddCommentDto dto, CancellationToken cancellationToken = default);
        Task<Result> GetCommentsForSpecificContentAsync(ClaimsPrincipal claimsPrincipal, CommentsDto dto, PagingSpecParams pagingSpecParams, CancellationToken cancellationToken = default);
        Task<Result> UpdateCommentAsync(ClaimsPrincipal claimsPrincipal, UpdateCommentDto dto, CancellationToken cancellationToken = default);
        Task<Result> DeleteCommentAsync(ClaimsPrincipal claimsPrincipal, int commentId, CancellationToken cancellationToken = default);
        Task<Result> GetRepliesForCommentAsync(ClaimsPrincipal claimsPrincipal, int commentId, PagingSpecParams pagingSpecParams, CancellationToken cancellationToken = default);
        Task<Result> GetUsersWhoCommentedAsync(ClaimsPrincipal claimsPrincipal, CommentsDto dto, PagingSpecParams pagingSpecParams, CancellationToken cancellationToken = default);
    }
}
