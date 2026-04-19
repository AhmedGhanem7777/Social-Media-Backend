using SocialMediaApp.Core.Entities._Common.Enums;

namespace SocialMediaApp.Application.DTOs.Hide
{
    public class HiddenItemToReturnDto
    {
        public int Id { get; set; }
        public int ContentId { get; set; }
        public ContentType ContentType { get; set; }
        public DateTime HiddenAt { get; set; }
    }
}
