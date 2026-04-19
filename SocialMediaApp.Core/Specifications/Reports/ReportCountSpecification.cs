using SocialMediaApp.Core.Entities.Reports;

namespace SocialMediaApp.Core.Specifications.Reports
{
    public class ReportCountSpecification : BaseSpecifications<Report, int>
    {
        public ReportCountSpecification()
             : base(r => !r.IsResolved)
        {
        }
    }
}
