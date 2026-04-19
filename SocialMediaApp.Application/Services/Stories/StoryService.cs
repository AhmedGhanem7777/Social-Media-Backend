using AutoMapper;
using Microsoft.Extensions.Localization;
using SocialMediaApp.Application.Abstraction.Contracts.Cache;
using SocialMediaApp.Application.Abstraction.Contracts.FileService;
using SocialMediaApp.Application.Abstraction.Contracts.Notification;
using SocialMediaApp.Application.Abstraction.Contracts.Story;
using SocialMediaApp.Application.Abstraction.Results.Errors;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Stories;
using SocialMediaApp.Application.Resources;
using SocialMediaApp.Core.Contracts.UnitOfWork;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Follows;
using SocialMediaApp.Core.Entities.Identity;
using SocialMediaApp.Core.Entities.Stories;
using SocialMediaApp.Core.Entities.StoryViews;
using SocialMediaApp.Core.Specifications.Follows;
using SocialMediaApp.Core.Specifications.Stories;
using System.Security.Claims;

namespace SocialMediaApp.Application.Services.Stories
{
    public class StoryService(IUnitOfWork _unitOfWork, IMapper _mapper, ICacheService _cache, INotificationService _notificationService, IFileService _fileService, IStringLocalizer<SharedResource> _localizer) : IStoryService
    {
        private string GetActiveStoriesCacheKey(string userId) => $"stories-active-{userId}";
        private string GetStoryDetailsCacheKey(int storyId, string viewerId) => $"story-details-{storyId}-viewer-{viewerId}";

        // Retrieves the details of a story and records a view for the authenticated user.
        public async Task<Result> GetStoryDetailsAsync(int storyId, ClaimsPrincipal claimsPrincipal, CancellationToken cancellationToken = default)
        {
            // Verify authorized user
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Result.Failure(Error.Unauthorized);

            var cacheKey = GetStoryDetailsCacheKey(storyId, userId);

            return await _cache.GetOrCreateAsync(cacheKey, async () =>
            {
                // Fetch story with details
                var spec = new StoriesDetailsSpecification(storyId);
                var story = await _unitOfWork.GetRepository<Story, int>().GetByIdWithSpecAsync(spec, cancellationToken);

                if (story == null) return Result.Failure(Error.NotFound(_localizer["Story.NotFound"]));

                // Record a unique view record for the user if it doesn't already exist
                bool alreadyViewed = await _unitOfWork.GetRepository<StoryView, int>().AnyAsync(v => v.StoryId == storyId && v.UserId == userId, cancellationToken);
                if (!alreadyViewed)
                {
                    var view = new StoryView
                    {
                        StoryId = storyId,
                        UserId = userId,
                        ViewedAt = DateTime.UtcNow
                    };
                    await _unitOfWork.GetRepository<StoryView, int>().AddAsync(view, cancellationToken);
                    await _unitOfWork.CompleteAsync(cancellationToken);
                }

                // Map and return story with user context
                var mappedStory = _mapper.Map<Story, StoryToReturnDto>(story, opt =>
                {
                    opt.Items["CurrentUserId"] = userId;
                });

                return Result.Success(mappedStory);
            }, TimeSpan.FromMinutes(30));
        }

        // Uploads media and creates a new story that expires in 24 hours.
        public async Task<Result> CreateStoryAsync(ClaimsPrincipal claimsPrincipal, StoryToCreateDto dto, CancellationToken cancellationToken = default)
        {
            // Verify authorized user
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Result.Failure(Error.Unauthorized);

            // Handle media upload
            var uploadResult = await _fileService.UploadFileAsync(dto.MediaUrl);

            if (!uploadResult.IsSuccess) return Result.Failure(Error.BadRequest(_localizer["Story.UploadFailed"]));

            // Persist the story item with a 24-hour expiration
            var story = new Story
            {
                UserId = userId,
                MediaUrl = uploadResult.IsSuccess ? uploadResult.Data : "",
                ExpiresAt = DateTime.UtcNow.AddHours(24)
            };

            await _unitOfWork.GetRepository<Story, int>().AddAsync(story, cancellationToken);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result > 0)
            {
                // Invalidate cache for active stories (This is tricky because many followers see this)
                // In a real app, we might use a versioning system or a more complex invalidation.
                // For now, we'll clear the creator's own active story cache.
                _cache.Remove(GetActiveStoriesCacheKey(userId));
                _cache.Remove($"feed-Story-{userId}-p1-s5-tnone");
                _cache.Remove($"feed-Story-{userId}-p1-s10-tnone");

                // Dispatch notification to followers
                var actorName = claimsPrincipal.Identity?.Name ?? _localizer["Common.Someone"];
                string message = _localizer["Story.NewNotification", actorName];
                await _notificationService.NotifyFollowersAsync(userId, NotificationType.NewStory, story.Id, message, cancellationToken);
                return Result.Success();
            }

            return Result.Failure(Error.InternalServerError);
        }

        public async Task<Result> GetUsersWithActiveStoriesAsync(ClaimsPrincipal claimsPrincipal, CancellationToken cancellationToken = default)
        {
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Result.Failure(Error.Unauthorized);

            var cacheKey = GetActiveStoriesCacheKey(userId);

            return await _cache.GetOrCreateAsync(cacheKey, async () =>
            {
                // Get list of users the current user follows
                var myFollowing = await _unitOfWork.GetRepository<Follow, int>().GetAllWithSpecAsync(new FollowingOfUserSpecification(userId), false, cancellationToken);
                var followingIds = myFollowing.Select(f => f.FollowingId).ToList();

                var spec = new ActiveStoryUsersSpecification(userId, followingIds);
                
                var usersWithActiveStories = await _unitOfWork.GetRepository<ApplicationUser, string>().GetAllWithSpecAsync(spec, false, cancellationToken);

                var mappedUsers = _mapper.Map<IEnumerable<ApplicationUser>, IEnumerable<StoryUserDto>>(usersWithActiveStories, opt =>
                {
                    opt.Items["CurrentUserId"] = userId;
                });

                // Order by own story first, then unseen stories, then alphabetically by name
                var orderedUsers = mappedUsers
                    .OrderByDescending(u => u.IsOwnStory)
                    .ThenByDescending(u => u.HasUnseenStory)
                    .ThenBy(u => u.DisplayName)
                    .ToList();

                return Result.Success(orderedUsers);
            }, TimeSpan.FromMinutes(10));
        }
    }
}
