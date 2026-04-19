using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialMediaApp.Core.Entities.Reels;

namespace SocialMediaApp.Infrastructure.Persistence._Data.Configs.ReelConfigs
{
    public class ReelConfigurations : IEntityTypeConfiguration<Reel>
    {
        public void Configure(EntityTypeBuilder<Reel> builder)
        {
            builder.HasOne(p => p.SharedFromReel)
                   .WithMany(p => p.Reposts)
                   .HasForeignKey(p => p.SharedFromReelId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(p => p.SharedByUser)
                   .WithMany()
                   .HasForeignKey(p => p.SharedByUserId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
