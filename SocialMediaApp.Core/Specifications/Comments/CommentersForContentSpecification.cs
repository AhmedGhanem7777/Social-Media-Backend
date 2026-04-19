using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Identity;

namespace SocialMediaApp.Core.Specifications.Comments
{
    public class CommentersForContentSpecification : BaseSpecifications<ApplicationUser, string>
    {
        public CommentersForContentSpecification(int contentId, ContentType contentType, int pageIndex, int pageSize)
            : base(u => u.Comments.Any(c => (contentType == ContentType.Post && c.PostId == contentId) ||
                                           (contentType == ContentType.Reel && c.ReelId == contentId)))
        {
            ApplyOrderByDescending(u => u.CreatedAt);
            ApplyPagination((pageIndex - 1) * pageSize, pageSize);
        }
    }
}
