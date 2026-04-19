namespace SocialMediaApp.Application.DTOs.Feed
{
    public class StoryFeedDto
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string DisplayName { get; set; }
        public string? ProfilePicture { get; set; }
        public bool IsViewedByCurrentUser { get; set; }
        public bool IsOwnStory { get; set; }
        public bool HasUnseenStory { get; set; }
    }
}
