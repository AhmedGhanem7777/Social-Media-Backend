using SocialMediaApp.Core.Entities.Comments;
using SocialMediaApp.Core.Specifications._Common;

namespace SocialMediaApp.Core.Specifications.Comments
{
    public class CommentsByReelSpecification : BaseSpecifications<Comment, int>
    {
        public CommentsByReelSpecification(int reelId)
            : base(c => c.ReelId == reelId)
        {
        }
    }
}
