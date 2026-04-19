using SocialMediaApp.Core.Contracts._Common;
using SocialMediaApp.Core.Entities._Common;
using SocialMediaApp.Core.Entities._Common.Enums;

namespace SocialMediaApp.Core.Specifications._Common.Feed
{
    public class ItemsFeedCountSpecification<TContent, TContentView> : BaseSpecifications<TContent, int>
        where TContent : class, IBaseEntity<int>, IViewableContent<TContentView>
            where TContentView : class, IBaseEntity<int>, IContentView, new()
    {
        public ItemsFeedCountSpecification(string currentUserId, List<string> followingIds, List<int> hiddenPostIds, List<int> explorePostIds, string? targetUserId = null, ContentType contentType = ContentType.Post)
            : base(p =>
                        (string.IsNullOrEmpty(targetUserId) 
                            ? (contentType == ContentType.Reel ? true : (followingIds.Contains(p.UserId) || p.UserId == currentUserId || explorePostIds.Contains(p.Id)))
                            : p.UserId == targetUserId)
                        && !hiddenPostIds.Contains(p.Id)
                        && (contentType != ContentType.Story || p.CreatedAt >= DateTime.UtcNow.AddDays(-1)))
        {
        }
    }
}
