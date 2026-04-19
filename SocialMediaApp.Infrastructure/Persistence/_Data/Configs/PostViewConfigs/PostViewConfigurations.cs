using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialMediaApp.Core.Entities.PostsView;
using SocialMediaApp.Infrastructure.Persistence._Data.Configs._Common;

namespace SocialMediaApp.Infrastructure.Persistence._Data.Configs.PostViewConfigs
{
    internal class PostViewConfigurations : BaseAuditableEntityConfigurations<PostView, int>
    {
        public override void Configure(EntityTypeBuilder<PostView> builder)
        {
            base.Configure(builder);

            builder.HasOne(x => x.User)
                   .WithMany(u => u.PostViews)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Post)
                   .WithMany(p => p.Views)
                   .HasForeignKey(x => x.PostId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
