using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialMediaApp.Core.Entities.StoryViews;
using SocialMediaApp.Infrastructure.Persistence._Data.Configs._Common;

namespace SocialMediaApp.Infrastructure.Persistence._Data.Configs.StoryViewConfigs
{
    internal class StoryViewConfigurations : BaseAuditableEntityConfigurations<StoryView, int>
    {
        public override void Configure(EntityTypeBuilder<StoryView> builder)
        {
            base.Configure(builder);

            builder.HasOne(x => x.User)
                   .WithMany(u => u.StoryViews)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Story)
                   .WithMany(s => s.Views)
                   .HasForeignKey(x => x.StoryId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
