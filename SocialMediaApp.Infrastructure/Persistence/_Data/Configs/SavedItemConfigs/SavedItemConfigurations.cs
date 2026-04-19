using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.SavedItems;
using SocialMediaApp.Infrastructure.Persistence._Data.Configs._Common;

namespace SocialMediaApp.Infrastructure.Persistence._Data.Configs.SavedItemConfigs
{
    internal class SavedItemConfigurations : BaseEntityConfigurations<SavedItem, int>
    {
        public override void Configure(EntityTypeBuilder<SavedItem> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.ContentType)
                   .IsRequired();

            builder.Property(x => x.SavedAt)
                   .IsRequired();

            builder.HasOne(x => x.User)
                   .WithMany(u => u.SavedItems)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Post)
                   .WithMany(p => p.SavedByUsers)
                   .HasForeignKey(x => x.PostId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Reel)
                   .WithMany(r => r.SavedByUsers)
                   .HasForeignKey(x => x.ReelId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(s => s.ContentType)
                .HasConversion(
                       (ct => ct.ToString()),
                       (ct => (ContentType)Enum.Parse(typeof(ContentType), ct))
                );

            builder.HasIndex(x => new { x.UserId, x.PostId, x.ReelId, x.ContentType })
                   .IsUnique();
        }
    }
}
