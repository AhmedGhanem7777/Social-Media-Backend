using SocialMediaApp.Core.Entities.Identity;

namespace SocialMediaApp.Core.Specifications.OTPs
{
    public class OldOTPSpecification : BaseSpecifications<PasswordResetOtp, Guid>
    {
        public OldOTPSpecification(string Id)
            :base(x => x.UserId == Id && !x.IsUsed)
        {
            
        }
    }
}
