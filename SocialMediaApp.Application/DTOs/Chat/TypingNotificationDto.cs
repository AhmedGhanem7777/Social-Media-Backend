namespace SocialMediaApp.Application.DTOs.Chat
{
    public class TypingNotificationDto
    {
        public string SenderId { get; set; } = null!;
        public bool IsTyping { get; set; }
    }
}
