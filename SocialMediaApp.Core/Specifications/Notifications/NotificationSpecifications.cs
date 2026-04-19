using SocialMediaApp.Core.Entities.Notifications;

namespace SocialMediaApp.Core.Specifications.Notifications
{
    public class GetNotificationsWithActorSpecification : BaseSpecifications<Notification, int>
    {
        public GetNotificationsWithActorSpecification(string userId, NotificationSpecParams specParams)
            : base(n => n.UserId == userId && 
                       (!specParams.Type.HasValue || (int)specParams.Type.Value == 0 || n.Type == specParams.Type) &&
                       (!specParams.IsRead.HasValue || n.IsRead == specParams.IsRead))
        {
            AddInclude(n => n.Actor);
            ApplyPaging(specParams.PageSize * (specParams.PageIndex - 1), specParams.PageSize);
            ApplyOrderByDescending(n => n.CreatedAt);
        }
    }
}
