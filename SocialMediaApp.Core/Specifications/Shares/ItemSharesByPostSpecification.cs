using SocialMediaApp.Core.Entities.Shares;
using SocialMediaApp.Core.Specifications._Common;

namespace SocialMediaApp.Core.Specifications.Shares
{
    public class ItemSharesByPostSpecification : BaseSpecifications<ItemShare, int>
    {
        public ItemSharesByPostSpecification(int postId)
            : base(s => s.PostId == postId)
        {
        }
    }
}
