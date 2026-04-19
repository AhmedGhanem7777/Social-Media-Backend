namespace SocialMediaApp.Application.Abstraction.Contracts.Cache
{
    public interface ICacheService
    {
        void Remove(string key);
        Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null);
    }
}
