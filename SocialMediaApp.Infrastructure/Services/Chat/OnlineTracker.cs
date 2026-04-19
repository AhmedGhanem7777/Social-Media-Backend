using Microsoft.Extensions.Caching.Memory;
using SocialMediaApp.Application.Abstraction.Contracts.Chat;

namespace SocialMediaApp.Infrastructure.Services.Chat
{
    public class OnlineTracker : IOnlineTracker
    {
        private readonly IMemoryCache _cache;
        private static readonly TimeSpan OnlineExpiration = TimeSpan.FromMinutes(30);

        public OnlineTracker(IMemoryCache cache)
        {
            _cache = cache;
        }

        public Task SetOnlineAsync(string userId)
        {
            _cache.Set($"online:{userId}", true, OnlineExpiration);
            return Task.CompletedTask;
        }

        public Task SetOfflineAsync(string userId)
        {
            _cache.Remove($"online:{userId}");
            return Task.CompletedTask;
        }

        public Task<bool> IsOnlineAsync(string userId)
        {
            var isOnline = _cache.TryGetValue($"online:{userId}", out _);
            return Task.FromResult(isOnline);
        }
    }
}
