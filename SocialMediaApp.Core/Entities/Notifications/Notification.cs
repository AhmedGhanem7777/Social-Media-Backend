using SocialMediaApp.Core.Entities._Common;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Identity;

namespace SocialMediaApp.Core.Entities.Notifications
{
    public class Notification : BaseEntity<int>
    {
        public required string UserId { get; set; }
        public required string ActorId { get; set; }
        public NotificationType Type { get; set; }
        public int ContentId { get; set; }
        public required string Message { get; set; }
        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual ApplicationUser User { get; set; }
        public virtual ApplicationUser Actor { get; set; }
    }
}
