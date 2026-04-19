using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Follows;

namespace SocialMediaApp.Core.Specifications.Follows
{
    public class FollowersSpecification : BaseSpecifications<Follow, int>
    {
        public FollowersSpecification(string userId, int pageIndex, int pageSize)
            : base(f => f.FollowingId == userId && f.Status == FollowStatus.Following)
        {
            AddInclude(f => f.Follower);
            ApplyPaging(pageSize * (pageIndex - 1), pageSize);
        }
    }
}
