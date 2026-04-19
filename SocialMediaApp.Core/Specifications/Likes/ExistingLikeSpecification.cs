using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Likes;

namespace SocialMediaApp.Core.Specifications.Likes
{
    public class ExistingLikeSpecification : BaseSpecifications<Like, int>
    {
        public ExistingLikeSpecification(string userId, ContentType contentType, int itemId)
            :base(l => l.UserId == userId &&
                     ((contentType == ContentType.Post && l.PostId == itemId) ||
                      (contentType == ContentType.Reel && l.ReelId == itemId) ||
                      (contentType == ContentType.Comment && l.CommentId == itemId)))
        {
            
        }
    }
}
