using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Shares;

namespace SocialMediaApp.Core.Specifications._Common.Sharing
{
    public class UserSharesCountSpecification : BaseSpecifications<ItemShare, int>
    {
        public UserSharesCountSpecification(string userId, ContentType contentType)
             : base(s => s.UserId == userId && s.ContentType == contentType)
        {
        }
    }
}
