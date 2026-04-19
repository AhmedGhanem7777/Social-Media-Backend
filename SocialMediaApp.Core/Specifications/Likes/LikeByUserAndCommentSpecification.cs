using SocialMediaApp.Core.Entities.Likes;

namespace SocialMediaApp.Core.Specifications.Likes
{
    public class LikeByUserAndCommentSpecification : BaseSpecifications<Like, int>
    {
        public LikeByUserAndCommentSpecification(string userId, int commentId)
            : base(l => l.UserId == userId && l.CommentId == commentId)
        {
        }
    }
}
