namespace SocialMediaApp.Application.DTOs.Notification
{
    public class NotificationToReturnDto
    {
        public int Id { get; set; }
        public required string UserId { get; set; }
        public required string ActorId { get; set; }
        public required string ActorName { get; set; }
        public string? ActorProfilePicture { get; set; }
        public string Type { get; set; }
        public int ContentId { get; set; }
        public required string Message { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
