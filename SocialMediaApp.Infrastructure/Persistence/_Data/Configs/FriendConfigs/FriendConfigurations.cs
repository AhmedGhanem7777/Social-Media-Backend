using Microsoft.EntityFrameworkCore;
using SocialMediaApp.Infrastructure.Persistence._Data.Configs._Common;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Friends;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SocialMediaApp.Infrastructure.Persistence._Data.Configs.FriendConfigs
{
    internal class FriendConfigurations : BaseAuditableEntityConfigurations<Friend, int>
    {
        public override void Configure(EntityTypeBuilder<Friend> builder)
        {
            base.Configure(builder);

            builder.HasOne(x => x.Requester)
                   .WithMany(u => u.SentRequests)
                   .HasForeignKey(x => x.RequesterId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Addressee)
                   .WithMany(u => u.ReceivedRequests)
                   .HasForeignKey(x => x.AddresseeId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.Property(f => f.Status)
                .HasConversion(
                       (fs => fs.ToString()),
                       (fs => (FriendStatus)Enum.Parse(typeof(FriendStatus), fs))
                );
        }
    }
}
