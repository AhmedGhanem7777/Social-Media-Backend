namespace SocialMediaApp.Application.DTOs.Comment
{
    public class CommentToReturnDto
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public string DisplayName { get; set; }
        public string ProfilePicture { get; set; }
        public string UserId { get; set; }
        public int? ParentCommentId { get; set; }
        public int LikesCount { get; set; }
        public int RepliesCount { get; set; }
        public bool IsLikedByCurrentUser { get; set; }
        public string? ReactionType { get; set; }
        public List<SocialMediaApp.Application.DTOs.Likes.ContentReactionSummaryDto> Reactions { get; set; } = new();
    }
}
