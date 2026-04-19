namespace SocialMediaApp.Core.Entities._Common
{
    public interface IBaseEntity<TKey> 
        where TKey : IEquatable<TKey>
    {
        TKey Id { get; set; }
    }
    public class BaseEntity<TKey> : IBaseEntity<TKey>
    where TKey : IEquatable<TKey>
    {
        public TKey Id { get; set; }
    }
}
