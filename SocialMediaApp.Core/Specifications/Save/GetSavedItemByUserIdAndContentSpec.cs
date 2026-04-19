using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.SavedItems;

namespace SocialMediaApp.Core.Specifications.Save
{
    public class GetSavedItemByUserIdAndContentSpec : BaseSpecifications<SavedItem, int>
    {
        public GetSavedItemByUserIdAndContentSpec(string userId, int contentId, ContentType contentType)
            : base(s => s.UserId == userId && 
                       (contentType == ContentType.Post ? s.PostId == contentId : s.ReelId == contentId) && 
                       s.ContentType == contentType)
        {
        }
    }
}
