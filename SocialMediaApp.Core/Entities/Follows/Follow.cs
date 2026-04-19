using SocialMediaApp.Core.Entities._Common;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Identity;

namespace SocialMediaApp.Core.Entities.Follows
{
    public class Follow : BaseEntity<int>
    {
        public required string FollowerId { get; set; }
        public required string FollowingId { get; set; }
        public FollowStatus Status { get; set; } = FollowStatus.Following;
        public DateTime FollowedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual ApplicationUser Follower { get; set; }
        public virtual ApplicationUser Following { get; set; }
    }
}
