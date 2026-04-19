namespace SocialMediaApp.Application.DTOs.Likes
{
    public class LikeToggleResponseDto
    {
        public int LikesCount { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<ContentReactionSummaryDto> Reactions { get; set; } = new();
    }
}
