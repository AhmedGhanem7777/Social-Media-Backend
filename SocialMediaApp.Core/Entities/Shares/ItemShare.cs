using SocialMediaApp.Core.Entities._Common;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Identity;
using SocialMediaApp.Core.Entities.Posts;
using SocialMediaApp.Core.Entities.Reels;

namespace SocialMediaApp.Core.Entities.Shares
{
    public class ItemShare : BaseAuditableEntity<int>
    {
        public string? Caption { get; set; }
        public required string UserId { get; set; }
        public int? PostId { get; set; }
        public int? ReelId { get; set; }
        public ContentType ContentType { get; set; }

        // Navigation properties
        public virtual ApplicationUser User { get; set; }
        public virtual Post? Post { get; set; }
        public virtual Reel? Reel { get; set; }
    }
}
