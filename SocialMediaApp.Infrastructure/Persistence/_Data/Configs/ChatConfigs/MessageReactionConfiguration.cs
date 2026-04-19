using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialMediaApp.Core.Entities.Chat;
using SocialMediaApp.Infrastructure.Persistence._Data.Configs._Common;

namespace SocialMediaApp.Infrastructure.Persistence._Data.Configs.ChatConfigs
{
    internal class MessageReactionConfiguration : BaseEntityConfigurations<MessageReaction, Guid>
    {
        public override void Configure(EntityTypeBuilder<MessageReaction> builder)
        {
            base.Configure(builder);

            builder.Property(r => r.Id)
                .ValueGeneratedNever();

            builder.Property(r => r.ReactionType)
                .IsRequired();

            builder.Property(r => r.UserId)
                .IsRequired();

            // FK to ChatMessage
            builder.HasOne(r => r.Message)
                .WithMany(m => m.Reactions)
                .HasForeignKey(r => r.MessageId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique constraint: one reaction type per user per message
            builder.HasIndex(r => new { r.MessageId, r.UserId, r.ReactionType })
                .IsUnique();
        }
    }
}
