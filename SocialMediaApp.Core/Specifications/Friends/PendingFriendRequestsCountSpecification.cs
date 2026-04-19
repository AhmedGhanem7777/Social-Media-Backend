using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Friends;

namespace SocialMediaApp.Core.Specifications.Friends
{
    public class PendingFriendRequestsCountSpecification : BaseSpecifications<Friend, int>
    {
        public PendingFriendRequestsCountSpecification(string userId)
            : base(f => f.AddresseeId == userId && f.Status == FriendStatus.Pending)
        {
        }
    }
}
