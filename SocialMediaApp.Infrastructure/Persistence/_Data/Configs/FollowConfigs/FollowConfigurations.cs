using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialMediaApp.Core.Entities.Follows;
using SocialMediaApp.Infrastructure.Persistence._Data.Configs._Common;

namespace SocialMediaApp.Infrastructure.Persistence._Data.Configs.FollowConfigs
{
    internal class FollowConfigurations : BaseEntityConfigurations<Follow, int>
    {
        public override void Configure(EntityTypeBuilder<Follow> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.FollowedAt)
                   .IsRequired();

            builder.HasOne(x => x.Follower)
                   .WithMany(u => u.Following)
                   .HasForeignKey(x => x.FollowerId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Following)
                   .WithMany(u => u.Followers)
                   .HasForeignKey(x => x.FollowingId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => new { x.FollowerId, x.FollowingId })
                   .IsUnique();
        }
    }
}
