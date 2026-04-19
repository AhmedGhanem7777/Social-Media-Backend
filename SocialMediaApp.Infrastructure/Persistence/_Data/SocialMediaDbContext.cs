using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SocialMediaApp.Core.Entities.Chat;
using SocialMediaApp.Core.Entities.Comments;
using SocialMediaApp.Core.Entities.Follows;
using SocialMediaApp.Core.Entities.Friends;
using SocialMediaApp.Core.Entities.HiddenItems;
using SocialMediaApp.Core.Entities.Identity;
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
using System.Reflection;

namespace SocialMediaApp.Infrastructure.Persistence._Data
{
    public class SocialMediaDbContext : IdentityDbContext<ApplicationUser>
    {
        public SocialMediaDbContext(DbContextOptions<SocialMediaDbContext> options)
            : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<MessageReaction> MessageReactions { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Friend> Friends { get; set; }
        public DbSet<HiddenItem> HiddenItems { get; set; }
        public DbSet<Follow> Follows { get; set; }
        public DbSet<SocialLink> SocialLinks { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Like> Likes { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<ItemShare> Shares { get; set; }
        public DbSet<PostView> PostViews { get; set; }
        public DbSet<Reel> Reels { get; set; }
        public DbSet<ReelView> ReelViews { get; set; }
        public DbSet<SavedItem> SavedItems { get; set; }
        public DbSet<Story> Stories { get; set; }
        public DbSet<StoryView> StoryViews { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<PasswordResetOtp> PasswordResetOtps { get; set; }
    }
}
