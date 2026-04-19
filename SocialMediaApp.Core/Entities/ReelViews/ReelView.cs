using SocialMediaApp.Core.Contracts._Common;
using SocialMediaApp.Core.Entities._Common;
using SocialMediaApp.Core.Entities.Identity;
using SocialMediaApp.Core.Entities.Reels;
using System.ComponentModel.DataAnnotations.Schema;

namespace SocialMediaApp.Core.Entities.ReelViews
{
    public class ReelView : BaseAuditableEntity<int>, IContentView
    {
        public string UserId { get; set; }
        public int ReelId { get; set; }
        [NotMapped]
        public int ContentId { get => ReelId; set => ReelId = value; }
        public DateTime ViewedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ApplicationUser User { get; set; }
        public virtual Reel Reel { get; set; }
    }
}
