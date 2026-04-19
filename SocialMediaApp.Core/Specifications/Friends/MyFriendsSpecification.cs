using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Friends;

namespace SocialMediaApp.Core.Specifications.Friends
{
    public class MyFriendsSpecification : BaseSpecifications<Friend, int>
    {
        public MyFriendsSpecification(string userId, int pageIndex, int pageSize)
            :base(f => (f.RequesterId == userId || f.AddresseeId == userId) &&  f.Status == FriendStatus.Accepted)
        {
            ApplyPaging(pageSize * (pageIndex - 1), pageSize);
        }
    }
}
