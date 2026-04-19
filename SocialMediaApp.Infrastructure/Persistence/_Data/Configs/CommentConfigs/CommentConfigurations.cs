using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialMediaApp.Core.Entities.Comments;
using SocialMediaApp.Infrastructure.Persistence._Data.Configs._Common;

namespace SocialMediaApp.Infrastructure.Persistence._Data.Configs.CommentConfigs
{
    internal class CommentConfigurations : BaseAuditableEntityConfigurations<Comment, int>
    {
        public override void Configure(EntityTypeBuilder<Comment> builder)
        {
            builder.HasOne(x => x.User)
               .WithMany(u => u.Comments)
               .HasForeignKey(x => x.UserId);

            builder.HasOne(x => x.Post)
                   .WithMany(p => p.Comments)
                   .HasForeignKey(x => x.PostId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Reel)
                   .WithMany(r => r.Comments)
                   .HasForeignKey(x => x.ReelId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.ParentComment)
                   .WithMany(c => c.Replies)
                   .HasForeignKey(x => x.ParentCommentId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
