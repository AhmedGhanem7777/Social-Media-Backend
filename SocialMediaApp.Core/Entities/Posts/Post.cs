using SocialMediaApp.Core.Contracts._Common;
using SocialMediaApp.Core.Entities._Common;
using SocialMediaApp.Core.Entities.Comments;
using SocialMediaApp.Core.Entities.Identity;
using SocialMediaApp.Core.Entities.Likes;
using SocialMediaApp.Core.Entities.PostsView;
using SocialMediaApp.Core.Entities.SavedItems;
using SocialMediaApp.Core.Entities.Shares;
using SocialMediaApp.Core.Entities._Common.Enums;

namespace SocialMediaApp.Core.Entities.Posts
{
    public class Post : BaseAuditableEntity<int>, IViewableContent<PostView>
    {
        public string? Content { get; set; }
        public string? ContentUrl { get; set; }
        public MediaKind MediaKind { get; set; } = MediaKind.None;
        public string? ThumbnailUrl { get; set; }
        public required string UserId { get; set; }

        // Share fields — populated when this post is a share of another post
        public int? SharedFromPostId { get; set; }
        public string? SharedByUserId { get; set; }
        public string? SharedCaption { get; set; }

        // Navigation properties
        public virtual ApplicationUser User { get; set; }
        public virtual Post? SharedFromPost { get; set; }
        public virtual ApplicationUser? SharedByUser { get; set; }
        public virtual ICollection<Post> Reposts { get; set; } = new List<Post>();
        public bool IsShared { get; set; } = false;
        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public virtual ICollection<Like> Likes { get; set; } = new List<Like>();
        public virtual ICollection<PostView> Views { get; set; } = new List<PostView>();
        public virtual ICollection<ItemShare> Shares { get; set; } = new List<ItemShare>();
        public virtual ICollection<SavedItem> SavedByUsers { get; set; } = new List<SavedItem>();
    }
}
