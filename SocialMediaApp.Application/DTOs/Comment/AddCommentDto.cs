using SocialMediaApp.Core.Entities._Common.Enums;

namespace SocialMediaApp.Application.DTOs.Comment
{
    public class AddCommentDto
    {
        public int ContentId { get; set; }
        public ContentType ContentType { get; set; }
        public string Text { get; set; } = null!;
        public int? ParentCommentId { get; set; }
    }
}
