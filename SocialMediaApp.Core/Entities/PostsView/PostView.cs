using SocialMediaApp.Core.Contracts._Common;
using SocialMediaApp.Core.Entities._Common;
using SocialMediaApp.Core.Entities.Identity;
using SocialMediaApp.Core.Entities.Posts;
using System.ComponentModel.DataAnnotations.Schema;

namespace SocialMediaApp.Core.Entities.PostsView
{
    public class PostView : BaseAuditableEntity<int>, IContentView
    {
        public string UserId { get; set; }
        public int PostId { get; set; }
        [NotMapped]
        public int ContentId { get => PostId; set => PostId = value; }
        public DateTime ViewedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ApplicationUser User { get; set; }
        public virtual Post Post { get; set; }
    }
}
