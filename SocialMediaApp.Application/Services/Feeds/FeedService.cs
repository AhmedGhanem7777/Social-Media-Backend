using AutoMapper;
using Microsoft.Extensions.Localization;
using SocialMediaApp.Application.Abstraction.Contracts.Cache;
using SocialMediaApp.Application.Abstraction.Contracts.FeedService;
using SocialMediaApp.Application.Abstraction.Results.Errors;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Common;
using SocialMediaApp.Application.DTOs.Feed;
using SocialMediaApp.Application.DTOs.Stories;
using SocialMediaApp.Application.Resources;
using SocialMediaApp.Core.Contracts._Common;
using SocialMediaApp.Core.Contracts.UnitOfWork;
using SocialMediaApp.Core.Entities._Common;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Follows;
using SocialMediaApp.Core.Entities.HiddenItems;
using SocialMediaApp.Core.Entities.Posts;
using SocialMediaApp.Core.Entities.PostsView;
using SocialMediaApp.Core.Entities.Reels;
using SocialMediaApp.Core.Entities.ReelViews;
using SocialMediaApp.Core.Entities.Shares;
using SocialMediaApp.Core.Entities.Stories;
using SocialMediaApp.Core.Entities.StoryViews;
using SocialMediaApp.Core.Specifications._Common.Feed;
using SocialMediaApp.Core.Specifications.Follows;
using SocialMediaApp.Core.Specifications.HiddenItems;
using System.Security.Claims;

namespace SocialMediaApp.Application.Services.Feeds
{
    public class FeedService(IUnitOfWork _unitOfWork, IMapper _mapper, ICacheService _cache, IStringLocalizer<SharedResource> _localizer) : IFeedService
    {
        private string GetFeedCacheKey(string userId, ContentType contentType, int pageIndex, int pageSize, string? targetUserId = null) 
            => $"feed-{contentType}-{userId}-p{pageIndex}-s{pageSize}-t{targetUserId ?? "none"}";

        // Routes the feed request to the appropriate content type (Post, Reel, or Story).
        public async Task<Result> GetUserContentFeedAsync(ClaimsPrincipal claimsPrincipal, ContentType ContentType, PagingSpecParams specParams, string? userId = null, CancellationToken cancellationToken = default)
        {
            return ContentType switch
            {
                ContentType.Post => await GetUserContentFeedAsync<Post, PostView, PostFeedDto>(claimsPrincipal, specParams, ContentType, userId),
                ContentType.Reel => await GetUserContentFeedAsync<Reel, ReelView, ReelFeedDto>(claimsPrincipal, specParams, ContentType, userId),
                ContentType.Story => await GetUserContentFeedAsync<Story, StoryView, StoryToReturnDto>(claimsPrincipal, specParams, ContentType, userId),
                _ => Result.Failure(Error.BadRequest(_localizer["Feed.InvalidContentType"]))
            };
        }

        // Internal helper to fetch and paginate content feeds based on type and user relationships.
        private async Task<Result> GetUserContentFeedAsync<TContent, TContentView, TDto>(ClaimsPrincipal claimsPrincipal, PagingSpecParams specParams, ContentType contentType, string? userId = null)
            where TContent : class, IBaseEntity<int>, IViewableContent<TContentView>
            where TContentView : class, IBaseEntity<int>, IContentView, new()
        {
            // Identity check
            var currentUserId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
                return Result.Failure(new Error("Unauthorized", _localizer["User.Unauthenticated"], ErrorType.Unauthorized));

            var followRepo = _unitOfWork.GetRepository<Follow, int>();
                var hiddenRepo = _unitOfWork.GetRepository<HiddenItem, int>();
                var contentRepo = _unitOfWork.GetRepository<TContent, int>();

                // Get list of followed users
                List<string> followingIds = new List<string>();
                if (contentType != ContentType.Reel)
                {
                    var myFollowing = await followRepo.GetAllWithSpecAsync(new FollowingOfUserSpecification(currentUserId));
                    followingIds = myFollowing.Select(f => f.FollowingId).ToList();
                }

                // Define explore content range
                List<int> exploreItemIds = new List<int>();
                if (contentType != ContentType.Story)
                {
                    var exploreItems = await followRepo.GetAllWithSpecAsync(new FollowingOfUserSpecification(currentUserId));
                    exploreItemIds = exploreItems.Select(f => f.Id).ToList();
                }

                // Exclude hidden items
                var myHiddenItems = await hiddenRepo.GetAllWithSpecAsync(new HiddenItemsOfUserSpecification(currentUserId, contentType));
                var hiddenItemIds = myHiddenItems.Select(h => h.ContentId).ToList();

                // Fetch primary content using feed specification
                var feedSpec = new ItemsFeedSpecification<TContent, TContentView>(currentUserId, followingIds, hiddenItemIds, exploreItemIds, specParams.PageIndex, specParams.PageSize, contentType, userId);

                // Adjust paging for non-story content
                if (contentType != ContentType.Story)
                {
                    feedSpec.Skip = 0;
                    feedSpec.Take = specParams.PageIndex * specParams.PageSize;
                }
                var itemsToShow = await contentRepo.GetAllWithSpecAsync(feedSpec);

                // Map entities to DTOs with relationship context
                var itemsDto = _mapper.Map<List<TDto>>(itemsToShow, o =>
                {
                    o.Items["CurrentUserId"] = currentUserId;
                    o.Items["FollowingIds"] = followingIds;
                });

                // Sort by date
                var allItems = itemsDto.OrderByDescending(x => GetSortDate(x)).ToList();

                // Get total count for pagination metadata
                var countSpec = new ItemsFeedCountSpecification<TContent, TContentView>(currentUserId, followingIds, hiddenItemIds, exploreItemIds, userId, contentType);
                var totalCount = await contentRepo.CountAsync(countSpec);

                // Paginate the merged result set
                var pagedItems = allItems.Skip((specParams.PageIndex - 1) * specParams.PageSize).Take(specParams.PageSize).ToList();

                if (pagedItems.Count == 0)
                    return Result.Success(new Pagination<TDto>(specParams.PageIndex, specParams.PageSize, totalCount, new List<TDto>()));

                // Handle view recording for original content (Only on cache miss/fetch)
                if (contentType != ContentType.Story)
                {
                    var pagedOriginalIds = pagedItems.Where(p => IsOriginal(p)).Select(p => GetId(p)).ToList();
                    var originalItemsToView = itemsToShow.Where(i => pagedOriginalIds.Contains(i.Id)).ToList();

                    var newViews = originalItemsToView
                    .Where(p => !p.Views.Any(v => v.UserId == currentUserId))
                    .Select(p => new TContentView
                    {
                        UserId = currentUserId!,
                        ContentId = p.Id
                    })
                    .ToList();

                    if (newViews.Count > 0)
                    {
                        var contentViewRepo = _unitOfWork.GetRepository<TContentView, int>();
                        await contentViewRepo.AddRangeAsync(newViews);
                        await _unitOfWork.CompleteAsync();
                    }
                }

                return Result.Success(new Pagination<TDto>(specParams.PageIndex, specParams.PageSize, totalCount, pagedItems));
        }

        // Determines the relevant sorting date for mixed content (Created vs Shared date).
        private DateTime GetSortDate(object dto)
        {
            if (dto is PostFeedDto p) return p.IsShared ? p.SharedAt ?? p.CreatedAt : p.CreatedAt;
            if (dto is ReelFeedDto r) return r.IsShared ? r.SharedAt ?? r.CreatedAt : r.CreatedAt;
            if (dto is StoryToReturnDto s) return s.CreatedAt;
            return DateTime.MinValue;
        }

        // Checks if a content item is the original post or a shared version.
        private bool IsOriginal(object dto)
        {
            if (dto is PostFeedDto p) return !p.IsShared;
            if (dto is ReelFeedDto r) return !r.IsShared;
            return true;
        }

        // Extracts the unique ID from a generic feed DTO.
        private int GetId(object dto)
        {
            if (dto is PostFeedDto p) return p.Id;
            if (dto is ReelFeedDto r) return r.Id;
            if (dto is StoryToReturnDto s) return s.Id;
            return 0;
        }

    }
}
