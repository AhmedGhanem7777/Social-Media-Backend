namespace SocialMediaApp.Application.DTOs.Stories
{
    public class StoryViewerDto
    {
        public required string UserId { get; set; }
        public required string DisplayName { get; set; }
        public string? ProfilePicture { get; set; }
        public DateTime ViewedAt { get; set; }
    }
}
