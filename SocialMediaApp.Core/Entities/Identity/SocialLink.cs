using SocialMediaApp.Core.Entities._Common;
using SocialMediaApp.Core.Entities._Common.Enums;

namespace SocialMediaApp.Core.Entities.Identity
{
    public class SocialLink : BaseEntity<int>
    {
        public SocialPlatform Platform { get; set; }
        public string? Url { get; set; }
        public required string UserId { get; set; }

        // Navigation Properties
        public virtual ApplicationUser User { get; set; }
    }
}
