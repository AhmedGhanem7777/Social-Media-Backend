using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Friends;

namespace SocialMediaApp.Core.Specifications.Friends
{
    public class MutualFriendsSearchSpecification : BaseSpecifications<Friend, int>
    {
        public MutualFriendsSearchSpecification(List<string> myFriendIds, List<string> targetUserIds)
            : base(f => f.Status == FriendStatus.Accepted &&
                        ((targetUserIds.Contains(f.RequesterId) && myFriendIds.Contains(f.AddresseeId)) ||
                         (targetUserIds.Contains(f.AddresseeId) && myFriendIds.Contains(f.RequesterId))))
        {
        }
    }
}
