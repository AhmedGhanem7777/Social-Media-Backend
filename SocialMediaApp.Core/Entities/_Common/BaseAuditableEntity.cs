namespace SocialMediaApp.Core.Entities._Common
{
    public interface IBaseAuditableEntity
    {
        public string? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
    public class BaseAuditableEntity<TKey> : BaseEntity<TKey>, IBaseAuditableEntity
        where TKey : IEquatable<TKey>
    {
        public string? CreatedBy { get; set; } 
        public DateTime CreatedAt { get; set; }
        public string? UpdatedBy { get; set; } 
        public DateTime UpdatedAt { get; set; }
    }
}
