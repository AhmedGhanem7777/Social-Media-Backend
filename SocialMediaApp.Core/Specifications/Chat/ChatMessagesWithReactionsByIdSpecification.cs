using SocialMediaApp.Core.Entities.Chat;
using SocialMediaApp.Core.Specifications;

namespace SocialMediaApp.Core.Specifications.Chat
{
    public class ChatMessagesWithReactionsByIdSpecification : BaseSpecifications<ChatMessage, Guid>
    {
        public ChatMessagesWithReactionsByIdSpecification(Guid messageId)
            : base(m => m.Id == messageId && !m.IsDeleted)
        {
            AddInclude(m => m.Reactions);
            AddInclude(m => m.Sender);
            AddInclude(m => m.Receiver);
        }
    }
}
