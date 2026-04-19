using SocialMediaApp.Core.Contracts._Common;
using SocialMediaApp.Core.Entities._Common;
using SocialMediaApp.Core.Entities.Identity;
using SocialMediaApp.Core.Entities.StoryViews;

namespace SocialMediaApp.Core.Entities.Stories
{
    public class Story : BaseAuditableEntity<int>, IViewableContent<StoryView>
    {
        public required string MediaUrl { get; set; }
        public DateTime ExpiresAt { get; set; } = DateTime.UtcNow.AddHours(24);
        public required string UserId { get; set; }

        // Navigation properties
        public virtual ApplicationUser User { get; set; }
        public virtual ICollection<StoryView> Views { get; set; } = new List<StoryView>();
    }
}
