using SocialMediaApp.Core.Entities.Likes;
using SocialMediaApp.Core.Specifications._Common;

namespace SocialMediaApp.Core.Specifications.Likes
{
    public class LikesByPostSpecification : BaseSpecifications<Like, int>
    {
        public LikesByPostSpecification(int postId)
            : base(l => l.PostId == postId)
        {
        }
    }
}
