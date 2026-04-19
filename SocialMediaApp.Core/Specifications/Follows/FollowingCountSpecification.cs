using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Follows;

namespace SocialMediaApp.Core.Specifications.Follows
{
    public class FollowingCountSpecification : BaseSpecifications<Follow, int>
    {
        public FollowingCountSpecification(string userId)
            : base(f => f.FollowerId == userId && f.Status == FollowStatus.Following)
        {
        }
    }
}
