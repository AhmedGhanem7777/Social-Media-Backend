using SocialMediaApp.Core.Contracts._Common;
using SocialMediaApp.Core.Entities._Common;
using SocialMediaApp.Core.Entities.Comments;
using SocialMediaApp.Core.Entities.Identity;
using SocialMediaApp.Core.Entities.Likes;
using SocialMediaApp.Core.Entities.ReelViews;
using SocialMediaApp.Core.Entities.SavedItems;

using SocialMediaApp.Core.Entities.Shares;

namespace SocialMediaApp.Core.Entities.Reels
{
    public class Reel : BaseAuditableEntity<int>, IViewableContent<ReelView>
    {
        public required string VideoUrl { get; set; }
        public string? ThumbnailUrl { get; set; }
        public string? Caption { get; set; }
        public required string UserId { get; set; }

        // Navigation properties
        public virtual ApplicationUser User { get; set; }
        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public virtual ICollection<Like> Likes { get; set; } = new List<Like>();
        public virtual ICollection<ReelView> Views { get; set; } = new List<ReelView>();
        public virtual ICollection<ItemShare> Shares { get; set; } = new List<ItemShare>();
        public virtual ICollection<SavedItem> SavedByUsers { get; set; } = new List<SavedItem>();

        // Sharing Refactor
        public int? SharedFromReelId { get; set; }
        public string? SharedByUserId { get; set; }
        public string? SharedCaption { get; set; }
        public bool IsShared { get; set; } = false;

        public virtual Reel? SharedFromReel { get; set; }
        public virtual ApplicationUser? SharedByUser { get; set; }
        public virtual ICollection<Reel> Reposts { get; set; } = new List<Reel>();

    }
}
