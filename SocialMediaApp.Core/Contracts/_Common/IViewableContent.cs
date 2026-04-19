using SocialMediaApp.Core.Entities._Common;
using SocialMediaApp.Core.Entities.Identity;

namespace SocialMediaApp.Core.Contracts._Common
{
    public interface IViewableContent<TContentView> : IBaseAuditableEntity
    {
        string UserId { get; set; }
        ApplicationUser User { get; set; }
        ICollection<TContentView> Views { get; }
    }
}
