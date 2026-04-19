using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Specifications._Common.Feed;

namespace SocialMediaApp.Core.Specifications.Notifications
{
    public class NotificationSpecParams : PagingSpecParams
    {
        public NotificationType? Type { get; set; }
        public bool? IsRead { get; set; }
    }
}
