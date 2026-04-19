using SocialMediaApp.Core.Entities.Likes;
using SocialMediaApp.Core.Specifications._Common;

namespace SocialMediaApp.Core.Specifications.Likes
{
    public class LikesByReelSpecification : BaseSpecifications<Like, int>
    {
        public LikesByReelSpecification(int reelId)
            : base(l => l.ReelId == reelId)
        {
        }
    }
}
