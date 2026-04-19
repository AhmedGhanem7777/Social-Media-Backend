using SocialMediaApp.Core.Entities.Notifications;

namespace SocialMediaApp.Core.Specifications.Notifications
{
    public class UnreadNotificationsForUserSpecification : BaseSpecifications<Notification, int>
    {
        public UnreadNotificationsForUserSpecification(string userId)
                : base(n => n.UserId == userId && !n.IsRead)
        {
        }
    }
}
