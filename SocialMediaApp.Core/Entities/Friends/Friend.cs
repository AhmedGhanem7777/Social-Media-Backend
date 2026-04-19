using SocialMediaApp.Core.Entities._Common;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Identity;

namespace SocialMediaApp.Core.Entities.Friends
{
    public class Friend : BaseAuditableEntity<int>
    {
        public required string RequesterId { get; set; }
        public required string AddresseeId { get; set; }
        public required FriendStatus Status { get; set; } = FriendStatus.Pending;

        // Navigation properties
        public virtual ApplicationUser Requester { get; set; }
        public virtual ApplicationUser Addressee { get; set; }
    }
}
