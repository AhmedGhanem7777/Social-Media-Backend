using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialMediaApp.Core.Entities.Notifications;
using SocialMediaApp.Infrastructure.Persistence._Data.Configs._Common;

namespace SocialMediaApp.Infrastructure.Persistence._Data.Configs.NotificationConfigs
{
    internal class NotificationConfigurations : BaseEntityConfigurations<Notification, int>
    {
        public override void Configure(EntityTypeBuilder<Notification> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Message)
                   .HasMaxLength(500)
                   .IsRequired();

            builder.HasOne(x => x.User)
                   .WithMany(u => u.Notifications)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Actor)
                   .WithMany(u => u.ActedNotifications)
                   .HasForeignKey(x => x.ActorId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
