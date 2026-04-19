using SocialMediaApp.Core.Entities._Common;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Identity;

namespace SocialMediaApp.Core.Entities.HiddenItems
{
    public class HiddenItem : BaseEntity<int>
    {
        public required string UserId { get; set; }
        public int ContentId { get; set; }
        public ContentType ContentType { get; set; }
        public HideStatus Status { get; set; } = HideStatus.Hidden;
        public DateTime HiddenAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual ApplicationUser User { get; set; }
    }
}
