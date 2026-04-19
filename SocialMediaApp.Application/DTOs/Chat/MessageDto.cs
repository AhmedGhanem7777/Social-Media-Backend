namespace SocialMediaApp.Application.DTOs.Chat
{
    public class MessageDto
    {
        public Guid MessageId { get; set; }
        public string SenderId { get; set; } = null!;
        public string SenderName { get; set; } = null!;
        public string? SenderAvatar { get; set; }
        public string Content { get; set; } = null!;
        public DateTime SentAt { get; set; }
        public bool IsRead { get; set; }
        public bool IsOwn { get; set; }
        public Guid? ReplyToMessageId { get; set; }
        public string? ParentContent { get; set; }
        public string? ParentSenderName { get; set; }
        public List<ReactionDto> Reactions { get; set; } = new();
    }
}
