using SocialMediaApp.Application.DTOs.Likes;
using SocialMediaApp.Application.DTOs.Post;
using SocialMediaApp.Application.DTOs.Reels;
using SocialMediaApp.Core.Entities._Common.Enums;
using System.Text.Json.Serialization;

namespace SocialMediaApp.Application.DTOs.Save
{
    public class SaveItemsToReturnDto
    {
        public int Id { get; set; }
        public string? ContentUrl { get; set; }
        public int LikesCount { get; set; }
        public List<ContentReactionSummaryDto> Reactions { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public string? UserId { get; set; }
        public string? DisplayName { get; set; }
        public string? ProfilePicture { get; set; }
        public string? ThumbnailUrl { get; set; }
        public MediaKind MediaKind { get; set; }
        public bool HasUnseenStory { get; set; }
    }
}
