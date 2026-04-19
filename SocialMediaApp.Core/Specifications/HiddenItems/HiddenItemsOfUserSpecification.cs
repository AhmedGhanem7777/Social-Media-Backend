using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.HiddenItems;

namespace SocialMediaApp.Core.Specifications.HiddenItems
{
    public class HiddenItemsOfUserSpecification : BaseSpecifications<HiddenItem, int>
    {
        public HiddenItemsOfUserSpecification(string userId, ContentType contentType)
            : base(h => h.UserId == userId && h.ContentType == contentType && h.Status == HideStatus.Hidden)
        {
        }
    }
}
