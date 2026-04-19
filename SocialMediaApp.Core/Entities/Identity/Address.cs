using SocialMediaApp.Core.Entities._Common;

namespace SocialMediaApp.Core.Entities.Identity
{
    public class Address : BaseEntity<int>
    {
        public string? City { get; set; }
        public string? Country { get; set; }
        public string UserId { get; set; }

        // Navigation Properties
        public virtual ApplicationUser User { get; set; }
    }
}
