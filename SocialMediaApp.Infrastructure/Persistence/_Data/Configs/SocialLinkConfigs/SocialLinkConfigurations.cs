using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Identity;
using SocialMediaApp.Infrastructure.Persistence._Data.Configs._Common;

namespace SocialMediaApp.Infrastructure.Persistence._Data.Configs.SocialLinkConfigs
{
    internal class SocialLinkConfigurations : BaseEntityConfigurations<SocialLink, int>
    {
        public override void Configure(EntityTypeBuilder<SocialLink> builder)
        {
            base.Configure(builder);

            builder.Property(s => s.Platform)
                   .HasConversion(
                          (p => p.ToString()),
                          (p => (SocialPlatform)Enum.Parse(typeof(SocialPlatform), p)));
        }
    }
}
