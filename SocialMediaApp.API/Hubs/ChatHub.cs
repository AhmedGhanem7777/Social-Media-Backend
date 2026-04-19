using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using SocialMediaApp.Application.Abstraction.Contracts.Chat;
using SocialMediaApp.Application.DTOs.Chat;

namespace SocialMediaApp.API.Hubs
{
    public class ChatHub(IChatService _chatService, IOnlineTracker _onlineTracker, IChatNotifier _chatNotifier) : Hub
    {
        private string GetUserId()
        {
            return Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? throw new HubException("User not authenticated.");
        }

        public override async Task OnConnectedAsync()
        {
            var userId = GetUserId();

            // Map userId to connectionId for targeted messaging
            await Groups.AddToGroupAsync(Context.ConnectionId, userId);

            await _onlineTracker.SetOnlineAsync(userId);

            // Notify contacts that user is online
            await Clients.Others.SendAsync("UserOnline", userId);

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = GetUserId();

            await Groups.RemoveFromGroupAsync(Context.ConnectionId, userId);

            await _onlineTracker.SetOfflineAsync(userId);

            // Notify contacts that user is offline
            await Clients.Others.SendAsync("UserOffline", userId);

            await base.OnDisconnectedAsync(exception);
        }

        public async Task SendMessage(string receiverId, string content, Guid? replyToMessageId = null)
        {
            var dto = new SendMessageRequest
            {
                ReceiverId = receiverId,
                Content = content,
                ReplyToMessageId = replyToMessageId
            };

            await _chatService.SendMessageAsync(Context.User!, dto);
        }

        public async Task NotifyTyping(string receiverId, bool isTyping)
        {
            var senderId = GetUserId();

            var dto = new TypingNotificationDto
            {
                SenderId = senderId,
                IsTyping = isTyping
            };

            await _chatNotifier.NotifyTypingAsync(receiverId, dto);
        }

        public async Task MarkRead(string senderId)
        {
            await _chatService.MarkAsReadAsync(senderId, Context.User!);
        }
    }
}
