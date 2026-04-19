using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialMediaApp.Core.Entities.ReelViews;
using SocialMediaApp.Infrastructure.Persistence._Data.Configs._Common;

namespace SocialMediaApp.Infrastructure.Persistence._Data.Configs.ReelViewConfigs
{
    internal class ReelViewConfigurations : BaseAuditableEntityConfigurations<ReelView, int>
    {
        public override void Configure(EntityTypeBuilder<ReelView> builder)
        {
            base.Configure(builder);

            builder.HasOne(x => x.User)
                   .WithMany(u => u.ReelViews)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Reel)
                   .WithMany(r => r.Views)
                   .HasForeignKey(x => x.ReelId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
