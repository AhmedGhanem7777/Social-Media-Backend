using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Shares;

namespace SocialMediaApp.Core.Specifications._Common.Sharing
{
    public class UserSharesSpecification : BaseSpecifications<ItemShare, int>
    {
        public UserSharesSpecification(string userId, ContentType contentType, int pageIndex, int pageSize)
            : base(s => s.UserId == userId && s.ContentType == contentType)
        {
            ApplyOrderByDescending(s => s.CreatedAt);
            ApplyPagination(0, pageIndex * pageSize);

            AddInclude(s => s.User);
            if (contentType == ContentType.Post)
            {
                AddInclude(s => s.Post!);
                AddInclude("Post.User");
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
            }
        }
    }
}
