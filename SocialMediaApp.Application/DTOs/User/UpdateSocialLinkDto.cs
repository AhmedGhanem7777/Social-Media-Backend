using SocialMediaApp.Core.Entities._Common.Enums;

namespace SocialMediaApp.Application.DTOs.User
{
    public class UpdateSocialLinkDto
    {
        public SocialPlatform Platform { get; set; }
        public string? Url { get; set; }
    }
}
