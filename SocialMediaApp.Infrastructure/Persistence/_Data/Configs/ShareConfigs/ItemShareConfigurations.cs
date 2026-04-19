using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialMediaApp.Core.Entities.Shares;
using SocialMediaApp.Infrastructure.Persistence._Data.Configs._Common;

namespace SocialMediaApp.Infrastructure.Persistence._Data.Configs.ShareConfigs
{
    internal class ItemShareConfigurations : BaseAuditableEntityConfigurations<ItemShare, int>
    {
        public override void Configure(EntityTypeBuilder<ItemShare> builder)
        {
            base.Configure(builder);

            builder.Property(s => s.Caption)
                .HasMaxLength(500);

            builder.HasOne(s => s.User)
                .WithMany(u => u.Shares)
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(s => s.Post)
                .WithMany(p => p.Shares)
                .HasForeignKey(s => s.PostId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(s => s.Reel)
                .WithMany(r => r.Shares)
                .HasForeignKey(s => s.ReelId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
