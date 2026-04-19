using SocialMediaApp.Application.Utilities;

namespace SocialMediaApp.Application.Helpers
{
    public interface IMailService
    {
        Task SendAsync(Email email, CancellationToken cancellationToken = default);
    }
}
