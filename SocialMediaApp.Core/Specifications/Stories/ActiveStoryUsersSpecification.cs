using SocialMediaApp.Core.Entities.Identity;

namespace SocialMediaApp.Core.Specifications.Stories
{
    public class ActiveStoryUsersSpecification : BaseSpecifications<ApplicationUser, string>
    {
        public ActiveStoryUsersSpecification(string currentUserId, System.Collections.Generic.List<string> followingIds) 
            : base(u => (u.Id == currentUserId || followingIds.Contains(u.Id)) && u.Stories.Any(s => s.ExpiresAt > DateTime.UtcNow))
        {
            AddInclude(u => u.Stories);
            AddInclude("Stories.Views");
        }
    }
}
