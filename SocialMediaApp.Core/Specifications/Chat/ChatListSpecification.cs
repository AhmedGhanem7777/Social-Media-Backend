using SocialMediaApp.Core.Entities.Chat;
using SocialMediaApp.Core.Specifications;

namespace SocialMediaApp.Core.Specifications.Chat
{
    public class ChatListSpecification : BaseSpecifications<ChatMessage, Guid>
    {
        public ChatListSpecification(string userId)
            : base(m => !m.IsDeleted && (m.SenderId == userId || m.ReceiverId == userId))
        {
            AddInclude(m => m.Sender);
            AddInclude(m => m.Receiver);
            ApplyOrderByDescending(m => m.SentAt);
        }
    }
}
