using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialMediaApp.Core.Entities.Posts;
using SocialMediaApp.Infrastructure.Persistence._Data.Configs._Common;

namespace SocialMediaApp.Infrastructure.Persistence._Data.Configs.PostConfigs
{
    internal class PostConfigurations : BaseAuditableEntityConfigurations<Post, int>
    {
        public override void Configure(EntityTypeBuilder<Post> builder)
        {
            base.Configure(builder);

            builder.HasOne(x => x.User)
                   .WithMany(u => u.Posts)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p => p.SharedFromPost)
                   .WithMany(p => p.Reposts)
                   .HasForeignKey(p => p.SharedFromPostId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(p => p.SharedByUser)
                   .WithMany()
                   .HasForeignKey(p => p.SharedByUserId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
