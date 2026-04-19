using SocialMediaApp.Core.Entities.Posts;

namespace SocialMediaApp.Core.Specifications.Posts
{
    public class PostWithOriginalCreatorSpecification : BaseSpecifications<Post, int>
    {
        public PostWithOriginalCreatorSpecification(int postId)
            : base(p => p.Id == postId)
        {
            AddInclude(p => p.SharedFromPost!);
        }
    }
}
