using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Shares;

namespace SocialMediaApp.Core.Specifications._Common.Feed
{
    public class ItemSharesFeedSpecification : BaseSpecifications<ItemShare, int>
    {
        public ItemSharesFeedSpecification(string currentUserId, List<string> followingIds, List<int> hiddenContentIds, ContentType contentType, int pageIndex, int pageSize)
            : base(s =>
                s.ContentType == contentType &&
                (followingIds.Contains(s.UserId) || s.UserId == currentUserId) &&
                (contentType == ContentType.Post ? !hiddenContentIds.Contains(s.PostId ?? 0) : !hiddenContentIds.Contains(s.ReelId ?? 0)))
        {
            ApplyOrderByDescending(s => s.CreatedAt);

            ApplyPagination(0, pageIndex * pageSize);

            AddInclude(s => s.User);
            if (contentType == ContentType.Post)
            {
                AddInclude(s => s.Post!);
                AddInclude("Post.User");
                AddInclude(s => s.Post.User);
                AddInclude("Post.Likes");
                AddInclude("Post.Comments");
                AddInclude("Post.Shares");
                AddInclude("Post.SavedByUsers");

            }
            else if (contentType == ContentType.Reel)
            {
                AddInclude(s => s.Reel!);
                AddInclude("Reel.User");
                AddInclude("Reel.Likes");
                AddInclude("Reel.Comments");
                AddInclude("Reel.Shares");
                AddInclude("Reel.SavedByUsers");

            }
        }
    }
}
