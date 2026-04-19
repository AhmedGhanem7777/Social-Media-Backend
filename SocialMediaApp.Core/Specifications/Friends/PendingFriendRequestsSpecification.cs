using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Friends;

namespace SocialMediaApp.Core.Specifications.Friends
{
    public class PendingFriendRequestsSpecification : BaseSpecifications<Friend, int>
    {
        public PendingFriendRequestsSpecification(string userId, int pageIndex, int pageSize)
            : base(f => f.AddresseeId == userId && f.Status == FriendStatus.Pending)
        {
            AddInclude(f => f.Requester);
            AddInclude(f => f.Addressee);
            ApplyPaging((pageIndex - 1) * pageSize, pageSize);
        }
    }
}
