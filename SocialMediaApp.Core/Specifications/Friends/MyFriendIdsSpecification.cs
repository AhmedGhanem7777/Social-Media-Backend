using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Friends;

namespace SocialMediaApp.Core.Specifications.Friends
{
    public class MyFriendIdsSpecification : BaseSpecifications<Friend, int>
    {
        public MyFriendIdsSpecification(string userId)
            : base(f => (f.RequesterId == userId || f.AddresseeId == userId) && f.Status == FriendStatus.Accepted)
        {
        }
    }
}
