using AutoMapper;
using Microsoft.Extensions.Localization;
using SocialMediaApp.Application.Abstraction.Contracts.Cache;
using SocialMediaApp.Application.Abstraction.Contracts.Comment;
using SocialMediaApp.Application.Abstraction.Contracts.Notification;
using SocialMediaApp.Application.Abstraction.Results.Errors;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Comment;
using SocialMediaApp.Application.DTOs.Common;
using SocialMediaApp.Application.Resources;
using SocialMediaApp.Core.Contracts.UnitOfWork;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Comments;
using SocialMediaApp.Core.Entities.Identity;
using SocialMediaApp.Core.Entities.Likes;
using SocialMediaApp.Core.Entities.Posts;
using SocialMediaApp.Core.Entities.Reels;
using SocialMediaApp.Core.Specifications._Common.Feed;
using SocialMediaApp.Core.Specifications.Comments;
using SocialMediaApp.Core.Specifications.Likes;
using System.Security.Claims;

namespace SocialMediaApp.Application.Services.Comments
{
    public class CommentService(IUnitOfWork _unitOfWork, IMapper _mapper, ICacheService _cache, INotificationService _notificationService, IStringLocalizer<SharedResource> _localizer) : ICommentService
    {
        private string GetCommentsCacheKey(int contentId, ContentType contentType, string viewerId, int pageIndex, int pageSize) 
            => $"comments-{contentType}-{contentId}-viewer-{viewerId}-p{pageIndex}-s{pageSize}";
        
        private string GetRepliesCacheKey(int commentId, string viewerId, int pageIndex, int pageSize) 
            => $"replies-{commentId}-viewer-{viewerId}-p{pageIndex}-s{pageSize}";

        private string GetCommentersCacheKey(int contentId, ContentType contentType, string viewerId, int pageIndex, int pageSize) 
            => $"commenters-{contentType}-{contentId}-viewer-{viewerId}-p{pageIndex}-s{pageSize}";

        // Adds a new comment or reply to specified content (post/reel).
        public async Task<Result<int>> AddCommentAsync(ClaimsPrincipal claimsPrincipal, AddCommentDto dto, CancellationToken cancellationToken = default)
        {
            // Verify authorized user
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Result.Failure<int>(Error.Unauthorized);

            // Stories do not support comments
            if (dto.ContentType == ContentType.Story)
                return Result.Failure<int>(Error.BadRequest(_localizer["Comment.StoriesNotAllowed"]));

            // Verify existence of target content
            Post? post = null;
            Reel? reel = null;
            if (dto.ContentType == ContentType.Post)
                post = await _unitOfWork.GetRepository<Post, int>().GetByIdAsync(dto.ContentId, cancellationToken);
            else if (dto.ContentType == ContentType.Reel)
                reel = await _unitOfWork.GetRepository<Reel, int>().GetByIdAsync(dto.ContentId, cancellationToken);

            if (post is null && reel is null)
                return Result.Failure<int>(Error.NotFound(_localizer["Report.ContentNotFound"]));

            // Check if it's a valid reply
            Comment? parentComment = null;
            if (dto.ParentCommentId.HasValue)
            {
                parentComment = await _unitOfWork.GetRepository<Comment, int>().GetByIdAsync(dto.ParentCommentId.Value, cancellationToken);
                if (parentComment == null) return Result.Failure<int>(Error.NotFound(_localizer["Comment.ParentNotFound"]));
            }

            // Persistence
            var comment = new Comment
            {
                UserId = userId,
                Content = dto.Text,
                PostId = dto.ContentType == ContentType.Post ? dto.ContentId : null,
                ReelId = dto.ContentType == ContentType.Reel ? dto.ContentId : null,
                ParentCommentId = dto.ParentCommentId
            };

            await _unitOfWork.GetRepository<Comment, int>().AddAsync(comment, cancellationToken);
            var persistenceResult = await _unitOfWork.CompleteAsync(cancellationToken);

            if (persistenceResult <= 0)
                return Result.Failure<int>(Error.InternalServerError);

            // Invalidate comment caches
            _cache.Remove(GetCommentsCacheKey(dto.ContentId, dto.ContentType, userId, 1, 5));
            _cache.Remove(GetCommentsCacheKey(dto.ContentId, dto.ContentType, userId, 1, 10));
            if (dto.ParentCommentId.HasValue)
            {
                _cache.Remove(GetRepliesCacheKey(dto.ParentCommentId.Value, userId, 1, 5));
                _cache.Remove(GetRepliesCacheKey(dto.ParentCommentId.Value, userId, 1, 10));
            }
            _cache.Remove(GetCommentersCacheKey(dto.ContentId, dto.ContentType, userId, 1, 5));
            _cache.Remove(GetCommentersCacheKey(dto.ContentId, dto.ContentType, userId, 1, 10));

            // Invalidate post/reel and feed caches for the acting user and author
            var actingUserId = userId;
            var authorId = post?.UserId ?? reel?.UserId;

            if (dto.ContentType == ContentType.Post)
            {
                _cache.Remove($"post-details-{dto.ContentId}-viewer-{actingUserId}");
                _cache.Remove($"feed-Post-{actingUserId}-p1-s5-tnone");
                _cache.Remove($"feed-Post-{actingUserId}-p1-s10-tnone");
                if (authorId != null)
                {
                    _cache.Remove($"posts-user-{authorId}-viewer-{actingUserId}-p1-s5");
                    _cache.Remove($"posts-user-{authorId}-viewer-{actingUserId}-p1-s10");
                }
            }
            else if (dto.ContentType == ContentType.Reel)
            {
                _cache.Remove($"reel-details-{dto.ContentId}-viewer-{actingUserId}");
                _cache.Remove($"feed-Reel-{actingUserId}-p1-s5-tnone");
                _cache.Remove($"feed-Reel-{actingUserId}-p1-s10-tnone");
                if (authorId != null)
                {
                    _cache.Remove($"reels-user-{authorId}-viewer-{actingUserId}-p1-s5");
                    _cache.Remove($"reels-user-{authorId}-viewer-{actingUserId}-p1-s10");
                }
            }

            // Calculate new total comment count
            var countSpec = new TotalCommentsForContentCountSpecification(dto.ContentId, dto.ContentType);
            var totalCount = await _unitOfWork.GetRepository<Comment, int>().CountAsync(countSpec, cancellationToken);

            // Handle notifications
            var actor = await _unitOfWork.GetRepository<ApplicationUser, string>().GetByIdAsync(userId, cancellationToken);
            var actorName = actor?.DisplayName ?? "Someone";

            if (parentComment is not null)
            {
                // Notify parent comment owner of the reply
                if (parentComment.UserId != userId)
                {
                    var message = _localizer["Comment.ReplyNotification", actorName];
                    await _notificationService.SendNotificationAsync(parentComment.UserId, userId, NotificationType.Comment, comment.Id, message, cancellationToken);
                }
            }
            else
            {
                // Notify content owner of the comment
                var contentOwnerId = post?.UserId ?? reel?.UserId;
                if (contentOwnerId is not null && contentOwnerId != userId)
                {
                    var contentType = dto.ContentType.ToString().ToLower();
                    var message = _localizer["Comment.Notification", actorName, contentType];
                    await _notificationService.SendNotificationAsync(contentOwnerId, userId, NotificationType.Comment, comment.Id, message, cancellationToken);
                }
            }

            return Result.Success(totalCount);
        }

        // Retrieves paginated comments for a specific post or reel.
        public async Task<Result> GetCommentsForSpecificContentAsync(ClaimsPrincipal claimsPrincipal, CommentsDto dto, PagingSpecParams pagingSpecParams, CancellationToken cancellationToken = default)
        {
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            var cacheKey = GetCommentsCacheKey(dto.ContentId, dto.ContentType, userId ?? string.Empty, pagingSpecParams.PageIndex, pagingSpecParams.PageSize);

            return await _cache.GetOrCreateAsync(cacheKey, async () =>
            {
                // Fetch comments and total count
                var spec = new CommentsForContentSpecification(dto.ContentId, dto.ContentType, pagingSpecParams.PageIndex, pagingSpecParams.PageSize);
                var comments = await _unitOfWork.GetRepository<Comment, int>().GetAllWithSpecAsync(spec, cancellationToken: cancellationToken);

                var countSpec = new CommentsForContentWithCountsSpecification(dto.ContentId, dto.ContentType);
                var totalCount = await _unitOfWork.GetRepository<Comment, int>().CountAsync(countSpec, cancellationToken);

                var commentDtos = _mapper.Map<IReadOnlyList<Comment>, IReadOnlyList<CommentToReturnDto>>(comments,
                    opt => opt.Items["CurrentUserId"] = userId ?? string.Empty);

                return Result.Success(new Pagination<CommentToReturnDto>(pagingSpecParams.PageIndex, pagingSpecParams.PageSize, totalCount, commentDtos));
            }, TimeSpan.FromMinutes(5));
        }

        // Updates the text content of an existing comment.
        public async Task<Result> UpdateCommentAsync(ClaimsPrincipal claimsPrincipal, UpdateCommentDto dto, CancellationToken cancellationToken = default)
        {
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Result.Failure(Error.Unauthorized);

            // Verify ownership
            var comment = await _unitOfWork.GetRepository<Comment, int>().GetByIdAsync(dto.CommentId);
            if (comment == null) return Result.Failure(Error.NotFound(_localizer["Comment.NotFound"]));

            if (comment.UserId != userId) return Result.Failure(Error.Forbidden(_localizer["Comment.UpdateForbidden"]));

            comment.Content = dto.Content;
            _unitOfWork.GetRepository<Comment, int>().Update(comment);
            
            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            
            if (result > 0)
            {
                // Invalidate comment caches
                if (comment.PostId.HasValue)
                {
                    _cache.Remove(GetCommentsCacheKey(comment.PostId.Value, ContentType.Post, userId, 1, 5));
                    _cache.Remove(GetCommentsCacheKey(comment.PostId.Value, ContentType.Post, userId, 1, 10));
                }
                else if (comment.ReelId.HasValue)
                {
                    _cache.Remove(GetCommentsCacheKey(comment.ReelId.Value, ContentType.Reel, userId, 1, 5));
                    _cache.Remove(GetCommentsCacheKey(comment.ReelId.Value, ContentType.Reel, userId, 1, 10));
                }

                if (comment.ParentCommentId.HasValue)
                {
                    _cache.Remove(GetRepliesCacheKey(comment.ParentCommentId.Value, userId, 1, 5));
                    _cache.Remove(GetRepliesCacheKey(comment.ParentCommentId.Value, userId, 1, 10));
                }

                // Invalidate post/reel caches
                var actingUserId = userId;
                if (comment.PostId.HasValue)
                {
                    _cache.Remove($"post-details-{comment.PostId.Value}-viewer-{actingUserId}");
                    _cache.Remove($"feed-Post-{actingUserId}-p1-s5-tnone");
                    _cache.Remove($"feed-Post-{actingUserId}-p1-s10-tnone");
                }
                else if (comment.ReelId.HasValue)
                {
                    _cache.Remove($"reel-details-{comment.ReelId.Value}-viewer-{actingUserId}");
                    _cache.Remove($"feed-Reel-{actingUserId}-p1-s5-tnone");
                    _cache.Remove($"feed-Reel-{actingUserId}-p1-s10-tnone");
                }

                return Result.Success();
            }

            return Result.Failure(Error.InternalServerError);
        }

        // Deletes an existing comment and its associated threads.
        public async Task<Result> DeleteCommentAsync(ClaimsPrincipal claimsPrincipal, int commentId, CancellationToken cancellationToken = default)
        {
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Result.Failure(Error.Unauthorized);

            // Verify ownership
            var comment = await _unitOfWork.GetRepository<Comment, int>().GetByIdAsync(commentId);
            if (comment == null) return Result.Failure(Error.NotFound(_localizer["Comment.NotFound"]));

            if (comment.UserId != userId) return Result.Failure(Error.Forbidden(_localizer["Comment.DeleteForbidden"]));

            _unitOfWork.GetRepository<Comment, int>().Delete(comment);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result > 0)
            {
                // Invalidate comment caches
                if (comment.PostId.HasValue)
                {
                    _cache.Remove(GetCommentsCacheKey(comment.PostId.Value, ContentType.Post, userId, 1, 5));
                    _cache.Remove(GetCommentsCacheKey(comment.PostId.Value, ContentType.Post, userId, 1, 10));
                }
                else if (comment.ReelId.HasValue)
                {
                    _cache.Remove(GetCommentsCacheKey(comment.ReelId.Value, ContentType.Reel, userId, 1, 5));
                    _cache.Remove(GetCommentsCacheKey(comment.ReelId.Value, ContentType.Reel, userId, 1, 10));
                }

                if (comment.ParentCommentId.HasValue)
                {
                    _cache.Remove(GetRepliesCacheKey(comment.ParentCommentId.Value, userId, 1, 5));
                    _cache.Remove(GetRepliesCacheKey(comment.ParentCommentId.Value, userId, 1, 10));
                }

                // Invalidate post/reel caches
                var actingUserId = userId;
                if (comment.PostId.HasValue)
                {
                    _cache.Remove($"post-details-{comment.PostId.Value}-viewer-{actingUserId}");
                    _cache.Remove($"feed-Post-{actingUserId}-p1-s5-tnone");
                    _cache.Remove($"feed-Post-{actingUserId}-p1-s10-tnone");
                }
                else if (comment.ReelId.HasValue)
                {
                    _cache.Remove($"reel-details-{comment.ReelId.Value}-viewer-{actingUserId}");
                    _cache.Remove($"feed-Reel-{actingUserId}-p1-s5-tnone");
                    _cache.Remove($"feed-Reel-{actingUserId}-p1-s10-tnone");
                }

                return Result.Success();
            }

            return Result.Failure(Error.InternalServerError);
        }

        // Retrieves paginated replies for a parent comment.
        public async Task<Result> GetRepliesForCommentAsync(ClaimsPrincipal claimsPrincipal, int commentId, PagingSpecParams pagingSpecParams, CancellationToken cancellationToken = default)
        {
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            var cacheKey = GetRepliesCacheKey(commentId, userId ?? string.Empty, pagingSpecParams.PageIndex, pagingSpecParams.PageSize);

            return await _cache.GetOrCreateAsync(cacheKey, async () =>
            {
                // Fetch replies and total count
                var spec = new RepliesForCommentSpecification(commentId, pagingSpecParams.PageIndex, pagingSpecParams.PageSize);
                var replies = await _unitOfWork.GetRepository<Comment, int>().GetAllWithSpecAsync(spec, cancellationToken: cancellationToken);

                var countSpec = new RepliesForCommentCountSpecification(commentId);
                var count = await _unitOfWork.GetRepository<Comment, int>().CountAsync(countSpec, cancellationToken);

                var replyDtos = _mapper.Map<IReadOnlyList<Comment>, IReadOnlyList<CommentToReturnDto>>(replies,
                    opt => opt.Items["CurrentUserId"] = userId ?? string.Empty);

                return Result.Success(new Pagination<CommentToReturnDto>(pagingSpecParams.PageIndex, pagingSpecParams.PageSize, count, replyDtos));
            }, TimeSpan.FromMinutes(5));
        }

        // Retrieves user summaries for everyone who commented on a specific item.
        public async Task<Result> GetUsersWhoCommentedAsync(ClaimsPrincipal claimsPrincipal, CommentsDto dto, PagingSpecParams pagingSpecParams, CancellationToken cancellationToken = default)
        {
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            var cacheKey = GetCommentersCacheKey(dto.ContentId, dto.ContentType, userId ?? string.Empty, pagingSpecParams.PageIndex, pagingSpecParams.PageSize);

            return await _cache.GetOrCreateAsync(cacheKey, async () =>
            {
                // Fetch commenters using specification
                var spec = new CommentersForContentSpecification(dto.ContentId, dto.ContentType, pagingSpecParams.PageIndex, pagingSpecParams.PageSize);
                var users = await _unitOfWork.GetRepository<ApplicationUser, string>().GetAllWithSpecAsync(spec, cancellationToken: cancellationToken);

                var countSpec = new CommentersForContentCountSpecification(dto.ContentId, dto.ContentType);
                var totalCount = await _unitOfWork.GetRepository<ApplicationUser, string>().CountAsync(countSpec, cancellationToken);

                var commenterDtos = _mapper.Map<IReadOnlyList<ApplicationUser>, IReadOnlyList<CommenterDto>>(users,
                     opt => opt.Items["CurrentUserId"] = userId ?? string.Empty);

                return Result.Success(new Pagination<CommenterDto>(pagingSpecParams.PageIndex, pagingSpecParams.PageSize, totalCount, commenterDtos));
            }, TimeSpan.FromMinutes(30));
        }
    }
}
