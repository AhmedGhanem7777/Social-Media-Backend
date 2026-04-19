using SocialMediaApp.Core.Entities.Reels;
using SocialMediaApp.Core.Specifications._Common;

namespace SocialMediaApp.Core.Specifications.Reels
{
    public class ReelSharesByOriginalReelSpecification : BaseSpecifications<Reel, int>
    {
        public ReelSharesByOriginalReelSpecification(int originalReelId)
            : base(r => r.SharedFromReelId == originalReelId)
        {
        }
    }
}
