using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Reports;

namespace SocialMediaApp.Core.Specifications.Reports
{
    public class ReportByUserSpecification : BaseSpecifications<Report, int>
    {
        public ReportByUserSpecification(string userId, int contentId, ContentType contentType)
            : base(r => r.UserId == userId && r.ContentId == contentId && r.ContentType == contentType)
        {
        }
    }
}
