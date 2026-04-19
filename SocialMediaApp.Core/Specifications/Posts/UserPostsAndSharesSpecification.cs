using SocialMediaApp.Core.Entities.Posts;

namespace SocialMediaApp.Core.Specifications.Posts
{
    public class UserPostsAndSharesSpecification : BaseSpecifications<Post, int>
    {
        public UserPostsAndSharesSpecification(string userId, int pageIndex, int pageSize)
                : base(p => p.UserId == userId || p.SharedByUserId == userId)
        {
            AddInclude(p => p.User);
            AddInclude(p => p.Likes);
            AddInclude(p => p.Comments);
            AddInclude(p => p.Shares);
            AddInclude(p => p.SavedByUsers);
            AddInclude(p => p.SharedFromPost);
            AddInclude("SharedFromPost.User");
            AddInclude("SharedFromPost.Likes");
            AddInclude("SharedFromPost.Comments");
            AddInclude("SharedFromPost.Shares");
            AddInclude("SharedFromPost.SavedByUsers");
            AddInclude(p => p.SharedByUser);

            ApplyOrderByDescending(p => p.CreatedAt);
            ApplyPagination(0, pageIndex * pageSize);
        }
    }
}
