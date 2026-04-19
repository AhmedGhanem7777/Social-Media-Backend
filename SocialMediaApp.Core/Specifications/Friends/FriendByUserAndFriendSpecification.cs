using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Friends;

namespace SocialMediaApp.Core.Specifications.Friends
{
    public class FriendByUserAndFriendSpecification : BaseSpecifications<Friend, int>
    {
        public FriendByUserAndFriendSpecification(string userId, string friendId)
            : base(f => (f.RequesterId == userId || f.AddresseeId == userId) && f.Status == FriendStatus.Accepted)
        {
        }
    }
}
