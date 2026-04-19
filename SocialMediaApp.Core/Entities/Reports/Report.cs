using SocialMediaApp.Core.Entities._Common;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Identity;
using SocialMediaApp.Core.Entities.Posts;
using SocialMediaApp.Core.Entities.Reels;

namespace SocialMediaApp.Core.Entities.Reports
{
    public class Report : BaseAuditableEntity<int>
    {
        public required string UserId { get; set; }
        public int ContentId { get; set; }
        public ContentType ContentType { get; set; }
        public int? PostId { get; set; }
        public int? ReelId { get; set; }
        public required string Reason { get; set; }
        public bool IsResolved { get; set; }

        // Navigation Properties
        public virtual ApplicationUser User { get; set; }
        public virtual Post? Post { get; set; }
        public virtual Reel? Reel { get; set; }
    }
}
