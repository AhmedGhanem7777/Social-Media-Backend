using SocialMediaApp.Core.Entities.Comments;

namespace SocialMediaApp.Core.Specifications.Comments
{
    public class RepliesForCommentSpecification : BaseSpecifications<Comment, int>
    {
        public RepliesForCommentSpecification(int parentCommentId, int pageIndex, int pageSize)
            : base(c => c.ParentCommentId == parentCommentId)
        {
            AddInclude(c => c.User);
            AddInclude(c => c.Likes);
            AddInclude(c => c.Replies);
            ApplyOrderByDescending(c => c.CreatedAt);
            ApplyPagination((pageIndex - 1) * pageSize, pageSize);
        }
    }
}
