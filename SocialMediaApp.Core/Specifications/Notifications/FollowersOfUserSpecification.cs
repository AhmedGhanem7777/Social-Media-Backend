using SocialMediaApp.Core.Entities.Follows;

namespace SocialMediaApp.Core.Specifications.Notifications
{
    public class FollowersOfUserSpecification :BaseSpecifications<Follow, int>
    {
        public FollowersOfUserSpecification(string userId)
                : base(f => f.FollowingId == userId)
        {
            
        }
    }
}
