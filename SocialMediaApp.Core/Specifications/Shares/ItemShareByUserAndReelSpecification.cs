using SocialMediaApp.Core.Entities.Shares;

namespace SocialMediaApp.Core.Specifications.Shares
{
    public class ItemShareByUserAndReelSpecification : BaseSpecifications<ItemShare, int>
    {
        public ItemShareByUserAndReelSpecification(string userId, int reelId)
            : base(s => s.UserId == userId && s.ReelId == reelId)
        {
        }
    }
}
