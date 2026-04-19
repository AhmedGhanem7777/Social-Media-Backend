using SocialMediaApp.Core.Entities._Common.Enums;

namespace SocialMediaApp.Application.DTOs.Hide
{
    public class HideItemDto
    {
        public int ContentId { get; set; }
        public ContentType ContentType { get; set; }
    }
}
