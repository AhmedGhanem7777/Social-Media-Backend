using SocialMediaApp.Application.DTOs.Likes;
using SocialMediaApp.Core.Entities._Common.Enums;

namespace SocialMediaApp.Application.DTOs.Feed
{
    public class PostFeedDto
    {
        public int Id { get; set; }
        public string? Content { get; set; }
        public string? ContentUrl { get; set; }
        public MediaKind MediaKind { get; set; }
        public string? ThumbnailUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public string UserId { get; set; }
        public string DisplayName { get; set; }
        public string UserName { get; set; }
        public string? ProfilePicture { get; set; }
        public int LikesCount { get; set; }
        public int SharesCount { get; set; }
        public int CommentsCount { get; set; }
        public int SavesCount { get; set; }
        public bool IsLikedByCurrentUser { get; set; }
        public string? ReactionType { get; set; }
        public List<ContentReactionSummaryDto> Reactions { get; set; } = new();
        public bool IsViewedByCurrentUser { get; set; }
        public bool IsFollow { get; set; }
        public bool IsFriend { get; set; }
        public bool IsShared { get; set; }
        public string? SharedByUserId { get; set; }
        public string? SharedByDisplayName { get; set; }
        public string? SharedByProfilePicture { get; set; }
        public DateTime? SharedAt { get; set; }
        public string? SharedCaption { get; set; }
        public bool IsSavedByCurrentUser { get; set; }
        public bool HasUnseenStory { get; set; }

    }
}
