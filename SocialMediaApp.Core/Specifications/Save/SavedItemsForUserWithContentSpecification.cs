using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.SavedItems;

namespace SocialMediaApp.Core.Specifications.Save
{
    public class SavedItemsForUserWithContentSpecification : BaseSpecifications<SavedItem, int>
    {
        public SavedItemsForUserWithContentSpecification(string userId, ContentType? contentType = null)
            : base(x => x.UserId == userId && x.Status == SaveStatus.Saved && (!contentType.HasValue || x.ContentType == contentType.Value))
        {
            AddInclude(x => x.Post);
            AddInclude(x => x.Post.User);
            AddInclude(x => x.Post.Likes);
            AddInclude(x => x.Post.Comments);
            AddInclude(x => x.Post.Views);
            AddInclude(x => x.Post.Shares);
            AddInclude(x => x.Post.SharedFromPost);
            AddInclude(x => x.Post.SharedFromPost.User);

            AddInclude(x => x.Reel);
            AddInclude(x => x.Reel.User);
            AddInclude(x => x.Reel.Likes);
            AddInclude(x => x.Reel.Comments);
            AddInclude(x => x.Reel.Views);
            AddInclude(x => x.Reel.SharedFromReel);
            AddInclude(x => x.Reel.SharedFromReel.User);

            ApplyOrderByDescending(x => x.SavedAt);
        }
    }
}
