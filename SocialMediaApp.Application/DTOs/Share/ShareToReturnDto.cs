using SocialMediaApp.Core.Entities._Common.Enums;

namespace SocialMediaApp.Application.DTOs.Share
{
    public class ShareToReturnDto
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string DisplayName { get; set; }
        public string? ProfilePicture { get; set; }
        public string? Caption { get; set; }
        public int? PostId { get; set; }
        public int? ReelId { get; set; }
        public ContentType ContentType { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
