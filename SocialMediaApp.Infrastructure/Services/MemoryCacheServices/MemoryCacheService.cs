using Microsoft.Extensions.Caching.Memory;
using SocialMediaApp.Application.Abstraction.Contracts.Cache;

namespace SocialMediaApp.Infrastructure.Services.MemoryCacheServices
{
    public class MemoryCacheService(IMemoryCache _cache) : ICacheService
    {
        public void Remove(string key) => _cache.Remove(key);

        public async Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null)
        {
            return (await _cache.GetOrCreateAsync(key, async entry =>
            {
                if (expiration.HasValue)
                    entry.SetAbsoluteExpiration(expiration.Value);
                else
                    entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(5)); // default

                entry.SetSlidingExpiration(TimeSpan.FromMinutes(2));

                return await factory();
            }))!;
        }
    }
}
