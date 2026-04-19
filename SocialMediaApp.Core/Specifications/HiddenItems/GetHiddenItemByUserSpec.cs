using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.HiddenItems;

namespace SocialMediaApp.Core.Specifications.HiddenItems
{
    public class GetHiddenItemByUserSpec : BaseSpecifications<HiddenItem, int>
    {
        public GetHiddenItemByUserSpec(string userId, int contentId, ContentType contentType)
            : base(h => h.UserId == userId && h.ContentId == contentId && h.ContentType == contentType)
        {
        }
    }
}
