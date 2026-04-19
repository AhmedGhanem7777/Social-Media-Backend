namespace SocialMediaApp.Application.DTOs.Stories
{
    public class StoryToReturnDto
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string MediaUrl { get; set; }
        public string DisplayName { get; set; }
        public string? ProfilePicture { get; set; }
        public bool IsViewedByCurrentUser { get; set; }
        public bool IsOwnStory { get; set; }
        public bool HasUnseenStory { get; set; }
        public int ViewsCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<StoryViewerDto> Viewers { get; set; } = new();
    }
}
