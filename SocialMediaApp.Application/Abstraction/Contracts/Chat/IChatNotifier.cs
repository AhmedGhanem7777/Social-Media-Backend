using SocialMediaApp.Application.DTOs.Chat;

namespace SocialMediaApp.Application.Abstraction.Contracts.Chat
{
    public interface IChatNotifier
    {
        Task NotifyMessageAsync(string receiverId, MessageDto message);
        Task NotifyTypingAsync(string receiverId, TypingNotificationDto dto);
        Task NotifyReadReceiptAsync(string senderId, string receiverId);
        Task NotifyMessageDeletedAsync(string receiverId, Guid messageId);
        Task NotifyReactionAsync(string receiverId, Guid messageId, ReactionDto reaction);
    }
}
