using SocialMediaApp.Core.Entities._Common;

namespace SocialMediaApp.Core.Entities.Identity
{
    public class PasswordResetOtp : BaseEntity<Guid>
    {
        public string UserId { get; set; } = default!;
        public virtual ApplicationUser User { get; set; } = default!;
        public string OtpHash { get; set; } = default!;
        public DateTime ExpiryDate { get; set; }
        public bool IsUsed { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
