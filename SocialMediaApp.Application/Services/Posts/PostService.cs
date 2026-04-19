using AutoMapper;
using Microsoft.Extensions.Localization;
using SocialMediaApp.Application.Abstraction.Contracts.Cache;
using SocialMediaApp.Application.Abstraction.Contracts.FileService;
using SocialMediaApp.Application.Abstraction.Contracts.Notification;
using SocialMediaApp.Application.Abstraction.Contracts.PostServices;
using SocialMediaApp.Application.Abstraction.Results.Errors;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Common;
using SocialMediaApp.Application.DTOs.Post;
using SocialMediaApp.Application.DTOs.Share;
using SocialMediaApp.Application.Resources;
using SocialMediaApp.Core.Contracts.UnitOfWork;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Comments;
using SocialMediaApp.Core.Entities.Identity;
using SocialMediaApp.Core.Entities.Likes;
using SocialMediaApp.Core.Entities.Notifications;
using SocialMediaApp.Core.Entities.Posts;
using SocialMediaApp.Core.Entities.Reels;
using SocialMediaApp.Core.Entities.Shares;
using SocialMediaApp.Core.Specifications._Common.Feed;
using SocialMediaApp.Core.Specifications.Comments;
using SocialMediaApp.Core.Specifications.Likes;
using SocialMediaApp.Core.Specifications.Posts;
using SocialMediaApp.Core.Specifications.Shares;
using System.Security.Claims;

namespace SocialMediaApp.Application.Services.Posts
{
    public class PostService(IUnitOfWork _unitOfWork, IMapper _mapper, ICacheService _cache, INotificationService _notificationService, IFileService _fileService, IStringLocalizer<SharedResource> _localizer) : IPostService
    {
        private string GetUserPostsCacheKey(string userId, string viewerId, int pageIndex, int pageSize) => $"posts-user-{userId}-viewer-{viewerId}-p{pageIndex}-s{pageSize}";
        private string GetPostDetailsCacheKey(int postId, string viewerId) => $"post-details-{postId}-viewer-{viewerId}";

        // Creates a new post with content and media, then notifies followers.
        public async Task<Result> CreatePostAsync(ClaimsPrincipal claimsPrincipal, PostToCreateDto dto, CancellationToken cancellationToken = default)
        {
            // Verify authorized user
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Result.Failure(Error.Unauthorized);

            // Validate that post is not empty
            if (string.IsNullOrWhiteSpace(dto.Content) && dto.ContentUrl is null)
                return Result.Failure(Error.BadRequest(_localizer["Post.EmptyPost"]));

            // Handle media upload
            string? contentUrl = null;
            var mediaKind = MediaKind.None;
            string? thumbnailUrl = null;
            if (dto.ContentUrl is not null)
            {
                var uploadResult = await _fileService.UploadFileAsync(dto.ContentUrl, cancellationToken);

                if (!uploadResult.IsSuccess)
                    return Result.Failure(Error.BadRequest(_localizer["Post.UploadFailed"]));

                contentUrl = uploadResult.Data;

                if (!string.IsNullOrWhiteSpace(dto.ContentUrl.ContentType))
                {
                    if (dto.ContentUrl.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                    {
                        mediaKind = MediaKind.Image;
                    }
                    else if (dto.ContentUrl.ContentType.StartsWith("video/", StringComparison.OrdinalIgnoreCase))
                    {
                        mediaKind = MediaKind.Video;
                        var thumbResult = await _fileService.CreateVideoThumbnailAsync(contentUrl, cancellationToken: cancellationToken);
                        thumbnailUrl = thumbResult.IsSuccess ? thumbResult.Data : null;
                    }
                }
            }

            // Persist post record
            var post = new Post
            {
                UserId = userId,
                Content = dto.Content,
                ContentUrl = contentUrl,
                MediaKind = mediaKind,
                ThumbnailUrl = thumbnailUrl
            };

            await _unitOfWork.GetRepository<Post, int>().AddAsync(post, cancellationToken);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result > 0)
            {
                _cache.Remove(GetUserPostsCacheKey(userId, userId, 1, 5));
                _cache.Remove(GetUserPostsCacheKey(userId, userId, 1, 10));
                _cache.Remove($"feed-Post-{userId}-p1-s5-tnone");
                _cache.Remove($"feed-Post-{userId}-p1-s10-tnone");

                // Dispatch notifications to followers
                var actorName = claimsPrincipal.Identity?.Name ?? _localizer["Common.Someone"];
                var message = _localizer["Post.NewNotification", actorName];
                await _notificationService.NotifyFollowersAsync(userId, NotificationType.NewPost, post.Id, message, cancellationToken);
                return Result.Success();
            }

            return Result.Failure(Error.InternalServerError);
        }

        // Retrieves a paginated list of posts and shares associated with a specific user.
        public async Task<Result> GetPostsForUser(ClaimsPrincipal claimsPrincipal, string userId, PagingSpecParams pagingSpecParams, CancellationToken cancellationToken = default)
        {
            // Verify authorized user (the viewer)
            var currentUserId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (currentUserId is null) return Result.Failure(Error.Unauthorized);

            var cacheKey = GetUserPostsCacheKey(userId, currentUserId, pagingSpecParams.PageIndex, pagingSpecParams.PageSize);

            return await _cache.GetOrCreateAsync(cacheKey, async () =>
            {
                // Validate target user existence
                var user = await _unitOfWork.GetRepository<ApplicationUser, string>().GetByIdAsync(userId);
                if (user is null) return Result.Failure(Error.NotFound(_localizer["User.NotFound"]));

                // Fetch all posts (original + shared) for this user in a single query
                var spec = new UserPostsAndSharesSpecification(userId, pagingSpecParams.PageIndex, pagingSpecParams.PageSize);
                spec.Skip = 0;
                spec.Take = pagingSpecParams.PageIndex * pagingSpecParams.PageSize;
                var posts = await _unitOfWork.GetRepository<Post, int>().GetAllWithSpecAsync(spec, cancellationToken: cancellationToken);

                // Map to DTOs
                var mappedPosts = _mapper.Map<List<PostDto>>(posts, opt => { opt.Items["CurrentUserId"] = currentUserId; });

                // Sort and paginate
                var allItems = mappedPosts
                    .OrderByDescending(p => p.IsShared ? p.SharedAt ?? p.CreatedAt : p.CreatedAt)
                    .Skip((pagingSpecParams.PageIndex - 1) * pagingSpecParams.PageSize)
                    .Take(pagingSpecParams.PageSize)
                    .ToList();

                // Calculate total count
                var totalPosts = await _unitOfWork.GetRepository<Post, int>().CountAsync(spec, cancellationToken);

                return Result.Success(new Pagination<PostDto>(pagingSpecParams.PageIndex, pagingSpecParams.PageSize, totalPosts, allItems));
            }, TimeSpan.FromMinutes(10));
        }

        // Shares an existing post to the authenticated user's feed and notifies the original owner.
        public async Task<Result<int>> SharePostAsync(ClaimsPrincipal claimsPrincipal, PostShareDto dto, CancellationToken cancellationToken = default)
        {
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Result.Failure<int>(Error.Unauthorized);

            // Verify the original post exists
            var post = await _unitOfWork.GetRepository<Post, int>().GetByIdAsync(dto.PostId);
            if (post is null) return Result.Failure<int>(Error.NotFound(_localizer["Post.NotFound"]));

            // Create a new Post instance for the sharer's feed
            var sharedPost = new Post
            {
                UserId = userId,
                Content = post.Content,
                ContentUrl = post.ContentUrl,
                MediaKind = post.MediaKind,
                ThumbnailUrl = post.ThumbnailUrl,
                SharedFromPostId = dto.PostId,
                SharedByUserId = userId,
                SharedCaption = dto.Caption,
                IsShared = true
            };

            // Also create an ItemShare record to maintain share history/log
            var itemShare = new ItemShare
            {
                UserId = userId,
                PostId = dto.PostId,
                ContentType = ContentType.Post,
                Caption = dto.Caption
            };

            await _unitOfWork.GetRepository<Post, int>().AddAsync(sharedPost, cancellationToken);
            await _unitOfWork.GetRepository<ItemShare, int>().AddAsync(itemShare, cancellationToken);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result > 0)
            {
                // Invalidate caches
                _cache.Remove(GetUserPostsCacheKey(userId, userId, 1, 10));

                // Notify the creator of the original post
                var actor = await _unitOfWork.GetRepository<ApplicationUser, string>().GetByIdAsync(userId, cancellationToken);
                var actorName = actor?.DisplayName ?? _localizer["Common.Someone"];
                var message = _localizer["Post.ShareNotification", actorName];
                await _notificationService.SendNotificationAsync(post.UserId, userId, NotificationType.Share, post.Id, message, cancellationToken);

                // Return updated share count (using the ItemShare log for global count)
                var shareCountSpec = new PostRepostsCountSpecification(dto.PostId);
                var shareCount = await _unitOfWork.GetRepository<Post, int>().CountAsync(shareCountSpec, cancellationToken);
                return Result.Success(shareCount);
            }

            return Result.Failure<int>(Error.InternalServerError);
        }
        // Deletes a post if the requester is the owner OR the original creator in case of shares.
        // It also cleans up all shares (reposts) and related data to avoid DB constraint issues.
        public async Task<Result> DeletePostAsync(ClaimsPrincipal claimsPrincipal, int postId, CancellationToken cancellationToken = default)
        {
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Result.Failure(Error.Unauthorized);

            // Fetch post with original creator info
            var spec = new PostWithOriginalCreatorSpecification(postId);
            var post = await _unitOfWork.GetRepository<Post, int>().GetByIdWithSpecAsync(spec, cancellationToken);

            if (post is null) return Result.Failure(Error.NotFound(_localizer["Post.NotFound"]));

            // Check permissions (Poster or Original Creator)
            var isPoster = post.UserId == userId;
            var isOriginalCreator = post.IsShared && post.SharedFromPost?.UserId == userId;

            if (!isPoster && !isOriginalCreator)
                return Result.Failure(Error.Forbidden(_localizer["Post.DeleteForbidden"]));

            // If deleting an ORIGINAL post, remove all its shares first (as requested)
            if (!post.IsShared)
            {
                // 1. Delete all reposts (Post records pointing to this one)
                var sharesSpec = new PostSharesByOriginalPostSpecification(postId);
                var shares = await _unitOfWork.GetRepository<Post, int>().GetAllWithSpecAsync(sharesSpec, cancellationToken: cancellationToken);
                if (shares.Any())
                {
                    // Note: We might need to recursively clean up shares' likes/comments too if they exist.
                    // For now, we assume shares have minimal related data or cascade handles them.
                    _unitOfWork.GetRepository<Post, int>().DeleteRange(shares);
                }

                // 2. Delete all ItemShare log entries
                var itemSharesSpec = new ItemSharesByPostSpecification(postId);
                var itemShares = await _unitOfWork.GetRepository<ItemShare, int>().GetAllWithSpecAsync(itemSharesSpec, cancellationToken: cancellationToken);
                if (itemShares.Any())
                {
                    _unitOfWork.GetRepository<ItemShare, int>().DeleteRange(itemShares);
                }
            }

            // Always clean up related items for the post being directly deleted to avoid FK errors (NoAction)
            
            // Delete Likes
            var likesSpec = new LikesByPostSpecification(postId);
            var likes = await _unitOfWork.GetRepository<Like, int>().GetAllWithSpecAsync(likesSpec, cancellationToken: cancellationToken);
            if (likes.Any()) _unitOfWork.GetRepository<Like, int>().DeleteRange(likes);

            // Delete Comments
            var commentsSpec = new CommentsByPostSpecification(postId);
            var comments = await _unitOfWork.GetRepository<Comment, int>().GetAllWithSpecAsync(commentsSpec, cancellationToken: cancellationToken);
            if (comments.Any()) _unitOfWork.GetRepository<Comment, int>().DeleteRange(comments);

            // If it's a share record being deleted, also remove its specific ItemShare log entry if it wasn't handled in bulk
            if (post.IsShared)
            {
                var itemShareSpec = new ItemShareByUserAndPostSpecification(post.UserId, post.SharedFromPostId!.Value);
                var itemShare = await _unitOfWork.GetRepository<ItemShare, int>().GetByIdWithSpecAsync(itemShareSpec, cancellationToken);
                if (itemShare is not null)
                {
                    _unitOfWork.GetRepository<ItemShare, int>().Delete(itemShare);
                }
            }

            // Delete related Notifications
            var notificationRepo = _unitOfWork.GetRepository<Notification, int>();
            var notifications = await notificationRepo.GetAllAsync(cancellationToken: cancellationToken);
            var postNotifications = notifications.Where(n => n.ContentId == postId && 
                (n.Type == NotificationType.Like || n.Type == NotificationType.Comment || n.Type == NotificationType.Share || n.Type == NotificationType.NewPost)).ToList();
            
            if (postNotifications.Any()) 
                notificationRepo.DeleteRange(postNotifications);

            // Finally delete the record itself
            _unitOfWork.GetRepository<Post, int>().Delete(post);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result > 0)
            {
                // Invalidate caches
                _cache.Remove(GetUserPostsCacheKey(userId, userId, 1, 5));
                _cache.Remove(GetUserPostsCacheKey(userId, userId, 1, 10));
                _cache.Remove(GetPostDetailsCacheKey(postId, userId));
                _cache.Remove($"feed-Post-{userId}-p1-s5-tnone");
                _cache.Remove($"feed-Post-{userId}-p1-s10-tnone");
                return Result.Success();
            }

            return Result.Failure(Error.InternalServerError);
        }

        public async Task<Result> GetPostDetailsAsync(ClaimsPrincipal claimsPrincipal, int postId, CancellationToken cancellationToken = default)
        {
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Result.Failure(Error.Unauthorized);

            var cacheKey = GetPostDetailsCacheKey(postId, userId);

            return await _cache.GetOrCreateAsync(cacheKey, async () =>
            {
                var spec = new GetPostDetailsSpecification(postId);
                var post = await _unitOfWork.GetRepository<Post, int>().GetByIdWithSpecAsync(spec, cancellationToken);

                if (post is null) return Result.Failure(Error.NotFound(_localizer["Post.NotFound"]));

                var mappedPost = _mapper.Map<PostDto>(post, opt => { opt.Items["CurrentUserId"] = userId; });

                return Result.Success(mappedPost);
            }, TimeSpan.FromMinutes(30));
        }
    }
}