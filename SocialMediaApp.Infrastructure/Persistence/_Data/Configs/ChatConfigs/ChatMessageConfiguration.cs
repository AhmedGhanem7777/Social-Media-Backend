using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialMediaApp.Core.Entities.Chat;
using SocialMediaApp.Infrastructure.Persistence._Data.Configs._Common;

namespace SocialMediaApp.Infrastructure.Persistence._Data.Configs.ChatConfigs
{
    internal class ChatMessageConfiguration : BaseEntityConfigurations<ChatMessage, Guid>
    {
        public override void Configure(EntityTypeBuilder<ChatMessage> builder)
        {
            base.Configure(builder);
            
            builder.Property(m => m.Id)
                .ValueGeneratedNever();

            builder.Property(m => m.Content)
                .IsRequired()
                .HasMaxLength(2000);

            builder.Property(m => m.SentAt)
                .IsRequired();

            builder.Property(m => m.IsRead)
                .HasDefaultValue(false);

            builder.Property(m => m.IsDeleted)
                .HasDefaultValue(false);

            // Sender relationship
            builder.HasOne(m => m.Sender)
                .WithMany(u => u.SentChatMessages)
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.NoAction);

            // Receiver relationship
            builder.HasOne(m => m.Receiver)
                .WithMany(u => u.ReceivedChatMessages)
                .HasForeignKey(m => m.ReceiverId)
                .OnDelete(DeleteBehavior.NoAction);

            // Self-referencing reply
            builder.HasOne(m => m.ReplyToMessage)
                .WithMany(m => m.Replies)
                .HasForeignKey(m => m.ReplyToMessageId)
                .OnDelete(DeleteBehavior.NoAction);

            // Indexes for query performance
            builder.HasIndex(m => new { m.SenderId, m.ReceiverId });
            builder.HasIndex(m => m.SentAt);
        }
    }
}
