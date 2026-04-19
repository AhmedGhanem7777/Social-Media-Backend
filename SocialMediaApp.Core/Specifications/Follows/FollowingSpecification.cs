using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Follows;

namespace SocialMediaApp.Core.Specifications.Follows
{
    public class FollowingSpecification : BaseSpecifications<Follow, int>
    {
        public FollowingSpecification(string userId, int pageIndex, int pageSize)
            : base(f => f.FollowerId == userId && f.Status == FollowStatus.Following)
        {
            AddInclude(f => f.Following);
            ApplyPaging(pageSize * (pageIndex - 1), pageSize);
        }
    }
}
