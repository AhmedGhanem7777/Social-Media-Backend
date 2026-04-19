using AutoMapper;
using Microsoft.Extensions.Localization;
using SocialMediaApp.Application.Abstraction.Contracts.Notification;
using SocialMediaApp.Application.Abstraction.Results.Errors;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Common;
using SocialMediaApp.Application.DTOs.Notification;
using SocialMediaApp.Application.Resources;
using SocialMediaApp.Core.Contracts.UnitOfWork;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Follows;
using SocialMediaApp.Core.Entities.Notifications;
using SocialMediaApp.Core.Specifications.Notifications;
using System.Security.Claims;

namespace SocialMediaApp.Application.Services.Notifications
{
    public class NotificationService(IUnitOfWork _unitOfWork, IMapper _mapper, IStringLocalizer<SharedResource> _localizer) : INotificationService
    {
        // Retrieves a paginated list of notifications for the authenticated user, including actor details.
        public async Task<Result<Pagination<NotificationToReturnDto>>> GetNotificationsForUserAsync(ClaimsPrincipal claimsPrincipal, NotificationSpecParams pagingParams, CancellationToken cancellationToken = default)
        {
            // Verify authorized user
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Result.Failure<Pagination<NotificationToReturnDto>>(Error.Unauthorized);

            var repository = _unitOfWork.GetRepository<Notification, int>();
            
            // Fetch notifications with actor information
            var spec = new GetNotificationsWithActorSpecification(userId, pagingParams);
            var notifications = await repository.GetAllWithSpecAsync(spec, cancellationToken: cancellationToken);
            
            // Get total count for pagination
            var countSpec = new NotificationsCountSpecification(userId, pagingParams);
            var count = await repository.CountAsync(countSpec, cancellationToken);

            var dtos = _mapper.Map<IReadOnlyList<NotificationToReturnDto>>(notifications);

            return Result.Success(new Pagination<NotificationToReturnDto>(pagingParams.PageIndex, pagingParams.PageSize, count, dtos));
        }

        public async Task<Result<int>> GetUnreadNotificationsCountAsync(ClaimsPrincipal claimsPrincipal, CancellationToken cancellationToken = default)
        {
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Result.Failure<int>(Error.Unauthorized);

            var spec = new UnreadNotificationsForUserSpecification(userId);
            var count = await _unitOfWork.GetRepository<Notification, int>().CountAsync(spec, cancellationToken);

            return Result.Success(count);
        }

        // Marks a specific notification as read by the user.
        public async Task<Result> MarkAsReadAsync(ClaimsPrincipal claimsPrincipal, int notificationId, CancellationToken cancellationToken = default)
        {
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Result.Failure(Error.Unauthorized);

            // Fetch and verify ownership
            var repository = _unitOfWork.GetRepository<Notification, int>();
            var notification = await repository.GetByIdAsync(notificationId, cancellationToken);

            if (notification is null || notification.UserId != userId)
                return Result.Failure(Error.NotFound(_localizer["Notification.NotFound"]));

            // Update status
            notification.IsRead = true;
            _unitOfWork.GetRepository<Notification, int>().Update(notification);
            
            return await _unitOfWork.CompleteAsync(cancellationToken) > 0 
                ? Result.Success() 
                : Result.Failure(Error.InternalServerError);
        }

        // Marks all unread notifications for the authenticated user as read.
        public async Task<Result> MarkAllAsReadAsync(ClaimsPrincipal claimsPrincipal, CancellationToken cancellationToken = default)
        {
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Result.Failure(Error.Unauthorized);

            var repository = _unitOfWork.GetRepository<Notification, int>();

            // Find all unread notifications
            var spec = new UnreadNotificationsForUserSpecification(userId);
            var notifications = await repository.GetAllWithSpecAsync(spec, cancellationToken: cancellationToken);

            // Batch update status
            foreach (var notification in notifications)
            {
                notification.IsRead = true;
                repository.Update(notification);
            }

            if (!notifications.Any()) return Result.Success();

            return await _unitOfWork.CompleteAsync(cancellationToken) > 0 
                ? Result.Success() 
                : Result.Failure(Error.InternalServerError);
        }

        // Deletes a specific notification record.
        public async Task<Result> DeleteNotificationAsync(ClaimsPrincipal claimsPrincipal, int notificationId, CancellationToken cancellationToken = default)
        {
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Result.Failure(Error.Unauthorized);

            // Verify ownership before deletion
            var repository = _unitOfWork.GetRepository<Notification, int>();
            var notification = await repository.GetByIdAsync(notificationId, cancellationToken);

            if (notification is null || notification.UserId != userId)
                return Result.Failure(Error.NotFound(_localizer["Notification.NotFound"]));

            repository.Delete(notification);
            
            return await _unitOfWork.CompleteAsync(cancellationToken) > 0 
                ? Result.Success() 
                : Result.Failure(Error.InternalServerError);
        }

        // Dispatches notifications to all followers of a specific user.
        public async Task NotifyFollowersAsync(string userId, NotificationType type, int contentId, string message, CancellationToken cancellationToken = default)
        {
            // Get all followers
            var spec = new FollowersOfUserSpecification(userId);
            var followers = await _unitOfWork.GetRepository<Follow, int>().GetAllWithSpecAsync(spec, cancellationToken: cancellationToken);

            // Create notification for each follower
            foreach (var follower in followers)
            {
                var notification = new Notification
                {
                    UserId = follower.FollowerId,
                    ActorId = userId,
                    Type = type,
                    ContentId = contentId,
                    Message = message
                };
                await _unitOfWork.GetRepository<Notification, int>().AddAsync(notification, cancellationToken);
            }

            await _unitOfWork.CompleteAsync(cancellationToken);
        }

        // Dispatches a single notification to a targeted user.
        public async Task SendNotificationAsync(string userId, string actorId, NotificationType type, int contentId, string message, CancellationToken cancellationToken = default)
        {
            var repository = _unitOfWork.GetRepository<Notification, int>();

            // Avoid duplicate notifications for the same event
            var exists = await repository.AnyAsync(n => n.UserId == userId && n.ActorId == actorId && n.Type == type && n.ContentId == contentId, cancellationToken);
            if (exists) return;

            var notification = new Notification
            {
                UserId = userId,
                ActorId = actorId,
                Type = type,
                ContentId = contentId,
                Message = message
            };

            await repository.AddAsync(notification, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);
        }

    }
}
