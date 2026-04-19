using SocialMediaApp.Core.Entities._Common;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Identity;

namespace SocialMediaApp.Core.Entities.Chat
{
    public class MessageReaction : BaseEntity<Guid>
    {
        public Guid MessageId { get; set; }
        public required string UserId { get; set; }
        public ReactionType ReactionType { get; set; }

        // Navigation properties
        public virtual required ChatMessage Message { get; set; }
        public virtual required ApplicationUser User { get; set; }
    }
}
