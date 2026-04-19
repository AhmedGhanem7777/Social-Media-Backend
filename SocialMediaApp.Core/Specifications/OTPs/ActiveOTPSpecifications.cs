using SocialMediaApp.Core.Entities.Identity;

namespace SocialMediaApp.Core.Specifications.OTPs
{
    public class ActiveOTPSpecifications : BaseSpecifications<PasswordResetOtp, Guid>
    {
        public ActiveOTPSpecifications(string id, string hashedOtp)
            :base(x => x.UserId == id && x.OtpHash == hashedOtp && !x.IsUsed && x.ExpiryDate > DateTime.UtcNow)
        {
            
        }
    }
}
