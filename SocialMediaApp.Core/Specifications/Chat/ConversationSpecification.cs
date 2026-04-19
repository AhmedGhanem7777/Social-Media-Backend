using SocialMediaApp.Core.Entities.Chat;

namespace SocialMediaApp.Core.Specifications.Chat
{
    public class ConversationSpecification : BaseSpecifications<ChatMessage, Guid>
    {
        public ConversationSpecification(string user1, string user2, int pageIndex, int pageSize)
            : base(m => !m.IsDeleted &&
                       ((m.SenderId == user1 && m.ReceiverId == user2) ||
                        (m.SenderId == user2 && m.ReceiverId == user1)))
        {
            AddInclude(m => m.Sender);
            AddInclude(m => m.Reactions);
            AddInclude(m => m.ReplyToMessage!);
            ApplyOrderByDescending(m => m.SentAt);
            ApplyPagination((pageIndex - 1) * pageSize, pageSize);
        }
    }
}
