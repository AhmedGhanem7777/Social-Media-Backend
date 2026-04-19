using SocialMediaApp.Core.Entities._Common;
using SocialMediaApp.Core.Entities.Identity;
using SocialMediaApp.Core.Entities.Likes;
using SocialMediaApp.Core.Entities.Posts;
using SocialMediaApp.Core.Entities.Reels;

namespace SocialMediaApp.Core.Entities.Comments
{
    public class Comment : BaseAuditableEntity<int>
    {
        public required string Content { get; set; }
        public required string UserId { get; set; }
        public int? PostId { get; set; }
        public int? ReelId { get; set; }
        public int? ParentCommentId { get; set; }

        // Navigation properties
        public virtual ApplicationUser User { get; set; }
        public virtual Post? Post { get; set; }
        public virtual Reel? Reel { get; set; }
        public virtual Comment? ParentComment { get; set; }
        public virtual ICollection<Comment> Replies { get; set; } = new List<Comment>();
        public virtual ICollection<Like> Likes { get; set; } = new List<Like>();
    }
}
