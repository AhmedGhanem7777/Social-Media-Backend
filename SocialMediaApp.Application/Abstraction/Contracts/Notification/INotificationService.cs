using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Common;
using SocialMediaApp.Application.DTOs.Notification;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Specifications._Common.Feed;
using SocialMediaApp.Core.Specifications.Notifications;
using System.Security.Claims;

namespace SocialMediaApp.Application.Abstraction.Contracts.Notification
{
    public interface INotificationService
    {
        Task<Result<Pagination<NotificationToReturnDto>>> GetNotificationsForUserAsync(ClaimsPrincipal claimsPrincipal, NotificationSpecParams pagingParams, CancellationToken cancellationToken = default);
        Task<Result<int>> GetUnreadNotificationsCountAsync(ClaimsPrincipal claimsPrincipal, CancellationToken cancellationToken = default);
        Task<Result> MarkAsReadAsync(ClaimsPrincipal claimsPrincipal, int notificationId, CancellationToken cancellationToken = default);
        Task<Result> MarkAllAsReadAsync(ClaimsPrincipal claimsPrincipal, CancellationToken cancellationToken = default);
        Task<Result> DeleteNotificationAsync(ClaimsPrincipal claimsPrincipal, int notificationId, CancellationToken cancellationToken = default);
        Task NotifyFollowersAsync(string userId, NotificationType type, int contentId, string message, CancellationToken cancellationToken = default);
        Task SendNotificationAsync(string userId, string actorId, NotificationType type, int contentId, string message, CancellationToken cancellationToken = default);
    }
}
