using SocialMediaApp.Core.Entities.Friends;

namespace SocialMediaApp.Core.Specifications.Friends
{
    public class ExistingRelationsSpecification : BaseSpecifications<Friend, int>
    {
        public ExistingRelationsSpecification(string currentUserId)
            :base(f => f.RequesterId == currentUserId || f.AddresseeId == currentUserId)
        {

        }
    }
}
