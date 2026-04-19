using Microsoft.AspNetCore.SignalR;
using SocialMediaApp.Application.Abstraction.Contracts.Chat;
using SocialMediaApp.Application.DTOs.Chat;

namespace SocialMediaApp.API.Hubs
{
    public class ChatNotifier(IHubContext<ChatHub> _hubContext) : IChatNotifier
    {
        public async Task NotifyMessageAsync(string receiverId, MessageDto message)
        {
            await _hubContext.Clients.Group(receiverId).SendAsync("ReceiveMessage", message);
        }

        public async Task NotifyTypingAsync(string receiverId, TypingNotificationDto dto)
        {
            await _hubContext.Clients.Group(receiverId).SendAsync("TypingNotification", dto);
        }

        public async Task NotifyReadReceiptAsync(string senderId, string receiverId)
        {
            await _hubContext.Clients.Group(senderId).SendAsync("ReadReceipt", receiverId);
        }

        public async Task NotifyMessageDeletedAsync(string receiverId, Guid messageId)
        {
            await _hubContext.Clients.Group(receiverId).SendAsync("MessageDeleted", messageId);
        }

        public async Task NotifyReactionAsync(string receiverId, Guid messageId, ReactionDto reaction)
        {
            await _hubContext.Clients.Group(receiverId).SendAsync("ReactionUpdated", messageId, reaction);
        }
    }
}
