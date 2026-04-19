using SocialMediaApp.Core.Entities.Follows;

namespace SocialMediaApp.Core.Specifications.Follows
{
    public class FollowByFollowerAndFollowingSpecification : BaseSpecifications<Follow, int>
    {
        public FollowByFollowerAndFollowingSpecification(string followerId, string followingId)
            : base(f => f.FollowerId == followerId && f.FollowingId == followingId)
        {
        }
    }
}
