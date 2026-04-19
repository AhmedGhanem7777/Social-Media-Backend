namespace SocialMediaApp.Application.DTOs.Stories
{
    public class StoryUserDto
    {
        public string UserId { get; set; }
        public string DisplayName { get; set; }
        public string? ProfilePicture { get; set; }
        public bool HasUnseenStory { get; set; }
        public bool IsOwnStory { get; set; }
    }
}
