using SocialMediaApp.Core.Entities.Comments;

namespace SocialMediaApp.Core.Specifications.Comments
{
    public class RepliesForCommentCountSpecification : BaseSpecifications<Comment, int>
    {
        public RepliesForCommentCountSpecification(int parentCommentId)
            : base(c => c.ParentCommentId == parentCommentId)
        {
        }
    }
}
