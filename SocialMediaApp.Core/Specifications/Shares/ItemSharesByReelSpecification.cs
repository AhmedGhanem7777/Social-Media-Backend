using SocialMediaApp.Core.Entities.Shares;
using SocialMediaApp.Core.Specifications._Common;

namespace SocialMediaApp.Core.Specifications.Shares
{
    public class ItemSharesByReelSpecification : BaseSpecifications<ItemShare, int>
    {
        public ItemSharesByReelSpecification(int reelId)
            : base(s => s.ReelId == reelId)
        {
        }
    }
}
