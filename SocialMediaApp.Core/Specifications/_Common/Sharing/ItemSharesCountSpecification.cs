using SocialMediaApp.Core.Entities.Shares;

namespace SocialMediaApp.Core.Specifications._Common.Sharing
{
    public class ItemSharesCountSpecification : BaseSpecifications<ItemShare, int>
    {
        public ItemSharesCountSpecification(int? postId, int? reelId)
             : base(s => (postId != null && s.PostId == postId) || (reelId != null && s.ReelId == reelId))
        {
        }
    }
}
