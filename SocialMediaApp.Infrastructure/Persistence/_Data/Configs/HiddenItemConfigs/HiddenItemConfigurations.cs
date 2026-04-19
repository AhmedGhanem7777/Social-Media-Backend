using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.HiddenItems;
using SocialMediaApp.Infrastructure.Persistence._Data.Configs._Common;

namespace SocialMediaApp.Infrastructure.Persistence._Data.Configs.HiddenItemConfigs
{
    internal class HiddenItemConfigurations : BaseEntityConfigurations<HiddenItem, int>
    {
        public override void Configure(EntityTypeBuilder<HiddenItem> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.ContentType)
                   .IsRequired();

            builder.Property(x => x.HiddenAt)
                   .IsRequired();

            builder.HasOne(x => x.User)
                   .WithMany(u => u.HiddenItems)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(s => s.ContentType)
                .HasConversion(
                       (ct => ct.ToString()),
                       (ct => (ContentType)Enum.Parse(typeof(ContentType), ct))
                );

            builder.HasIndex(x => new { x.UserId, x.ContentId, x.ContentType })
                   .IsUnique();
        }
    }
}
