using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Chat;
using SocialMediaApp.Core.Entities._Common.Enums;
using System.Security.Claims;

namespace SocialMediaApp.Application.Abstraction.Contracts.Chat
{
    public interface IChatService
    {
        Task<Result> SendMessageAsync(ClaimsPrincipal claimsPrincipal, SendMessageRequest dto);
        Task<Result> GetConversationAsync(ClaimsPrincipal claimsPrincipal, string otherUserId, int pageIndex, int pageSize);
        Task<Result> GetChatListAsync(ClaimsPrincipal claimsPrincipal);
        Task<Result> GetAllConversationAsync(ClaimsPrincipal claimsPrincipal);
        Task<Result> MarkAsReadAsync(string senderId, ClaimsPrincipal claimsPrincipal);
        Task<Result> DeleteMessageAsync(Guid messageId, ClaimsPrincipal claimsPrincipal);
        Task<Result> ReactToMessageAsync(ClaimsPrincipal claimsPrincipal, Guid messageId, ReactionType reactionType);
    }
}
