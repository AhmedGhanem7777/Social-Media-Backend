using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.HiddenItems;

namespace SocialMediaApp.Core.Specifications.HiddenItems
{
    public class GetHiddenItemsSpecification : BaseSpecifications<HiddenItem, int>
    {
        public GetHiddenItemsSpecification(string userId)
                : base(h => h.UserId == userId && h.Status == HideStatus.Hidden)
        {
            
        }
    }
}
