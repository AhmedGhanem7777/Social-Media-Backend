using SocialMediaApp.Core.Contracts._Common;
using SocialMediaApp.Core.Entities._Common;
using SocialMediaApp.Core.Entities.Identity;
using SocialMediaApp.Core.Entities.Stories;
using System.ComponentModel.DataAnnotations.Schema;

namespace SocialMediaApp.Core.Entities.StoryViews
{
    public class StoryView : BaseAuditableEntity<int>, IContentView
    {
        public string UserId { get; set; }
        public int StoryId { get; set; }
        [NotMapped]
        public int ContentId { get => StoryId; set => StoryId = value; }
        public DateTime ViewedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ApplicationUser User { get; set; }
        public virtual Story Story { get; set; }
    }
}
