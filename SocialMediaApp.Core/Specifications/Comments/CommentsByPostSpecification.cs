using SocialMediaApp.Core.Entities.Comments;
using SocialMediaApp.Core.Specifications._Common;

namespace SocialMediaApp.Core.Specifications.Comments
{
    public class CommentsByPostSpecification : BaseSpecifications<Comment, int>
    {
        public CommentsByPostSpecification(int postId)
            : base(c => c.PostId == postId)
        {
        }
    }
}
