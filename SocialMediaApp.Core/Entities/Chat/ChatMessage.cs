using SocialMediaApp.Core.Entities._Common;
using SocialMediaApp.Core.Entities.Identity;

namespace SocialMediaApp.Core.Entities.Chat
{
    public class ChatMessage : BaseEntity<Guid>
    {
        public required string SenderId { get; set; }
        public required string ReceiverId { get; set; }
        public required string Content { get; set; }
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public bool IsRead { get; set; }
        public bool IsDeleted { get; set; }
        public Guid? ReplyToMessageId { get; set; }

        // Navigation properties
        public virtual required ApplicationUser Sender { get; set; }
        public virtual required ApplicationUser Receiver { get; set; }
        public virtual ChatMessage? ReplyToMessage { get; set; }
        public virtual ICollection<ChatMessage> Replies { get; set; } = new List<ChatMessage>();
        public virtual ICollection<MessageReaction> Reactions { get; set; } = new List<MessageReaction>();
    }
}
