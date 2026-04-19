using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialMediaApp.Core.Entities.Likes;
using SocialMediaApp.Infrastructure.Persistence._Data.Configs._Common;

namespace SocialMediaApp.Infrastructure.Persistence._Data.Configs.LikeConfigs
{
    internal class LikeConfigurations : BaseAuditableEntityConfigurations<Like, int>
    {
        public override void Configure(EntityTypeBuilder<Like> builder)
        {
            builder.HasOne(x => x.User)
                   .WithMany()
                   .HasForeignKey(x => x.UserId);

            builder.HasOne(x => x.Post)
                   .WithMany(p => p.Likes)
                   .HasForeignKey(x => x.PostId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Reel)
                   .WithMany(r => r.Likes)
                   .HasForeignKey(x => x.ReelId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Comment)
                   .WithMany(c => c.Likes)
                   .HasForeignKey(x => x.CommentId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
