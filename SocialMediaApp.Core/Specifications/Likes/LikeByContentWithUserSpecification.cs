using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Likes;

namespace SocialMediaApp.Core.Specifications.Likes
{
    public class LikeByContentWithUserSpecification : BaseSpecifications<Like, int>
    {
        public LikeByContentWithUserSpecification(int contentId, ContentType contentType, int pageIndex, int pageSize)
            : base(l => (contentType == ContentType.Post ? l.PostId == contentId : 
                        contentType == ContentType.Reel ? l.ReelId == contentId : 
                        l.CommentId == contentId) 
                        && l.Status == LikeStatus.Liked)
        {
            AddInclude(l => l.User);
            ApplyPaging(pageSize * (pageIndex - 1), pageSize);
        }
    }
}
