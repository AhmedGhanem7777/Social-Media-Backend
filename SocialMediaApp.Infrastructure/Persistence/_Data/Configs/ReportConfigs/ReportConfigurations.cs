using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Reports;
using SocialMediaApp.Infrastructure.Persistence._Data.Configs._Common;

namespace SocialMediaApp.Infrastructure.Persistence._Data.Configs.ReportConfigs
{
    internal class ReportConfigurations : BaseEntityConfigurations<Report, int>
    {
        public override void Configure(EntityTypeBuilder<Report> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Reason)
                   .HasMaxLength(1000)
                   .IsRequired();

            builder.Property(s => s.ContentType)
                .HasConversion(
                       (ct => ct.ToString()),
                       (ct => (ContentType)Enum.Parse(typeof(ContentType), ct))
                );

            builder.HasOne(x => x.User)
                   .WithMany(u => u.Reports)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Post)
                   .WithMany()
                   .HasForeignKey(x => x.PostId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Reel)
                   .WithMany()
                   .HasForeignKey(x => x.ReelId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => new { x.UserId, x.ContentId, x.ContentType })
                   .IsUnique();
        }
    }
}
