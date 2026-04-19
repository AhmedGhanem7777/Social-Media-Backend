using SocialMediaApp.Core.Entities.Chat;
using SocialMediaApp.Core.Specifications;

namespace SocialMediaApp.Core.Specifications.Chat
{
    public class UnreadMessagesSpecification : BaseSpecifications<ChatMessage, Guid>
    {
        public UnreadMessagesSpecification(string senderId, string receiverId)
            : base(m => m.SenderId == senderId && m.ReceiverId == receiverId && !m.IsRead && !m.IsDeleted)
        {
        }
    }
}
