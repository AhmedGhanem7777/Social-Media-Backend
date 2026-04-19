namespace SocialMediaApp.Application.Abstraction.Contracts.Chat
{
    public interface IOnlineTracker
    {
        Task SetOnlineAsync(string userId);
        Task SetOfflineAsync(string userId);
        Task<bool> IsOnlineAsync(string userId);
    }
}
