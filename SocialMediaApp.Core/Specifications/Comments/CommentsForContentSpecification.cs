using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Comments;

namespace SocialMediaApp.Core.Specifications.Comments
{
    public class CommentsForContentSpecification : BaseSpecifications<Comment, int>
    {
        public CommentsForContentSpecification(int contentId, ContentType contentType, int pageIndex, int pageSize)
            : base(c =>
                    c.ParentCommentId == null &&
                    ((contentType == ContentType.Post && c.PostId == contentId) ||
                    (contentType == ContentType.Reel && c.ReelId == contentId)))
        {
            AddInclude(c => c.User);
            AddInclude(c => c.Likes);
            AddInclude(c => c.Replies);
            ApplyOrderByDescending(c => c.CreatedAt);
            ApplyPagination((pageIndex - 1) * pageSize, pageSize);
        }
    }
}
