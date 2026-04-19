using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.SavedItems;

namespace SocialMediaApp.Core.Specifications.Save
{
    public class GetSavesCountForContentSpec : BaseSpecifications<SavedItem, int>
    {
        public GetSavesCountForContentSpec(int contentId, ContentType contentType)
            : base(s => (contentType == ContentType.Post ? s.PostId == contentId : s.ReelId == contentId) && 
                       s.ContentType == contentType && 
                       s.Status == SaveStatus.Saved)
        {
        }
    }
}
