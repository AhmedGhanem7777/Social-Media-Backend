using SocialMediaApp.Core.Entities._Common.Enums;

namespace SocialMediaApp.Application.DTOs.Comment
{
    public class CommentsDto
    {
        public ContentType ContentType { get; set; }
        public int ContentId { get; set; }
    }
}
