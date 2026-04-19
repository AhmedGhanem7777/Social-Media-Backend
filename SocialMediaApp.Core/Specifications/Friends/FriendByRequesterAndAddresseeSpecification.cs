using SocialMediaApp.Core.Entities.Friends;

namespace SocialMediaApp.Core.Specifications.Friends
{
    public class FriendByRequesterAndAddresseeSpecification : BaseSpecifications<Friend, int>
    {
        public FriendByRequesterAndAddresseeSpecification(string requesterId, string addresseeId)
            : base(f => (f.RequesterId == requesterId && f.AddresseeId == addresseeId) || (f.RequesterId == addresseeId && f.AddresseeId == requesterId))
        {
        }
    }
}
