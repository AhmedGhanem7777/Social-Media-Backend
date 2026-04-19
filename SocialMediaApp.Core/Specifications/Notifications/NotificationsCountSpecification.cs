using SocialMediaApp.Core.Entities.Notifications;

namespace SocialMediaApp.Core.Specifications.Notifications
{
    public class NotificationsCountSpecification : BaseSpecifications<Notification, int>
    {
        public NotificationsCountSpecification(string userId, NotificationSpecParams specParams)
             : base(n => n.UserId == userId && 
                        (!specParams.Type.HasValue || (int)specParams.Type.Value == 0 || n.Type == specParams.Type) &&
                        (!specParams.IsRead.HasValue || n.IsRead == specParams.IsRead))
        {
        }
    }
}
