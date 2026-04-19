using SocialMediaApp.Core.Entities.Shares;

namespace SocialMediaApp.Core.Specifications.Shares
{
    public class ItemShareByUserAndPostSpecification : BaseSpecifications<ItemShare, int>
    {
        public ItemShareByUserAndPostSpecification(string userId, int postId)
            : base(s => s.UserId == userId && s.PostId == postId)
        {
        }
    }
}
