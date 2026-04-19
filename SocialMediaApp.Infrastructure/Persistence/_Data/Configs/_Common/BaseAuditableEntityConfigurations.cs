using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialMediaApp.Core.Entities._Common;

namespace SocialMediaApp.Infrastructure.Persistence._Data.Configs._Common
{
    internal class BaseAuditableEntityConfigurations<TEntity, TKey> : BaseEntityConfigurations<TEntity, TKey>
        where TEntity : BaseAuditableEntity<TKey>
        where TKey : IEquatable<TKey>
    {
        public override void Configure(EntityTypeBuilder<TEntity> builder)
        {
            base.Configure(builder);
        }
    }
}
