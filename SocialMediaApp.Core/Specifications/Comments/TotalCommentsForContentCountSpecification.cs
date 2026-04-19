using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Comments;

namespace SocialMediaApp.Core.Specifications.Comments
{
    public class TotalCommentsForContentCountSpecification : BaseSpecifications<Comment, int>
    {
        public TotalCommentsForContentCountSpecification(int contentId, ContentType contentType)
            : base(c => (contentType == ContentType.Post && c.PostId == contentId) ||
                       (contentType == ContentType.Reel && c.ReelId == contentId))
        {
        }
    }
}
