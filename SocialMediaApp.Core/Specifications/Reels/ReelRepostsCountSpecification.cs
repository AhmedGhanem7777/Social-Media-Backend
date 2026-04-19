using SocialMediaApp.Core.Entities.Reels;

namespace SocialMediaApp.Core.Specifications.Reels
{
    public class ReelRepostsCountSpecification : BaseSpecifications<Reel, int>
    {
        public ReelRepostsCountSpecification(int originalReelId)
            : base(r => r.SharedFromReelId == originalReelId)
        {
        }
    }
}
