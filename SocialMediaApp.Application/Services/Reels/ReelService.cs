using AutoMapper;
using Microsoft.Extensions.Localization;
using SocialMediaApp.Application.Abstraction.Contracts.Cache;
using SocialMediaApp.Application.Abstraction.Contracts.FileService;
using SocialMediaApp.Application.Abstraction.Contracts.Notification;
using SocialMediaApp.Application.Abstraction.Contracts.Reel;
using SocialMediaApp.Application.Abstraction.Results.Errors;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Common;
using SocialMediaApp.Application.DTOs.Reels;
using SocialMediaApp.Application.Resources;
using SocialMediaApp.Core.Contracts.UnitOfWork;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Comments;
using SocialMediaApp.Core.Entities.Identity;
using SocialMediaApp.Core.Entities.Likes;
using SocialMediaApp.Core.Entities.Reels;
using SocialMediaApp.Core.Entities.Shares;
using SocialMediaApp.Core.Specifications._Common.Feed;
using SocialMediaApp.Core.Specifications.Comments;
using SocialMediaApp.Core.Specifications.Likes;
using SocialMediaApp.Core.Specifications.Reels;
using SocialMediaApp.Core.Specifications.Shares;
using System.Security.Claims;

namespace SocialMediaApp.Application.Services.Reels
{
    public class ReelService(IUnitOfWork _unitOfWork, IMapper _mapper, ICacheService _cache, INotificationService _notificationService, IFileService _fileService, IStringLocalizer<SharedResource> _localizer) : IReelService
    {
        private string GetUserReelsCacheKey(string userId, string viewerId, int pageIndex, int pageSize) => $"reels-user-{userId}-viewer-{viewerId}-p{pageIndex}-s{pageSize}";
        private string GetReelDetailsCacheKey(int reelId, string viewerId) => $"reel-details-{reelId}-viewer-{viewerId}";

        // Retrieves a paginated list of reels and shares associated with a specific user.
        public async Task<Result> GetReelsForUser(ClaimsPrincipal claimsPrincipal, string userId, PagingSpecParams pagingSpecParams, CancellationToken cancellationToken = default)
        {
            var currentUserId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (currentUserId is null) return Result.Failure(Error.Unauthorized);

            var cacheKey = GetUserReelsCacheKey(userId, currentUserId, pagingSpecParams.PageIndex, pagingSpecParams.PageSize);

            return await _cache.GetOrCreateAsync(cacheKey, async () =>
            {
                // Validate user existence
                var user = await _unitOfWork.GetRepository<ApplicationUser, string>().GetByIdAsync(userId);
                if (user is null) return Result.Failure(Error.NotFound(_localizer["User.NotFound"]));

                // Fetch both original reels and shared reels in a single query
                var spec = new UserReelsAndSharesSpecification(userId, pagingSpecParams.PageIndex, pagingSpecParams.PageSize);
                spec.Skip = 0;
                spec.Take = pagingSpecParams.PageIndex * pagingSpecParams.PageSize;
                var reels = await _unitOfWork.GetRepository<Reel, int>().GetAllWithSpecAsync(spec, cancellationToken: cancellationToken);

                // Map entities to DTOs
                var mappedReels = _mapper.Map<List<ReelDto>>(reels, opt => { opt.Items["CurrentUserId"] = currentUserId; });

                // Sort and paginate
                var allItems = mappedReels
                    .OrderByDescending(r => r.IsShared ? r.SharedAt ?? r.CreatedAt : r.CreatedAt)
                    .Skip((pagingSpecParams.PageIndex - 1) * pagingSpecParams.PageSize)
                    .Take(pagingSpecParams.PageSize)
                    .ToList();

                // Total count
                var totalCount = await _unitOfWork.GetRepository<Reel, int>().CountAsync(spec, cancellationToken);

                return Result.Success(new Pagination<ReelDto>(pagingSpecParams.PageIndex, pagingSpecParams.PageSize, totalCount, allItems));
            }, TimeSpan.FromMinutes(10));
        }

        // Uploads and creates a new reel, then notifies followers.
        public async Task<Result> CreateReelAsync(ClaimsPrincipal claimsPrincipal, ReelToCreateDto dto, CancellationToken cancellationToken = default)
        {
            // Verify authorized user
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Result.Failure(Error.Unauthorized);

            // Handle video media upload
            var uploadResult = await _fileService.UploadVideoAsync(dto.VideoUrl);

            if (!uploadResult.IsSuccess)
                return Result.Failure(Error.BadRequest(_localizer["Reel.UploadFailed"]));

            var thumbResult = await _fileService.CreateVideoThumbnailAsync(uploadResult.Data, cancellationToken: cancellationToken);

            // Persist reel record
            var reel = new Reel
            {
                UserId = userId,
                VideoUrl = uploadResult.IsSuccess ? uploadResult.Data : "",
                ThumbnailUrl = thumbResult.IsSuccess ? thumbResult.Data : null,
                Caption = dto.Caption
            };

            await _unitOfWork.GetRepository<Reel, int>().AddAsync(reel, cancellationToken);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result > 0)
            {
                // Invalidate cache
                _cache.Remove(GetUserReelsCacheKey(userId, userId, 1, 5));
                _cache.Remove(GetUserReelsCacheKey(userId, userId, 1, 10));
                _cache.Remove($"feed-Reel-{userId}-p1-s5-tnone");
                _cache.Remove($"feed-Reel-{userId}-p1-s10-tnone");

                // Dispatch notification to followers
                var actorName = claimsPrincipal.Identity?.Name ?? _localizer["Common.Someone"];
                string message = _localizer["Reel.NewNotification", actorName];
                await _notificationService.NotifyFollowersAsync(userId, NotificationType.NewReel, reel.Id, message, cancellationToken);
                return Result.Success();
            }

            return Result.Failure(Error.InternalServerError);
        }

        // Shares an existing reel and notifies the original owner.
        public async Task<Result<int>> ShareReelAsync(ClaimsPrincipal claimsPrincipal, ReelShareDto dto, CancellationToken cancellationToken = default)
        {
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Result.Failure<int>(Error.Unauthorized);

            // Verify reel existence
            var reel = await _unitOfWork.GetRepository<Reel, int>().GetByIdAsync(dto.ReelId);
            if (reel is null) return Result.Failure<int>(Error.NotFound(_localizer["Reel.NotFound"]));

            // Create a new Reel instance for the sharer's feed
            var sharedReel = new Reel
            {
                UserId = userId,
                VideoUrl = reel.VideoUrl,
                ThumbnailUrl = reel.ThumbnailUrl,
                Caption = reel.Caption,
                SharedFromReelId = dto.ReelId,
                SharedByUserId = userId,
                SharedCaption = dto.Caption,
                IsShared = true
            };

            // Also create an ItemShare log record
            var itemShare = new ItemShare
            {
                UserId = userId,
                ReelId = dto.ReelId,
                ContentType = ContentType.Reel,
                Caption = dto.Caption
            };

            await _unitOfWork.GetRepository<Reel, int>().AddAsync(sharedReel, cancellationToken);
            await _unitOfWork.GetRepository<ItemShare, int>().AddAsync(itemShare, cancellationToken);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result > 0)
            {
                // Invalidate cache
                _cache.Remove(GetUserReelsCacheKey(userId, userId, 1, 10));

                // Dispatch notification to the original creator
                var actor = await _unitOfWork.GetRepository<ApplicationUser, string>().GetByIdAsync(userId, cancellationToken);
                var actorName = actor?.DisplayName ?? _localizer["Common.Someone"];
                var message = _localizer["Reel.ShareNotification", actorName];
                await _notificationService.SendNotificationAsync(reel.UserId, userId, NotificationType.Share, reel.Id, message, cancellationToken);

                // Return updated share count (using the new model's count)
                var shareCountSpec = new ReelRepostsCountSpecification(dto.ReelId);
                var shareCount = await _unitOfWork.GetRepository<Reel, int>().CountAsync(shareCountSpec, cancellationToken);
                return Result.Success(shareCount);
            }

            return Result.Failure<int>(Error.InternalServerError);
        }
        // Deletes a reel if the requester is the owner OR the original creator in case of shares.
        // It also cleans up all shares (reposts) and related data to avoid DB constraint issues.
        public async Task<Result> DeleteReelAsync(ClaimsPrincipal claimsPrincipal, int reelId, CancellationToken cancellationToken = default)
        {
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Result.Failure(Error.Unauthorized);

            // Fetch reel with original info for ownership check
            var spec = new ReelWithOriginalCreatorSpecification(reelId);
            var reel = await _unitOfWork.GetRepository<Reel, int>().GetByIdWithSpecAsync(spec, cancellationToken);

            if (reel is null) return Result.Failure(Error.NotFound(_localizer["Reel.NotFound"]));

            // Check permissions (Poster or Original Creator)
            var isPoster = reel.UserId == userId;
            var isOriginalCreator = reel.IsShared && reel.SharedFromReel?.UserId == userId;

            if (!isPoster && !isOriginalCreator)
                return Result.Failure(Error.Forbidden(_localizer["Reel.DeleteForbidden"]));

            // If deleting an ORIGINAL reel, remove all its shares first (as requested)
            if (!reel.IsShared)
            {
                // 1. Delete all reposts (Reel records pointing to this one)
                var sharesSpec = new ReelSharesByOriginalReelSpecification(reelId);
                var shares = await _unitOfWork.GetRepository<Reel, int>().GetAllWithSpecAsync(sharesSpec, cancellationToken: cancellationToken);
                if (shares.Any())
                {
                    _unitOfWork.GetRepository<Reel, int>().DeleteRange(shares);
                }

                // 2. Delete all ItemShare log entries
                var itemSharesSpec = new ItemSharesByReelSpecification(reelId);
                var itemShares = await _unitOfWork.GetRepository<ItemShare, int>().GetAllWithSpecAsync(itemSharesSpec, cancellationToken: cancellationToken);
                if (itemShares.Any())
                {
                    _unitOfWork.GetRepository<ItemShare, int>().DeleteRange(itemShares);
                }
            }

            // Always clean up related items for the reel being directly deleted to avoid FK errors (NoAction)

            // Delete Likes
            var likesSpec = new LikesByReelSpecification(reelId);
            var likes = await _unitOfWork.GetRepository<Like, int>().GetAllWithSpecAsync(likesSpec, cancellationToken: cancellationToken);
            if (likes.Any()) _unitOfWork.GetRepository<Like, int>().DeleteRange(likes);

            // Delete Comments
            var commentsSpec = new CommentsByReelSpecification(reelId);
            var comments = await _unitOfWork.GetRepository<Comment, int>().GetAllWithSpecAsync(commentsSpec, cancellationToken: cancellationToken);
            if (comments.Any()) _unitOfWork.GetRepository<Comment, int>().DeleteRange(comments);

            // If it's a share record being deleted, also remove its specific ItemShare log entry if it wasn't handled in bulk
            if (reel.IsShared)
            {
                var itemShareSpec = new ItemShareByUserAndReelSpecification(reel.UserId, reel.SharedFromReelId!.Value);
                var itemShare = await _unitOfWork.GetRepository<ItemShare, int>().GetByIdWithSpecAsync(itemShareSpec, cancellationToken);
                if (itemShare is not null)
                {
                    _unitOfWork.GetRepository<ItemShare, int>().Delete(itemShare);
                }
            }

            // Finally delete the record itself
            _unitOfWork.GetRepository<Reel, int>().Delete(reel);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result > 0)
            {
                // Invalidate cache
                _cache.Remove(GetUserReelsCacheKey(userId, userId, 1, 5));
                _cache.Remove(GetUserReelsCacheKey(userId, userId, 1, 10));
                _cache.Remove(GetReelDetailsCacheKey(reelId, userId));
                _cache.Remove($"feed-Reel-{userId}-p1-s5-tnone");
                _cache.Remove($"feed-Reel-{userId}-p1-s10-tnone");
                return Result.Success();
            }

            return Result.Failure(Error.InternalServerError);
        }

        public async Task<Result> GetReelDetailsAsync(ClaimsPrincipal claimsPrincipal, int reelId, CancellationToken cancellationToken = default)
        {
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Result.Failure(Error.Unauthorized);

            var cacheKey = GetReelDetailsCacheKey(reelId, userId);

            return await _cache.GetOrCreateAsync(cacheKey, async () =>
            {
                var spec = new GetReelDetailsSpecification(reelId);
                var reel = await _unitOfWork.GetRepository<Reel, int>().GetByIdWithSpecAsync(spec, cancellationToken);

                if (reel is null) return Result.Failure(Error.NotFound(_localizer["Reel.NotFound"]));

                var mappedReel = _mapper.Map<ReelDto>(reel, opt => { opt.Items["CurrentUserId"] = userId; });

                return Result.Success(mappedReel);
            }, TimeSpan.FromMinutes(30));
        }
    }
}
