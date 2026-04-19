using SocialMediaApp.Core.Entities._Common;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Comments;
using SocialMediaApp.Core.Entities.Identity;
using SocialMediaApp.Core.Entities.Posts;
using SocialMediaApp.Core.Entities.Reels;

namespace SocialMediaApp.Core.Entities.Likes
{
    public class Like : BaseAuditableEntity<int>
    {
        public required string UserId { get; set; }
        public int? PostId { get; set; }
        public int? ReelId { get; set; }
        public int? CommentId { get; set; }
        public LikeStatus Status { get; set; } = LikeStatus.Liked;
        public ReactionType Reaction { get; set; } = ReactionType.Like;

        // Navigation properties
        public virtual ApplicationUser User { get; set; }
        public virtual Post? Post { get; set; }
        public virtual Reel? Reel { get; set; }
        public virtual Comment? Comment { get; set; }
    }
}
