using SocialMediaApp.Core.Entities.Follows;

namespace SocialMediaApp.Core.Specifications.Follows
{
    public class FollowingOfUserSpecification : BaseSpecifications<Follow, int>
    {
        public FollowingOfUserSpecification(string userId)
            : base(f => f.FollowerId == userId)
        {
        }
    }
}
