using SocialMediaApp.Core.Entities._Common.Enums;

namespace SocialMediaApp.Application.DTOs.Likes
{
    public class LikeToggleRequest
    {
        public int ContentId { get; set; }
        public ContentType ContentType { get; set; }
        public ReactionType ReactionType { get; set; }
    }
}
