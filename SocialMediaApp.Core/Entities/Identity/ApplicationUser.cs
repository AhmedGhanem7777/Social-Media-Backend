using Microsoft.AspNetCore.Identity;
using SocialMediaApp.Core.Entities._Common;
using SocialMediaApp.Core.Entities.Chat;
using SocialMediaApp.Core.Entities.Comments;
using SocialMediaApp.Core.Entities.Follows;
using SocialMediaApp.Core.Entities.Friends;
using SocialMediaApp.Core.Entities.HiddenItems;
using SocialMediaApp.Core.Entities.Likes;
using SocialMediaApp.Core.Entities.Notifications;
using SocialMediaApp.Core.Entities.Posts;
using SocialMediaApp.Core.Entities.PostsView;
using SocialMediaApp.Core.Entities.Reels;
using SocialMediaApp.Core.Entities.ReelViews;
using SocialMediaApp.Core.Entities.Reports;
using SocialMediaApp.Core.Entities.SavedItems;
using SocialMediaApp.Core.Entities.Shares;
using SocialMediaApp.Core.Entities.Stories;
using SocialMediaApp.Core.Entities.StoryViews;

namespace SocialMediaApp.Core.Entities.Identity
{
    public class ApplicationUser : IdentityUser, IBaseEntity<string>
    {
        public required string DisplayName { get; set; }
        public string? ProfilePicture { get; set; }
        public string? CoverPicture { get; set; }
        public string? Bio { get; set; }
        public required string Role { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual Address? Address { get; set; }
        public virtual ICollection<SocialLink> SocialLinks { get; set; } = new List<SocialLink>();
        public virtual ICollection<Post> Posts { get; set; } = new List<Post>();
        public virtual ICollection<Reel> Reels { get; set; } = new List<Reel>();
        public virtual ICollection<Story> Stories { get; set; } = new List<Story>();
        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public virtual ICollection<Like> Likes { get; set; } = new List<Like>();
        public virtual ICollection<PostView> PostViews { get; set; } = new List<PostView>();
        public virtual ICollection<ReelView> ReelViews { get; set; } = new List<ReelView>();
        public virtual ICollection<StoryView> StoryViews { get; set; } = new List<StoryView>();
        public virtual ICollection<SavedItem> SavedItems { get; set; } = new List<SavedItem>();
        public virtual ICollection<Friend> SentRequests { get; set; } = new List<Friend>();
        public virtual ICollection<Friend> ReceivedRequests { get; set; } = new List<Friend>();
        public virtual ICollection<HiddenItem> HiddenItems { get; set; } = new List<HiddenItem>();
        public virtual ICollection<Follow> Followers { get; set; } = new List<Follow>();
        public virtual ICollection<Follow> Following { get; set; } = new List<Follow>();
        public virtual ICollection<ItemShare> Shares { get; set; } = new List<ItemShare>();
        public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
        public virtual ICollection<Report> Reports { get; set; } = new List<Report>();
        public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public virtual ICollection<Notification> ActedNotifications { get; set; } = new List<Notification>();
        public virtual ICollection<ChatMessage> SentChatMessages { get; set; } = new List<ChatMessage>();
        public virtual ICollection<ChatMessage> ReceivedChatMessages { get; set; } = new List<ChatMessage>();
        public virtual ICollection<MessageReaction> MessageReactions { get; set; } = new List<MessageReaction>();
    }
}
