using SocialMediaApp.Core.Entities.Posts;
using SocialMediaApp.Core.Specifications._Common;

namespace SocialMediaApp.Core.Specifications.Posts
{
    public class PostSharesByOriginalPostSpecification : BaseSpecifications<Post, int>
    {
        public PostSharesByOriginalPostSpecification(int originalPostId)
            : base(p => p.SharedFromPostId == originalPostId)
        {
        }
    }
}
