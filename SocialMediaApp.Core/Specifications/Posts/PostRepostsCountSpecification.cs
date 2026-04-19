using SocialMediaApp.Core.Entities.Posts;

namespace SocialMediaApp.Core.Specifications.Posts
{
    public class PostRepostsCountSpecification : BaseSpecifications<Post, int>
    {
        public PostRepostsCountSpecification(int postId)
             : base(p => p.SharedFromPostId == postId)
        {
        }
    }
}
