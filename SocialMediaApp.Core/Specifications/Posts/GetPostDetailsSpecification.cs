using SocialMediaApp.Core.Entities.Posts;

namespace SocialMediaApp.Core.Specifications.Posts
{
    public class GetPostDetailsSpecification : BaseSpecifications<Post, int>
    {
        public GetPostDetailsSpecification(int postId)
                : base(p => p.Id == postId)
        {
            AddInclude(p => p.User);
            AddInclude(p => p.Likes);
            AddInclude(p => p.Comments);
            AddInclude(p => p.Shares);
            AddInclude(p => p.SavedByUsers);
            AddInclude(p => p.Views);
            AddInclude(p => p.SharedFromPost);
            AddInclude("SharedFromPost.User");
            AddInclude("SharedFromPost.Likes");
            AddInclude("SharedFromPost.Comments");
            AddInclude("SharedFromPost.Shares");
            AddInclude("SharedFromPost.SavedByUsers");
            AddInclude("SharedFromPost.Views");
            AddInclude(p => p.SharedByUser);
        }
    }
}
