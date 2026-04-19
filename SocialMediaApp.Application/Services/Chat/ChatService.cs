using AutoMapper;
using Microsoft.AspNetCore.Identity;
using SocialMediaApp.Application.Abstraction.Contracts.Chat;
using SocialMediaApp.Application.Abstraction.Results.Errors;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Chat;
using SocialMediaApp.Core.Contracts.UnitOfWork;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Chat;
using SocialMediaApp.Core.Entities.Identity;
using SocialMediaApp.Core.Entities.Friends;
using SocialMediaApp.Core.Specifications.Chat;
using SocialMediaApp.Core.Specifications.Friends;
using System.Security.Claims;

namespace SocialMediaApp.Application.Services.Chat
{
    public class ChatService(IUnitOfWork _unitOfWork, UserManager<ApplicationUser> _userManager, IChatNotifier _chatNotifier, IOnlineTracker _onlineTracker, IMapper _mapper) : IChatService
    {
        // Sends a message from the current user to another user.
        public async Task<Result> SendMessageAsync(ClaimsPrincipal claimsPrincipal, SendMessageRequest dto)
        {
            // Extract sender ID from claims
            var senderId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(senderId))
                return Result.Failure(Error.Unauthorized);

            // Fetch sender and receiver details
            var sender = await _userManager.FindByIdAsync(senderId);
            if (sender is null)
                return Result.Failure(Error.NotFound("Sender not found."));

            var receiver = await _userManager.FindByIdAsync(dto.ReceiverId);
            if (receiver is null)
                return Result.Failure(Error.NotFound("Receiver not found."));

            // Prevent self-messaging
            if (senderId == dto.ReceiverId)
                return Result.Failure(Error.BadRequest("You cannot send a message to yourself."));

            // Create and save new chat message
            var chatMessage = new ChatMessage
            {
                Id = Guid.NewGuid(),
                SenderId = senderId,
                ReceiverId = dto.ReceiverId,
                Content = dto.Content,
                SentAt = DateTime.UtcNow,
                ReplyToMessageId = dto.ReplyToMessageId,
                Sender = sender,
                Receiver = receiver
            };

            await _unitOfWork.GetRepository<ChatMessage, Guid>().AddAsync(chatMessage);
            await _unitOfWork.CompleteAsync();

            // Notify receiver with mapped data context
            var messageDtoForReceiver = _mapper.Map<MessageDto>(chatMessage, opt => opt.Items["CurrentUserId"] = dto.ReceiverId);
            await _chatNotifier.NotifyMessageAsync(dto.ReceiverId, messageDtoForReceiver);

            var messageDtoForSender = _mapper.Map<MessageDto>(chatMessage, opt => opt.Items["CurrentUserId"] = senderId);
            return Result.Success(messageDtoForSender);
        }

        // Retrieves paginated messages for a conversation between two users.
        public async Task<Result> GetConversationAsync(ClaimsPrincipal claimsPrincipal, string otherUserId, int page, int pageSize)
        {
            // Extract current user ID
            var currentUserId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
                return Result.Failure(Error.Unauthorized);

            // Fetch other user to verify existence
            var otherUser = await _userManager.FindByIdAsync(otherUserId);
            if (otherUser is null)
                return Result.Failure(Error.NotFound("User not found."));

            // Get messages using conversation specification
            var spec = new ConversationSpecification(currentUserId, otherUserId, page, pageSize);
            var messages = await _unitOfWork.GetRepository<ChatMessage, Guid>().GetAllWithSpecAsync(spec);

            // Map messages to DTOs with current user context
            var messageDtos = _mapper.Map<IEnumerable<MessageDto>>(messages, opt => opt.Items["CurrentUserId"] = currentUserId);

            return Result.Success(messageDtos);
        }

        // Retrieves the list of recent chats with unread counts and online status.
        public async Task<Result> GetChatListAsync(ClaimsPrincipal claimsPrincipal)
        {
            // Extract current user ID
            var currentUserId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
                return Result.Failure(Error.Unauthorized);

            // Fetch messages relevant to the user's chat list
            var spec = new ChatListSpecification(currentUserId);
            var messages = await _unitOfWork.GetRepository<ChatMessage, Guid>().GetAllWithSpecAsync(spec);

            var chatList = new List<ChatListDto>();

            // Group messages by chat partner (sender or receiver)
            var grouped = messages
                .GroupBy(m => m.SenderId == currentUserId ? m.ReceiverId : m.SenderId);

            foreach (var group in grouped)
            {
                var partnerId = group.Key;
                var partner = group.First().SenderId == currentUserId ? group.First().Receiver : group.First().Sender;
                if (partner is null) continue;

                var lastMessage = group.OrderByDescending(m => m.SentAt).First();
                var unreadCount = group.Count(m => m.ReceiverId == currentUserId && !m.IsRead);
                var isOnline = await _onlineTracker.IsOnlineAsync(partnerId);

                // Add formatted chat summary
                chatList.Add(new ChatListDto
                {
                    UserId = partnerId,
                    UserName = partner.DisplayName,
                    UserAvatar = partner.ProfilePicture,
                    LastMessage = lastMessage.Content,
                    LastMessageTime = lastMessage.SentAt,
                    UnreadCount = unreadCount,
                    IsOnline = isOnline
                });
            }

            // Order by latest message time
            chatList = chatList.OrderByDescending(c => c.LastMessageTime).ToList();

            return Result.Success(chatList);
        }

        // Retrieves all conversations, including friends with no message history.
        public async Task<Result> GetAllConversationAsync(ClaimsPrincipal claimsPrincipal)
        {
            var currentUserId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
                return Result.Failure(Error.Unauthorized);

            // 1. Get all messages to build the existing chat list
            var messageSpec = new ChatListSpecification(currentUserId);
            var messages = await _unitOfWork.GetRepository<ChatMessage, Guid>().GetAllWithSpecAsync(messageSpec);

            // 2. Get all accepted friends
            var friendSpec = new AllFriendsWithDetailsSpecification(currentUserId);
            var friendships = await _unitOfWork.GetRepository<Friend, int>().GetAllWithSpecAsync(friendSpec);

            var chatList = new List<ChatListDto>();
            var processedUserIds = new HashSet<string>();

            // 3. Process existing messages
            var groupedMessages = messages
                .GroupBy(m => m.SenderId == currentUserId ? m.ReceiverId : m.SenderId);

            foreach (var group in groupedMessages)
            {
                var partnerId = group.Key;
                var firstMsg = group.First();
                var partner = firstMsg.SenderId == currentUserId ? firstMsg.Receiver : firstMsg.Sender;
                if (partner is null) continue;

                var lastMessage = group.OrderByDescending(m => m.SentAt).First();
                var unreadCount = group.Count(m => m.ReceiverId == currentUserId && !m.IsRead);
                var isOnline = await _onlineTracker.IsOnlineAsync(partnerId);

                chatList.Add(new ChatListDto
                {
                    UserId = partnerId,
                    UserName = partner.DisplayName,
                    UserAvatar = partner.ProfilePicture,
                    LastMessage = lastMessage.Content,
                    LastMessageTime = lastMessage.SentAt,
                    UnreadCount = unreadCount,
                    IsOnline = isOnline
                });

                processedUserIds.Add(partnerId);
            }

            // 4. Add friends who haven't messaged yet
            foreach (var friendship in friendships)
            {
                var friend = friendship.RequesterId == currentUserId ? friendship.Addressee : friendship.Requester;
                if (friend is null || processedUserIds.Contains(friend.Id)) continue;

                var isOnline = await _onlineTracker.IsOnlineAsync(friend.Id);

                chatList.Add(new ChatListDto
                {
                    UserId = friend.Id,
                    UserName = friend.DisplayName,
                    UserAvatar = friend.ProfilePicture,
                    LastMessage = null,
                    LastMessageTime = null,
                    UnreadCount = 0,
                    IsOnline = isOnline
                });

                processedUserIds.Add(friend.Id);
            }

            // 5. Order by latest message time (nulls last)
            chatList = chatList
                .OrderByDescending(c => c.LastMessageTime.HasValue)
                .ThenByDescending(c => c.LastMessageTime)
                .ThenBy(c => c.UserName)
                .ToList();

            return Result.Success(chatList);
        }

        // Marks all unread messages from a sender to the current user as read.
        public async Task<Result> MarkAsReadAsync(string senderId, ClaimsPrincipal claimsPrincipal)
        {
            // Extract receiver ID
            var receiverId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(receiverId))
                return Result.Failure(Error.Unauthorized);

            // Find unread messages for this pair
            var spec = new UnreadMessagesSpecification(senderId, receiverId);
            var messages = await _unitOfWork.GetRepository<ChatMessage, Guid>().GetAllWithSpecAsync(spec, withTracking: true);

            if (!messages.Any())
                return Result.Success();

            // Update read status for each message
            foreach (var message in messages)
            {
                message.IsRead = true;
                _unitOfWork.GetRepository<ChatMessage, Guid>().Update(message);
            }

            // Commit and notify sender of read receipt
            var result = await _unitOfWork.CompleteAsync();
            if (result > 0)
            {
                await _chatNotifier.NotifyReadReceiptAsync(senderId, receiverId);
            }

            return Result.Success();
        }

        // Performs a soft delete on a specific chat message.
        public async Task<Result> DeleteMessageAsync(Guid messageId, ClaimsPrincipal claimsPrincipal)
        {
            // Extract user ID
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Result.Failure(Error.Unauthorized);

            // Retrieve message and check ownership
            var message = await _unitOfWork.GetRepository<ChatMessage, Guid>().GetByIdAsync(messageId);
            if (message is null || message.IsDeleted)
                return Result.Failure(Error.NotFound("Message not found."));

            if (message.SenderId != userId)
                return Result.Failure(Error.Forbidden("You can only delete your own messages."));

            // Mark as deleted and notify receiver
            message.IsDeleted = true;
            _unitOfWork.GetRepository<ChatMessage, Guid>().Update(message);
            await _unitOfWork.CompleteAsync();

            await _chatNotifier.NotifyMessageDeletedAsync(message.ReceiverId, messageId);

            return Result.Success();
        }

        // Adds or toggles a reaction on a chat message.
        public async Task<Result> ReactToMessageAsync(ClaimsPrincipal claimsPrincipal, Guid messageId, ReactionType reactionType)
        {
            // Extract user ID
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Result.Failure(Error.Unauthorized);

            // Fetch message with existing reactions
            var spec = new ChatMessagesWithReactionsByIdSpecification(messageId);
            var message = await _unitOfWork.GetRepository<ChatMessage, Guid>().GetByIdWithSpecAsync(spec);
            
            if (message is null)
                return Result.Failure(Error.NotFound("Message not found."));

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return Result.Failure(Error.NotFound("User not found."));

            // Toggle or update reaction
            var existingReaction = message.Reactions
                .FirstOrDefault(r => r.UserId == userId && r.ReactionType == reactionType);

            if (existingReaction is not null)
            {
                _unitOfWork.GetRepository<MessageReaction, Guid>().Delete(existingReaction);
            }
            else
            {
                // Enforce one reaction per user per message
                var previousReaction = message.Reactions.FirstOrDefault(r => r.UserId == userId);
                if (previousReaction is not null)
                    _unitOfWork.GetRepository<MessageReaction, Guid>().Delete(previousReaction);

                var reaction = new MessageReaction
                {
                    Id = Guid.NewGuid(),
                    MessageId = messageId,
                    UserId = userId,
                    ReactionType = reactionType,
                    User = user,
                    Message = message
                };

                await _unitOfWork.GetRepository<MessageReaction, Guid>().AddAsync(reaction);
            }

            await _unitOfWork.CompleteAsync();

            // Re-fetch and notify participants with correct context flags
            var updatedMessage = await _unitOfWork.GetRepository<ChatMessage, Guid>().GetByIdWithSpecAsync(spec);
            var messageDtoForReactor = _mapper.Map<MessageDto>(updatedMessage, opt => opt.Items["CurrentUserId"] = userId);
            var targetUserId = message.SenderId == userId ? message.ReceiverId : message.SenderId;
            var messageDtoForTarget = _mapper.Map<MessageDto>(updatedMessage, opt => opt.Items["CurrentUserId"] = targetUserId);
            
            // Send reaction update notification
            foreach (var dto in messageDtoForTarget.Reactions)
            {
                await _chatNotifier.NotifyReactionAsync(targetUserId, messageId, dto);
            }

            return Result.Success(messageDtoForReactor.Reactions);
        }
    }
}
