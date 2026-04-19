using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Friends;

namespace SocialMediaApp.Core.Specifications.Friends
{
    public class AllFriendsWithDetailsSpecification : BaseSpecifications<Friend, int>
    {
        public AllFriendsWithDetailsSpecification(string userId)
            : base(f => (f.RequesterId == userId || f.AddresseeId == userId) && f.Status == FriendStatus.Accepted)
        {
            AddInclude(f => f.Requester);
            AddInclude(f => f.Addressee);
        }
    }
}
