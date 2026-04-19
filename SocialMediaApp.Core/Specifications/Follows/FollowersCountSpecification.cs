using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Follows;

namespace SocialMediaApp.Core.Specifications.Follows
{
    public class FollowersCountSpecification : BaseSpecifications<Follow, int>
    {
        public FollowersCountSpecification(string userId)
            : base(f => f.FollowingId == userId && f.Status == FollowStatus.Following)
        {
        }
    }
}
