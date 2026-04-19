using SocialMediaApp.Core.Entities.Reports;

namespace SocialMediaApp.Core.Specifications.Reports
{
    public class ReportSpecification : BaseSpecifications<Report, int>
    {
        public ReportSpecification(int pageIndex, int pageSize)
            : base(r => !r.IsResolved)
        {
            AddInclude(r => r.User);
            AddInclude(r => r.Post);
            AddInclude(r => r.Reel);
            ApplyPaging(pageSize * (pageIndex - 1), pageSize);
            ApplyOrderByDescending(r => r.CreatedAt);
        }
    }
}
