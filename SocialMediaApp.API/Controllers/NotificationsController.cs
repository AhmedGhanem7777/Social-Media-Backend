using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialMediaApp.API.Controllers._Common;
using SocialMediaApp.Application.Abstraction.Contracts.Notification;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Core.Specifications.Notifications;
using Swashbuckle.AspNetCore.Annotations;

namespace SocialMediaApp.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsController(INotificationService _notificationService) : BaseController
    {
        [HttpGet]
        [SwaggerOperation(Summary = "Get all notifications", Description = "Retrieves a paginated list of notifications for the authenticated user.")]
        [SwaggerResponse(200, "Notifications retrieved successfully", typeof(Result))]
        public async Task<ActionResult<Result>> GetNotifications([FromQuery] NotificationSpecParams pagingParams, CancellationToken ct)
        {
            var result = await _notificationService.GetNotificationsForUserAsync(User, pagingParams, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpGet("unread-count")]
        [SwaggerOperation(Summary = "Get unread notifications count", Description = "Retrieves the count of unread notifications for the authenticated user.")]
        [SwaggerResponse(200, "Unread count retrieved successfully", typeof(Result))]
        public async Task<ActionResult<Result>> GetUnreadCount(CancellationToken ct)
        {
            var result = await _notificationService.GetUnreadNotificationsCountAsync(User, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpPatch("{id}/read")]
        [SwaggerOperation(Summary = "Mark notification as read", Description = "Marks the specified notification as read.")]
        [SwaggerResponse(200, "Notification marked as read successfully", typeof(Result))]
        [SwaggerResponse(404, "Notification not found", typeof(Result))]
        public async Task<ActionResult<Result>> MarkAsRead(int id, CancellationToken ct)
        {
            var result = await _notificationService.MarkAsReadAsync(User, id, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpPatch("read-all")]
        [SwaggerOperation(Summary = "Mark all notifications as read", Description = "Marks all notifications for the authenticated user as read.")]
        [SwaggerResponse(200, "All notifications marked as read successfully", typeof(Result))]
        public async Task<ActionResult<Result>> MarkAllAsRead(CancellationToken ct)
        {
            var result = await _notificationService.MarkAllAsReadAsync(User, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }

        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Delete a notification", Description = "Deletes the specified notification.")]
        [SwaggerResponse(200, "Notification deleted successfully", typeof(Result))]
        [SwaggerResponse(404, "Notification not found", typeof(Result))]
        public async Task<ActionResult<Result>> DeleteNotification(int id, CancellationToken ct)
        {
            var result = await _notificationService.DeleteNotificationAsync(User, id, ct);
            return result.IsSuccess ? Ok(result) : HandleFailure(result);
        }
    }
}
