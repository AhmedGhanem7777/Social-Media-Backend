using AutoMapper;
using Microsoft.Extensions.Localization;
using SocialMediaApp.Application.Abstraction.Contracts.Cache;
using SocialMediaApp.Application.Abstraction.Contracts.Like;
using SocialMediaApp.Application.Abstraction.Contracts.Notification;
using SocialMediaApp.Application.Abstraction.Results.Errors;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Common;
using SocialMediaApp.Application.DTOs.Likes;
using SocialMediaApp.Application.DTOs.User;

using SocialMediaApp.Application.Resources;
using SocialMediaApp.Core.Contracts.UnitOfWork;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Comments;
using SocialMediaApp.Core.Entities.Identity;
using SocialMediaApp.Core.Entities.Likes;
using SocialMediaApp.Core.Entities.Notifications;
using SocialMediaApp.Core.Entities.Posts;
using SocialMediaApp.Core.Entities.Reels;
using SocialMediaApp.Core.Specifications._Common.Feed;
using SocialMediaApp.Core.Specifications.Likes;
using System.Security.Claims;

namespace SocialMediaApp.Application.Services.Likes
{
    public class LikeService(IUnitOfWork _unitOfWork, IMapper _mapper, ICacheService _cache, INotificationService _notificationService, IStringLocalizer<SharedResource> _localizer) : ILikeService
    {
        // Toggles the like status of a content item and sends notifications for new likes.
        public async Task<Result<LikeToggleResponseDto>> ToggleLikeAsync(ClaimsPrincipal claimsPrincipal, int contentId, ContentType type, ReactionType reactionType, CancellationToken cancellationToken = default)

        {
            // Verify authorized user
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Result.Failure<LikeToggleResponseDto>(Error.Unauthorized);


            // Stories do not support likes
            if (type == ContentType.Story)
                return Result.Failure<LikeToggleResponseDto>(Error.BadRequest(_localizer["Like.StoriesNotSupported"]));


            // Check for existing like record
            var spec = new ExistingLikeSpecification(userId, type, contentId);
            var existingLike = await _unitOfWork.GetRepository<Like, int>().GetByIdWithSpecAsync(spec, cancellationToken);

            bool alreadyNotified = false;
            if (existingLike != null)
            {
                if (existingLike.Status == LikeStatus.Liked)
                {
                    if (existingLike.Reaction == reactionType)
                    {
                        // Update to unliked status
                        existingLike.Status = LikeStatus.Unliked;
                        _unitOfWork.GetRepository<Like, int>().Update(existingLike);
                        var unlikeResult = await _unitOfWork.CompleteAsync(cancellationToken);
                        if (unlikeResult > 0)
                        {
                            await InvalidateContentCacheAsync(userId, contentId, type, cancellationToken);
                            var likesCount = await _unitOfWork.GetRepository<Like, int>().CountAsync(new LikeByContentCountSpecification(contentId, type), cancellationToken);
                            var reactions = await GetReactionsSummaryAsync(contentId, type, cancellationToken);
                            return Result.Success(new LikeToggleResponseDto { LikesCount = likesCount, Message = _localizer["Like.Unliked"], Reactions = reactions });
                        }
                        return Result.Failure<LikeToggleResponseDto>(Error.InternalServerError);
                    }
                    else
                    {
                        // Update reaction type
                        existingLike.Reaction = reactionType;
                        _unitOfWork.GetRepository<Like, int>().Update(existingLike);
                        var updateResult = await _unitOfWork.CompleteAsync(cancellationToken);
                        if (updateResult > 0)
                        {
                            await InvalidateContentCacheAsync(userId, contentId, type, cancellationToken);
                            var likesCount = await _unitOfWork.GetRepository<Like, int>().CountAsync(new LikeByContentCountSpecification(contentId, type), cancellationToken);
                            var reactions = await GetReactionsSummaryAsync(contentId, type, cancellationToken);
                            return Result.Success(new LikeToggleResponseDto { LikesCount = likesCount, Message = _localizer["Like.Liked"], Reactions = reactions });
                        }
                        return Result.Failure<LikeToggleResponseDto>(Error.InternalServerError);
                    }
                }

                else
                {
                    // Update to liked status
                    existingLike.Status = LikeStatus.Liked;
                    existingLike.Reaction = reactionType;
                    _unitOfWork.GetRepository<Like, int>().Update(existingLike);
                    var relikeResult = await _unitOfWork.CompleteAsync(cancellationToken);
                    if (relikeResult > 0)
                    {
                        await InvalidateContentCacheAsync(userId, contentId, type, cancellationToken);
                        // Check if content owner was already notified to avoid spam
                        await SendLikeNotification(userId, contentId, type, cancellationToken);

                        var likesCount = await _unitOfWork.GetRepository<Like, int>().CountAsync(new LikeByContentCountSpecification(contentId, type), cancellationToken);
                        var reactions = await GetReactionsSummaryAsync(contentId, type, cancellationToken);
                        return Result.Success(new LikeToggleResponseDto { LikesCount = likesCount, Message = _localizer["Like.Liked"], Reactions = reactions });
                    }
                    return Result.Failure<LikeToggleResponseDto>(Error.InternalServerError);
                }

            }

            // Create new like record
            var like = new Like
            {
                UserId = userId,
                PostId = type == ContentType.Post ? contentId : null,
                ReelId = type == ContentType.Reel ? contentId : null,
                CommentId = type == ContentType.Comment ? contentId : null,
                Status = LikeStatus.Liked,
                Reaction = reactionType
            };

            await _unitOfWork.GetRepository<Like, int>().AddAsync(like, cancellationToken);
            var saveResult = await _unitOfWork.CompleteAsync(cancellationToken);

            if (saveResult > 0)
            {
                await InvalidateContentCacheAsync(userId, contentId, type, cancellationToken);
                // Handle notification for the new like
                await SendLikeNotification(userId, contentId, type, cancellationToken);

                var likesCount = await _unitOfWork.GetRepository<Like, int>().CountAsync(new LikeByContentCountSpecification(contentId, type), cancellationToken);
                var reactions = await GetReactionsSummaryAsync(contentId, type, cancellationToken);
                return Result.Success(new LikeToggleResponseDto { LikesCount = likesCount, Message = _localizer["Like.Liked"], Reactions = reactions });
            }

            return Result.Failure<LikeToggleResponseDto>(Error.InternalServerError);

        }

        // Retrieves a paginated list of users who liked a specific piece of content.
        public async Task<Result> GetUsersWhoLikedContentAsync(int contentId, ContentType ContentType, PagingSpecParams specParams, CancellationToken cancellationToken = default)
        {
            // Fetch likes with associated user data
            var spec = new LikeByContentWithUserSpecification(contentId, ContentType, specParams.PageIndex, specParams.PageSize);
            var likes = await _unitOfWork.GetRepository<Like, int>().GetAllWithSpecAsync(spec, cancellationToken: cancellationToken);
            
            // Get total like count for pagination
            var totalCount = await _unitOfWork.GetRepository<Like, int>().CountAsync(new LikeByContentCountSpecification(contentId, ContentType), cancellationToken);

            var users = likes.Select(l => l.User).ToList();
            var userDtos = _mapper.Map<IReadOnlyList<UserLikedDto>>(users);

            return Result.Success(new Pagination<UserLikedDto>(specParams.PageIndex, specParams.PageSize, totalCount, userDtos));
        }

        // Retrieves the reaction type summary (grouped counts) for a given content item.
        private async Task<List<ContentReactionSummaryDto>> GetReactionsSummaryAsync(int contentId, ContentType type, CancellationToken cancellationToken)
        {
            var likesSpec = new LikeByContentCountSpecification(contentId, type);
            var allLikes = await _unitOfWork.GetRepository<Like, int>().GetAllWithSpecAsync(likesSpec, cancellationToken: cancellationToken);

            return allLikes
                .GroupBy(l => l.Reaction)
                .Select(g => new ContentReactionSummaryDto
                {
                    ReactionType = g.Key.ToString(),
                    Count = g.Count()
                })
                .ToList();
        }

        // Internal helper to send a notification to the owner of the liked content.
        private async Task SendLikeNotification(string userId, int contentId, ContentType type, CancellationToken cancellationToken)
        {
            // Identify content owner ID
            string? contentOwnerId = type switch
            {
                ContentType.Post => (await _unitOfWork.GetRepository<Post, int>().GetByIdAsync(contentId, cancellationToken))?.UserId,
                ContentType.Reel => (await _unitOfWork.GetRepository<Reel, int>().GetByIdAsync(contentId, cancellationToken))?.UserId,
                ContentType.Comment => (await _unitOfWork.GetRepository<Comment, int>().GetByIdAsync(contentId, cancellationToken))?.UserId,
                _ => null
            };

            if (contentOwnerId != null && contentOwnerId != userId)
            {
                // Dispatch notification
                var actor = await _unitOfWork.GetRepository<ApplicationUser, string>().GetByIdAsync(userId, cancellationToken);
                var actorName = actor?.DisplayName ?? _localizer["Common.Someone"];
                var message = _localizer["Like.Notification", actorName, type.ToString().ToLower()];
                await _notificationService.SendNotificationAsync(contentOwnerId, userId, NotificationType.Like, contentId, message, cancellationToken);
            }
        }

        private async Task InvalidateContentCacheAsync(string actingUserId, int contentId, ContentType type, CancellationToken cancellationToken)
        {
            if (type == ContentType.Post)
            {
                var post = await _unitOfWork.GetRepository<Post, int>().GetByIdAsync(contentId, cancellationToken);
                _cache.Remove($"post-details-{contentId}-viewer-{actingUserId}");
                _cache.Remove($"feed-Post-{actingUserId}-p1-s5-tnone");
                _cache.Remove($"feed-Post-{actingUserId}-p1-s10-tnone");
                if (post != null)
                {
                    _cache.Remove($"posts-user-{post.UserId}-viewer-{actingUserId}-p1-s5");
                    _cache.Remove($"posts-user-{post.UserId}-viewer-{actingUserId}-p1-s10");
                }
            }
            else if (type == ContentType.Reel)
            {
                var reel = await _unitOfWork.GetRepository<Reel, int>().GetByIdAsync(contentId, cancellationToken);
                _cache.Remove($"reel-details-{contentId}-viewer-{actingUserId}");
                _cache.Remove($"feed-Reel-{actingUserId}-p1-s5-tnone");
                _cache.Remove($"feed-Reel-{actingUserId}-p1-s10-tnone");
                if (reel != null)
                {
                    _cache.Remove($"reels-user-{reel.UserId}-viewer-{actingUserId}-p1-s5");
                    _cache.Remove($"reels-user-{reel.UserId}-viewer-{actingUserId}-p1-s10");
                }
            }
        }
    }
}

