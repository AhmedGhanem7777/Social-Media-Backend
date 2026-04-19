using SocialMediaApp.Core.Entities._Common.Enums;

namespace SocialMediaApp.Application.DTOs.Save
{
    public class SaveItemDto
    {
        public int ContentId { get; set; }
        public ContentType ContentType { get; set; }
    }
}
