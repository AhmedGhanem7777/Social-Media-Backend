using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Comments;

namespace SocialMediaApp.Core.Specifications.Comments
{
    public class CommentsForContentWithCountsSpecification : BaseSpecifications<Comment, int>
    {
        public CommentsForContentWithCountsSpecification(int contentId, ContentType contentType)
            :base(c =>
                    c.ParentCommentId == null &&
                    ((contentType == ContentType.Post && c.PostId == contentId) ||
                    (contentType == ContentType.Reel && c.ReelId == contentId)))
        {
            
        }
    }
}
