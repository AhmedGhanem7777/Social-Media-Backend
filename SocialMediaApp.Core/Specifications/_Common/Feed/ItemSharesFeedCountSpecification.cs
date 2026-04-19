using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Shares;

namespace SocialMediaApp.Core.Specifications._Common.Feed
{
    public class ItemSharesFeedCountSpecification : BaseSpecifications<ItemShare, int>
    {
        public ItemSharesFeedCountSpecification(string currentUserId, List<string> followingIds, List<int> hiddenContentIds, ContentType contentType)
             : base(s =>
                       s.ContentType == contentType &&
                       (followingIds.Contains(s.UserId) || s.UserId == currentUserId) &&
                       (contentType == ContentType.Post ? !hiddenContentIds.Contains(s.PostId ?? 0) : !hiddenContentIds.Contains(s.ReelId ?? 0)))
        {
        }
    }
}
