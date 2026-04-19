using SocialMediaApp.Core.Contracts._Common;
using SocialMediaApp.Core.Entities._Common;
using SocialMediaApp.Core.Entities._Common.Enums;

namespace SocialMediaApp.Core.Specifications._Common.Feed
{
    public class ItemsFeedSpecification<TContent, TContentView> : BaseSpecifications<TContent, int>
        where TContent : class, IBaseEntity<int>, IViewableContent<TContentView>
        where TContentView : class, IBaseEntity<int>, IContentView, new()
    {
        public ItemsFeedSpecification(string currentUserId, List<string> followingIds, List<int> hiddenPostIds, List<int> explorePostIds, int pageIndex, int pageSize, ContentType contentType, string? targetUserId = null)
            : base(p =>
                (string.IsNullOrEmpty(targetUserId) 
                    ? (contentType == ContentType.Reel ? true : (followingIds.Contains(p.UserId) || p.UserId == currentUserId || explorePostIds.Contains(p.Id)))
                    : p.UserId == targetUserId)
                && !hiddenPostIds.Contains(p.Id) && (contentType != ContentType.Story || p.CreatedAt >= DateTime.UtcNow.AddDays(-1)))
        {
            ApplyOrderByDescending(p => p.CreatedAt);
            ApplyPagination((pageIndex - 1) * pageSize, pageSize);

            AddInclude(p => p.User);
            AddInclude("Likes");
            AddInclude("Comments");
            AddInclude("Shares"); 
            AddInclude("Views");
            AddInclude("SavedByUsers");

            if (contentType == ContentType.Post)
            {
                AddInclude("Reposts");
                AddInclude("SharedFromPost");
                AddInclude("SharedFromPost.User");
                AddInclude("SharedFromPost.Likes");
                AddInclude("SharedFromPost.Comments");
                AddInclude("SharedFromPost.Reposts");
                AddInclude("SharedFromPost.SavedByUsers");
                AddInclude("SharedByUser");
            }

            if (contentType == ContentType.Reel)
            {
                AddInclude("Reposts");
                AddInclude("SharedFromReel");
                AddInclude("SharedFromReel.User");
                AddInclude("SharedFromReel.Likes");
                AddInclude("SharedFromReel.Comments");
                AddInclude("SharedFromReel.Reposts");
                AddInclude("SharedFromReel.SavedByUsers");
                AddInclude("SharedByUser");
            }
        }
    }
}
