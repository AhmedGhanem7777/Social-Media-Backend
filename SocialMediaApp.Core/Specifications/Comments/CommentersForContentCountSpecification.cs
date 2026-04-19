using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Identity;

namespace SocialMediaApp.Core.Specifications.Comments
{
    public class CommentersForContentCountSpecification : BaseSpecifications<ApplicationUser, string>
    {
        public CommentersForContentCountSpecification(int contentId, ContentType contentType)
                : base(u => u.Comments.Any(c => (contentType == ContentType.Post && c.PostId == contentId) ||
                                               (contentType == ContentType.Reel && c.ReelId == contentId)))
        {
        }
    }
}
