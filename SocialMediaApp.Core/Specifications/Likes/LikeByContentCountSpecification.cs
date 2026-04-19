using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Likes;

namespace SocialMediaApp.Core.Specifications.Likes
{
    public class LikeByContentCountSpecification : BaseSpecifications<Like, int>
    {
        public LikeByContentCountSpecification(int contentId, ContentType ContentType)
            : base(l => (ContentType == ContentType.Post ? l.PostId == contentId : 
                         ContentType == ContentType.Reel ? l.ReelId == contentId : 
                         l.CommentId == contentId) 
                         && l.Status == LikeStatus.Liked)
        {
        }
    }
}
