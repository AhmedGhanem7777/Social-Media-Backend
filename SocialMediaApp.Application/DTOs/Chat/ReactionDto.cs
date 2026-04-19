namespace SocialMediaApp.Application.DTOs.Chat
{
    public class ReactionDto
    {
        public string ReactionType { get; set; } = null!;
        public int Count { get; set; }
        public bool ReactedByMe { get; set; }
    }
}
