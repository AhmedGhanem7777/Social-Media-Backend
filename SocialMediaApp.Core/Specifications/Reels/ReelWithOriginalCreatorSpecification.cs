using SocialMediaApp.Core.Entities.Reels;

namespace SocialMediaApp.Core.Specifications.Reels
{
    public class ReelWithOriginalCreatorSpecification : BaseSpecifications<Reel, int>
    {
        public ReelWithOriginalCreatorSpecification(int reelId)
            : base(r => r.Id == reelId)
        {
            AddInclude(r => r.SharedFromReel!);
        }
    }
}
