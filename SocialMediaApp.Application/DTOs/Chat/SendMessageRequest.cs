using System.ComponentModel.DataAnnotations;

namespace SocialMediaApp.Application.DTOs.Chat
{
    public class SendMessageRequest
    {
        public required string ReceiverId { get; set; }
        public required string Content { get; set; }
        public Guid? ReplyToMessageId { get; set; }
    }
}
